using KarnelTravelGuide.Areas.Admin.Models;
using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models.Entities;
using KarnelTravelGuide.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Areas.Admin.Controllers;

/// <summary>
/// /Admin/BusinessListings: review the "List your business" requests sent by owners.
/// Approve creates the hotel, restaurant or resort (with the owner's photos) and emails the owner;
/// Reject emails the owner the reason. Reviewed requests can be deleted.
/// </summary>
[Area("Admin")]
[Authorize]
public class BusinessListingsController : Controller
{
    private readonly KarnelDbContext _db;
    private readonly PlacePhotoStore _photos;
    private readonly IEmailSender _email;
    private readonly IConfiguration _config;
    private readonly ILogger<BusinessListingsController> _logger;

    public BusinessListingsController(KarnelDbContext db, PlacePhotoStore photos, IEmailSender email, IConfiguration config,
        ILogger<BusinessListingsController> logger)
    {
        _db = db;
        _photos = photos;
        _email = email;
        _config = config;
        _logger = logger;
    }

    // GET /Admin/BusinessListings?status=Pending
    public async Task<IActionResult> Index(string? status)
    {
        var query = _db.BusinessListings.Include(l => l.Location).AsQueryable();
        if (!string.IsNullOrEmpty(status)) query = query.Where(l => l.Status == status);

        var model = new BusinessListingsViewModel
        {
            Status = status,
            Rows = await query.OrderBy(l => l.Status == "Pending" ? 0 : 1).ThenByDescending(l => l.CreatedAt).ToListAsync(),
            Counts = await _db.BusinessListings.GroupBy(l => l.Status).Select(g => new { g.Key, N = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.N)
        };
        return View(model);
    }

    // GET /Admin/BusinessListings/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var listing = await _db.BusinessListings.Include(l => l.Location).FirstOrDefaultAsync(l => l.ListingId == id);
        if (listing == null) return NotFound();
        ViewBag.Duplicate = listing.Status == "Pending" ? await FindListedPlace(listing) : null;
        return View(listing);
    }

    // POST /Admin/BusinessListings/Approve/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? note)
    {
        var listing = await _db.BusinessListings.FindAsync(id);
        if (listing == null) return NotFound();
        if (listing.Status != "Pending")
        {
            TempData["Error"] = $"Request #{id} was already {listing.Status.ToLowerInvariant()}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        if (await FindListedPlace(listing) is string duplicate)
        {
            TempData["Error"] = duplicate + " Reject this request or change the existing place instead.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // One transaction: the new place, its photos and the request status are saved together
        await using var tx = await _db.Database.BeginTransactionAsync();
        var photos = listing.Photos;
        int placeId = await CreatePlace(listing, photos.FirstOrDefault());
        for (int i = 1; i < photos.Count; i++)
            _db.PlaceImages.Add(new PlaceImage { PlaceType = listing.PlaceType, PlaceId = placeId, ImageUrl = photos[i], SortOrder = i });

        listing.Status = "Approved";
        listing.PlaceId = placeId;
        listing.AdminNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        listing.ReviewedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        TempData["Ok"] = $"Request #{id} approved: {listing.Name} is now on the website.";
        string pageUrl = Url.Action(listing.PlaceType, "Information", new { area = "", id = placeId }, Request.Scheme)!;
        await SendEmail(listing, () => ListingEmails.Approved(listing, pageUrl, _config));
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST /Admin/BusinessListings/Reject/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? reason)
    {
        var listing = await _db.BusinessListings.FindAsync(id);
        if (listing == null) return NotFound();
        if (listing.Status != "Pending")
        {
            TempData["Error"] = $"Request #{id} was already {listing.Status.ToLowerInvariant()}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        reason = reason?.Trim();
        if (string.IsNullOrEmpty(reason) || reason.Length < 5 || reason.Length > 500)
        {
            TempData["Error"] = "Please write the reason (5 to 500 characters); it is sent to the owner.";
            return RedirectToAction(nameof(Details), new { id });
        }

        listing.Status = "Rejected";
        listing.AdminNote = reason;
        listing.ReviewedAt = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["Ok"] = $"Request #{id} rejected.";
        await SendEmail(listing, () => ListingEmails.Rejected(listing, _config));
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST /Admin/BusinessListings/Delete/5
    // Removes a request that was already approved or rejected (old or test requests).
    // Pending requests must be approved or rejected first. The photos of a rejected request are
    // deleted too; an approved request's photos belong to the place now, so they are kept.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var listing = await _db.BusinessListings.FindAsync(id);
        if (listing == null) return NotFound();
        if (listing.Status == "Pending")
        {
            TempData["Error"] = $"Request #{id} is still waiting: approve or reject it first.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (listing.Status == "Rejected")
            foreach (var url in listing.Photos) _photos.DeleteFileIfUploaded(url);
        _db.BusinessListings.Remove(listing);
        await _db.SaveChangesAsync();

        TempData["Ok"] = $"Deleted request #{id} ({listing.Name}).";
        return RedirectToAction(nameof(Index));
    }

    // ------------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------------

    /// <summary>Adds the hotel, restaurant or resort described by the request. Returns its id.</summary>
    private async Task<int> CreatePlace(BusinessListing l, string? mainPhoto)
    {
        switch (l.PlaceType)
        {
            case "Hotel":
                var h = new Hotel
                {
                    LocationId = l.LocationId, Name = l.Name, Stars = l.Stars ?? (byte)3, Address = l.Address, Phone = l.Phone,
                    PricePerNight = l.Price, TotalRooms = l.Capacity, RoomsAvailable = l.Capacity,
                    Description = l.Description, ImageUrl = mainPhoto, IsNew = true
                };
                _db.Hotels.Add(h);
                await _db.SaveChangesAsync();
                return h.HotelId;
            case "Restaurant":
                var r = new Restaurant
                {
                    LocationId = l.LocationId, Name = l.Name, Cuisine = l.Cuisine ?? "Vietnamese", Address = l.Address, Phone = l.Phone,
                    PriceLevel = l.PriceLevel ?? (byte)2, AvgPricePerPerson = l.Price, TotalSeats = l.Capacity, SeatsAvailable = l.Capacity,
                    OpenHours = l.OpenHours, Description = l.Description, ImageUrl = mainPhoto, IsNew = true
                };
                _db.Restaurants.Add(r);
                await _db.SaveChangesAsync();
                return r.RestaurantId;
            default:
                var s = new Resort
                {
                    LocationId = l.LocationId, Name = l.Name, Stars = l.Stars ?? (byte)4, Address = l.Address, Phone = l.Phone,
                    PricePerNight = l.Price, TotalUnits = l.Capacity, UnitsAvailable = l.Capacity,
                    Facilities = l.Facilities, Description = l.Description, ImageUrl = mainPhoto, IsNew = true
                };
                _db.Resorts.Add(s);
                await _db.SaveChangesAsync();
                return s.ResortId;
        }
    }

    /// <summary>A message when a place with the same name is already listed in the same city, otherwise null.</summary>
    private async Task<string?> FindListedPlace(BusinessListing l)
    {
        bool listed = l.PlaceType switch
        {
            "Hotel" => await _db.Hotels.AnyAsync(x => x.Name == l.Name && x.LocationId == l.LocationId),
            "Restaurant" => await _db.Restaurants.AnyAsync(x => x.Name == l.Name && x.LocationId == l.LocationId),
            _ => await _db.Resorts.AnyAsync(x => x.Name == l.Name && x.LocationId == l.LocationId)
        };
        return listed ? $"A {l.PlaceType.ToLowerInvariant()} called {l.Name} is already listed in this city." : null;
    }

    /// <summary>Emails the owner. The decision is already saved, so a mail problem only shows a warning.</summary>
    private async Task SendEmail(BusinessListing l, Func<(string Subject, string Html)> build)
    {
        try
        {
            var (subject, html) = build();
            await _email.SendAsync(l.OwnerEmail, l.OwnerName, subject, html);
            TempData["Ok"] += $" Email sent to {l.OwnerEmail}.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not email the owner of listing {ListingId}", l.ListingId);
            TempData["Error"] = $"The decision is saved, but the email to {l.OwnerEmail} could not be sent: {ex.Message}";
        }
    }
}
