using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models;
using KarnelTravelGuide.Models.Entities;
using KarnelTravelGuide.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Controllers;

/// <summary>
/// /ListYourBusiness: owners of a hotel, restaurant or resort ask to be listed on the site.
/// The request is saved as Pending; an admin approves or rejects it in /Admin/BusinessListings.
/// </summary>
public class ListYourBusinessController : Controller
{
    public const int MinPhotos = 1;
    public const int MaxPhotos = 6;

    private readonly KarnelDbContext _db;
    private readonly PlacePhotoStore _photos;
    private readonly IEmailSender _email;
    private readonly IConfiguration _config;
    private readonly ILogger<ListYourBusinessController> _logger;

    public ListYourBusinessController(KarnelDbContext db, PlacePhotoStore photos, IEmailSender email,
        IConfiguration config, ILogger<ListYourBusinessController> logger)
    {
        _db = db;
        _photos = photos;
        _email = email;
        _config = config;
        _logger = logger;
    }

    // GET /ListYourBusiness?type=Hotel
    public async Task<IActionResult> Index(string? type)
    {
        var form = new BusinessListingForm { PlaceType = BusinessListing.PlaceTypes.Contains(type) ? type! : "" };
        return View(new BusinessListingViewModel { Form = form, Cities = await LoadCities() });
    }

    // POST /ListYourBusiness
    [HttpPost, ValidateAntiForgeryToken, ActionName("Index")]
    [RequestSizeLimit(40_000_000)]
    public async Task<IActionResult> Submit([Bind(Prefix = "Form")] BusinessListingForm form, List<IFormFile> photos)
    {
        // Bots fill in every field, including the hidden "Website" one: pretend it worked and save nothing
        if (!string.IsNullOrEmpty(form.Website))
        {
            TempData["Thanks"] = "Thank you! We received your request.";
            return RedirectToAction(nameof(Thanks));
        }

        CheckTypeFields(form);
        if (form.LocationId > 0 && !await _db.Locations.AnyAsync(l => l.LocationId == form.LocationId))
            ModelState.AddModelError("Form.LocationId", "Please choose a city.");

        photos = photos.Where(f => f.Length > 0).ToList();
        if (photos.Count < MinPhotos)
            ModelState.AddModelError("photos", "Please add at least one photo of your business.");
        else if (photos.Count > MaxPhotos)
            ModelState.AddModelError("photos", $"Please choose at most {MaxPhotos} photos.");

        // The same business already listed, or already waiting for review
        if (ModelState.IsValid)
        {
            string? duplicate = await FindDuplicate(form);
            if (duplicate != null) ModelState.AddModelError("Form.Name", duplicate);
        }

        if (!ModelState.IsValid)
            return View(new BusinessListingViewModel { Form = form, Cities = await LoadCities() });

        var listing = new BusinessListing
        {
            PlaceType = form.PlaceType,
            LocationId = form.LocationId,
            Name = form.Name.Trim(),
            Address = form.Address.Trim(),
            Phone = form.Phone.Trim(),
            Stars = form.PlaceType == "Restaurant" ? null : form.Stars,
            Cuisine = form.PlaceType == "Restaurant" ? form.Cuisine?.Trim() : null,
            PriceLevel = form.PlaceType == "Restaurant" ? form.PriceLevel : null,
            OpenHours = form.PlaceType == "Restaurant" ? Clean(form.OpenHours) : null,
            Facilities = form.PlaceType == "Resort" ? Clean(form.Facilities) : null,
            Price = form.Price!.Value,
            Capacity = form.Capacity!.Value,
            Description = form.Description.Trim(),
            OwnerName = form.OwnerName.Trim(),
            OwnerEmail = form.OwnerEmail.Trim().ToLowerInvariant(),
            OwnerPhone = form.OwnerPhone.Trim(),
            Status = "Pending"
        };
        _db.BusinessListings.Add(listing);
        await _db.SaveChangesAsync();          // gives the ListingId used in the photo file names

        var (urls, problems) = await _photos.SaveListingPhotosAsync(listing.ListingId, photos, MaxPhotos);
        if (urls.Count == 0)
        {
            // None of the files was a usable photo: drop the request and show the form again
            _db.BusinessListings.Remove(listing);
            await _db.SaveChangesAsync();
            foreach (var p in problems) ModelState.AddModelError("photos", p);
            return View(new BusinessListingViewModel { Form = form, Cities = await LoadCities() });
        }
        listing.PhotoUrls = string.Join(BusinessListing.PhotoSeparator, urls);
        await _db.SaveChangesAsync();

        await SendReceivedEmail(listing);

        var skipped = problems.Count == 0 ? "" : $" {problems.Count} file(s) were not photos and were skipped.";
        TempData["Thanks"] = $"Thank you, {listing.OwnerName}! Your request #{listing.ListingId} to list {listing.Name} was sent. " +
                             $"We will check it and email you at {listing.OwnerEmail}, usually within 2 working days.{skipped}";
        return RedirectToAction(nameof(Thanks));
    }

    // GET /ListYourBusiness/Thanks
    public IActionResult Thanks()
    {
        if (TempData["Thanks"] is not string message) return RedirectToAction(nameof(Index));
        ViewBag.Message = message;
        return View();
    }

    // ------------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------------

    /// <summary>Rules for the fields that depend on the type of business.</summary>
    private void CheckTypeFields(BusinessListingForm f)
    {
        if (!BusinessListing.PlaceTypes.Contains(f.PlaceType))
        {
            ModelState.AddModelError("Form.PlaceType", "Please choose the type of business.");
            return;
        }
        if (f.PlaceType is "Hotel" or "Resort" && f.Stars == null)
            ModelState.AddModelError("Form.Stars", "Please choose the star class.");
        if (f.PlaceType == "Restaurant")
        {
            if (string.IsNullOrWhiteSpace(f.Cuisine))
                ModelState.AddModelError("Form.Cuisine", "Please enter the cuisine, e.g. Vietnamese or Seafood.");
            if (f.PriceLevel == null)
                ModelState.AddModelError("Form.PriceLevel", "Please choose the price level.");
        }
    }

    /// <summary>Returns a message when a place or a pending request with this name already exists in the city.</summary>
    private async Task<string?> FindDuplicate(BusinessListingForm f)
    {
        string name = f.Name.Trim();
        bool listed = f.PlaceType switch
        {
            "Hotel" => await _db.Hotels.AnyAsync(x => x.Name == name && x.LocationId == f.LocationId),
            "Restaurant" => await _db.Restaurants.AnyAsync(x => x.Name == name && x.LocationId == f.LocationId),
            _ => await _db.Resorts.AnyAsync(x => x.Name == name && x.LocationId == f.LocationId)
        };
        if (listed) return $"{name} is already listed on our site. To update it, please contact us.";

        bool waiting = await _db.BusinessListings.AnyAsync(x => x.Status == "Pending" && x.PlaceType == f.PlaceType
                                                              && x.Name == name && x.LocationId == f.LocationId);
        return waiting ? $"A request to list {name} is already waiting for review." : null;
    }

    private async Task<List<SelectListItem>> LoadCities() =>
        await _db.Locations.OrderBy(l => l.City)
            .Select(l => new SelectListItem(l.City + " (" + l.Province + ")", l.LocationId.ToString())).ToListAsync();

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    /// <summary>Tells the owner the request arrived. A mail problem is only logged; the request is already saved.</summary>
    private async Task SendReceivedEmail(BusinessListing listing)
    {
        try
        {
            var (subject, html) = ListingEmails.Received(listing, _config);
            await _email.SendAsync(listing.OwnerEmail, listing.OwnerName, subject, html);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not send the 'request received' email for listing {ListingId}", listing.ListingId);
        }
    }
}
