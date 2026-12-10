using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Services;

/// <summary>
/// Saves and removes the photos of hotels, restaurants and resorts.
/// Uploaded files go to wwwroot/images/uploads/{hotels|restaurants|resorts|listings}/ with a random
/// file name; the rows live in table PlaceImages.
/// </summary>
public class PlacePhotoStore
{
    public const int MaxFilesPerUpload = 10;
    public const long MaxFileBytes = 5 * 1024 * 1024;          // 5 MB per photo
    public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private const string UploadRoot = "/images/uploads/";

    private readonly KarnelDbContext _db;
    private readonly IWebHostEnvironment _env;

    public PlacePhotoStore(KarnelDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    /// <summary>Folder name for a place type, e.g. "Hotel" → "hotels".</summary>
    public static string Folder(string placeType) => placeType.ToLowerInvariant() + "s";

    /// <summary>Extra photos of one place, in display order.</summary>
    public Task<List<PlaceImage>> ListAsync(string placeType, int placeId) =>
        _db.PlaceImages.Where(p => p.PlaceType == placeType && p.PlaceId == placeId)
            .OrderBy(p => p.SortOrder).ThenBy(p => p.ImageId).ToListAsync();

    /// <summary>
    /// Checks one uploaded file and saves it under wwwroot. Returns the public URL.
    /// Throws InvalidDataException with a message for the admin when the file is not accepted.
    /// </summary>
    public async Task<string> SaveUploadAsync(string placeType, int placeId, IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidDataException($"\"{file.FileName}\" is not a JPG, PNG, WebP or GIF photo.");
        if (file.Length == 0)
            throw new InvalidDataException($"\"{file.FileName}\" is empty.");
        if (file.Length > MaxFileBytes)
            throw new InvalidDataException($"\"{file.FileName}\" is larger than 5 MB.");

        // Check the first bytes too, so a renamed non-image file is refused
        var head = new byte[12];
        await using (var s = file.OpenReadStream())
        {
            int read = await s.ReadAsync(head);
            if (!LooksLikeImage(head.AsSpan(0, read)))
                throw new InvalidDataException($"\"{file.FileName}\" is not a valid image file.");
        }

        var folder = Folder(placeType);
        var dir = Path.Combine(_env.WebRootPath, "images", "uploads", folder);
        Directory.CreateDirectory(dir);
        var name = $"{placeType.ToLowerInvariant()}-{placeId}-{Guid.NewGuid():N}{(ext == ".jpeg" ? ".jpg" : ext)}";

        await using (var target = File.Create(Path.Combine(dir, name)))
        {
            await file.CopyToAsync(target);
        }
        return $"{UploadRoot}{folder}/{name}";
    }

    /// <summary>
    /// Saves the photos chosen on the Add form of a new place. When the place has no main photo yet,
    /// the first accepted photo becomes the main photo (returned as MainUrl); the others are added to
    /// PlaceImages. Call SaveChanges afterwards. Problems lists the files that were refused.
    /// </summary>
    public async Task<(string? MainUrl, int ExtraCount, List<string> Problems)> AddForNewPlaceAsync(
        string placeType, int placeId, IReadOnlyList<IFormFile> files, bool needsMainPhoto)
    {
        var problems = new List<string>();
        var urls = new List<string>();
        if (files.Count > MaxFilesPerUpload)
        {
            problems.Add($"Only the first {MaxFilesPerUpload} photos were used.");
            files = files.Take(MaxFilesPerUpload).ToList();
        }
        foreach (var file in files)
        {
            try { urls.Add(await SaveUploadAsync(placeType, placeId, file)); }
            catch (InvalidDataException ex) { problems.Add(ex.Message); }
        }

        string? main = null;
        if (needsMainPhoto && urls.Count > 0)
        {
            main = urls[0];
            urls.RemoveAt(0);
        }
        for (int i = 0; i < urls.Count; i++)
            _db.PlaceImages.Add(new PlaceImage { PlaceType = placeType, PlaceId = placeId, ImageUrl = urls[i], SortOrder = i + 1 });
        return (main, urls.Count, problems);
    }

    /// <summary>
    /// Saves the photos sent with a "List your business" request to wwwroot/images/uploads/listings/.
    /// Returns the URLs of the accepted photos and the messages for the refused ones.
    /// </summary>
    public async Task<(List<string> Urls, List<string> Problems)> SaveListingPhotosAsync(int listingId, IReadOnlyList<IFormFile> files, int maxFiles)
    {
        var urls = new List<string>();
        var problems = new List<string>();
        foreach (var file in files.Take(maxFiles))
        {
            try { urls.Add(await SaveUploadAsync("Listing", listingId, file)); }
            catch (InvalidDataException ex) { problems.Add(ex.Message); }
        }
        return (urls, problems);
    }

    /// <summary>Short message about the photos saved for a new place, e.g. "Main photo and 3 gallery photos saved."</summary>
    public static string? Describe(bool mainSaved, int extraCount)
    {
        var gallery = extraCount == 1 ? "1 gallery photo" : $"{extraCount} gallery photos";
        if (mainSaved && extraCount > 0) return $"Main photo and {gallery} saved.";
        if (mainSaved) return "Main photo saved.";
        return extraCount > 0 ? $"{gallery} saved." : null;
    }

    /// <summary>Deletes the file behind a URL, but only for files that were uploaded here.</summary>
    public void DeleteFileIfUploaded(string? url)
    {
        if (string.IsNullOrEmpty(url) || !url.StartsWith(UploadRoot, StringComparison.OrdinalIgnoreCase)) return;
        var relative = url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var path = Path.GetFullPath(Path.Combine(_env.WebRootPath, relative));
        var root = Path.GetFullPath(Path.Combine(_env.WebRootPath, "images", "uploads"));
        if (path.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(path)) File.Delete(path);
    }

    /// <summary>Removes every extra photo of a place (rows and uploaded files). Call SaveChanges afterwards.</summary>
    public async Task RemoveAllAsync(string placeType, int placeId)
    {
        var photos = await ListAsync(placeType, placeId);
        foreach (var p in photos) DeleteFileIfUploaded(p.ImageUrl);
        _db.PlaceImages.RemoveRange(photos);
    }

    /// <summary>True when the bytes start like a JPG, PNG, GIF or WebP file.</summary>
    private static bool LooksLikeImage(ReadOnlySpan<byte> b) =>
        (b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) ||                                   // JPG
        (b.Length >= 4 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) ||                    // PNG
        (b.Length >= 4 && b[0] == (byte)'G' && b[1] == (byte)'I' && b[2] == (byte)'F' && b[3] == (byte)'8') || // GIF
        (b.Length >= 12 && b[0] == (byte)'R' && b[1] == (byte)'I' && b[2] == (byte)'F' && b[3] == (byte)'F'
                        && b[8] == (byte)'W' && b[9] == (byte)'E' && b[10] == (byte)'B' && b[11] == (byte)'P');  // WebP
}
