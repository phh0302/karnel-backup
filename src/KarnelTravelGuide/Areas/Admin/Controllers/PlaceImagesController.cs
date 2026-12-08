using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models.Entities;
using KarnelTravelGuide.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Areas.Admin.Controllers;

/// <summary>
/// /Admin/PlaceImages: add, delete and reorder the photos of a hotel, restaurant or resort.
/// The forms are on the Edit page of each place (view component PlacePhotos);
/// every action sends the admin back to that Edit page.
/// </summary>
[Area("Admin")]
[Authorize]
public class PlaceImagesController : Controller
{
    private const long MaxRequestBytes = PlacePhotoStore.MaxFilesPerUpload * PlacePhotoStore.MaxFileBytes + 1_000_000;

    private readonly KarnelDbContext _db;
    private readonly PlacePhotoStore _photos;

    public PlaceImagesController(KarnelDbContext db, PlacePhotoStore photos)
    {
        _db = db;
        _photos = photos;
    }

    // POST /Admin/PlaceImages/Add  - upload files and/or add one photo by address
    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxRequestBytes), RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
    public async Task<IActionResult> Add(string placeType, int placeId, List<IFormFile>? files, string? imageUrl)
    {
        if (!PlaceImage.PlaceTypes.Contains(placeType) || !(await GetCover(placeType, placeId)).Found)
            return NotFound();

        files ??= new List<IFormFile>();
        imageUrl = imageUrl?.Trim();
        var problems = new List<string>();
        var newUrls = new List<string>();

        if (files.Count == 0 && string.IsNullOrEmpty(imageUrl))
            problems.Add("Choose at least one photo file or type a photo address.");
        else if (files.Count > PlacePhotoStore.MaxFilesPerUpload)
            problems.Add($"Please upload at most {PlacePhotoStore.MaxFilesPerUpload} photos at a time.");
        else
        {
            foreach (var file in files)
            {
                try { newUrls.Add(await _photos.SaveUploadAsync(placeType, placeId, file)); }
                catch (InvalidDataException ex) { problems.Add(ex.Message); }
            }
            if (!string.IsNullOrEmpty(imageUrl))
            {
                if (imageUrl.Length > 250 || !(imageUrl.StartsWith('/') || imageUrl.StartsWith("https://") || imageUrl.StartsWith("http://")))
                    problems.Add("The photo address must start with / (a file of this site) or with http(s):// and be at most 250 characters.");
                else newUrls.Add(imageUrl);
            }
        }

        if (newUrls.Count > 0)
        {
            int next = (await _db.PlaceImages.Where(p => p.PlaceType == placeType && p.PlaceId == placeId)
                .MaxAsync(p => (int?)p.SortOrder) ?? 0) + 1;
            foreach (var url in newUrls)
                _db.PlaceImages.Add(new PlaceImage { PlaceType = placeType, PlaceId = placeId, ImageUrl = url, SortOrder = next++ });
            await _db.SaveChangesAsync();
            TempData["Ok"] = newUrls.Count == 1 ? "Added 1 photo." : $"Added {newUrls.Count} photos.";
        }
        if (problems.Count > 0) TempData["Error"] = string.Join(" ", problems);

        return BackToEdit(placeType, placeId);
    }

    // POST /Admin/PlaceImages/Delete/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var photo = await _db.PlaceImages.FindAsync(id);
        if (photo == null) return NotFound();
        _db.PlaceImages.Remove(photo);
        await _db.SaveChangesAsync();
        _photos.DeleteFileIfUploaded(photo.ImageUrl);
        TempData["Ok"] = "Deleted the photo.";
        return BackToEdit(photo.PlaceType, photo.PlaceId);
    }

    // POST /Admin/PlaceImages/MakeMain/5  - this photo becomes the main photo; the old main photo joins the extra photos
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MakeMain(int id)
    {
        var photo = await _db.PlaceImages.FindAsync(id);
        if (photo == null) return NotFound();
        var (found, oldMain) = await GetCover(photo.PlaceType, photo.PlaceId);
        if (!found) return NotFound();

        await SetCover(photo.PlaceType, photo.PlaceId, photo.ImageUrl);
        if (string.IsNullOrEmpty(oldMain)) _db.PlaceImages.Remove(photo);   // there was no main photo to swap back
        else photo.ImageUrl = oldMain;
        await _db.SaveChangesAsync();
        TempData["Ok"] = "Changed the main photo.";
        return BackToEdit(photo.PlaceType, photo.PlaceId);
    }

    // POST /Admin/PlaceImages/Move/5?direction=-1  - move a photo one place left (-1) or right (+1)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Move(int id, int direction)
    {
        var photo = await _db.PlaceImages.FindAsync(id);
        if (photo == null) return NotFound();
        var list = await _photos.ListAsync(photo.PlaceType, photo.PlaceId);
        int i = list.FindIndex(p => p.ImageId == id), j = i + Math.Sign(direction);
        if (j >= 0 && j < list.Count)
        {
            (list[i], list[j]) = (list[j], list[i]);
            for (int k = 0; k < list.Count; k++) list[k].SortOrder = k + 1;   // renumber 1, 2, 3...
            await _db.SaveChangesAsync();
        }
        return BackToEdit(photo.PlaceType, photo.PlaceId);
    }

    /// <summary>Whether the place exists, and its main photo (ImageUrl column, may be empty).</summary>
    private async Task<(bool Found, string? Url)> GetCover(string placeType, int placeId)
    {
        List<string?> urls = placeType switch
        {
            "Hotel" => await _db.Hotels.Where(x => x.HotelId == placeId).Select(x => x.ImageUrl).ToListAsync(),
            "Restaurant" => await _db.Restaurants.Where(x => x.RestaurantId == placeId).Select(x => x.ImageUrl).ToListAsync(),
            "Resort" => await _db.Resorts.Where(x => x.ResortId == placeId).Select(x => x.ImageUrl).ToListAsync(),
            _ => new List<string?>()
        };
        return urls.Count == 0 ? (false, null) : (true, urls[0]);
    }

    /// <summary>Sets the main photo (ImageUrl column) of the place. Call SaveChanges afterwards.</summary>
    private async Task SetCover(string placeType, int placeId, string url)
    {
        switch (placeType)
        {
            case "Hotel": (await _db.Hotels.FindAsync(placeId))!.ImageUrl = url; break;
            case "Restaurant": (await _db.Restaurants.FindAsync(placeId))!.ImageUrl = url; break;
            case "Resort": (await _db.Resorts.FindAsync(placeId))!.ImageUrl = url; break;
        }
    }

    /// <summary>Back to /Admin/Hotels/Edit/5#photos (or Restaurants / Resorts).</summary>
    private IActionResult BackToEdit(string placeType, int placeId) =>
        Redirect(Url.Action("Edit", placeType + "s", new { area = "Admin", id = placeId }) + "#photos");
}
