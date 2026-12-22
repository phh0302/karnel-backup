using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models.Entities;
using KarnelTravelGuide.Services;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Areas.Admin.Controllers;

// One small controller per table. The shared logic lives in CrudController<T>.

/// <summary>/Admin/TouristSpots</summary>
[Microsoft.AspNetCore.Mvc.Area("Admin")]
public class TouristSpotsController : CrudController<TouristSpot>
{
    public TouristSpotsController(KarnelDbContext db) : base(db) { }
    protected override string Kind => "tourist spot";
    protected override string NameOf(TouristSpot x) => x.Name;
    protected override IQueryable<TouristSpot> ListQuery() =>
        Db.TouristSpots.Include(x => x.Location).OrderBy(x => x.Location!.City).ThenBy(x => x.Name);

    protected override void ValidateExtra(TouristSpot x)
    {
        if (!TouristSpot.Categories.Contains(x.Category))
            ModelState.AddModelError(nameof(x.Category), "Please choose a category from the list.");
    }
}

/// <summary>/Admin/Hotels</summary>
[Microsoft.AspNetCore.Mvc.Area("Admin")]
public class HotelsController : CrudController<Hotel>
{
    private readonly PlacePhotoStore _photos;
    public HotelsController(KarnelDbContext db, PlacePhotoStore photos) : base(db) => _photos = photos;

    // Deleting a hotel also deletes its extra photos (PlaceImages has no foreign key)
    // and its main photo file when that photo was uploaded from the admin pages
    protected override async Task BeforeDeleteAsync(Hotel x)
    {
        await _photos.RemoveAllAsync("Hotel", x.HotelId);
        _photos.DeleteFileIfUploaded(x.ImageUrl);
    }

    // Photos chosen on the Add form: the first becomes the main photo when Image URL is empty
    protected override async Task<string?> AfterCreateAsync(Hotel x)
    {
        var files = Request.HasFormContentType ? Request.Form.Files.GetFiles("photos") : new List<IFormFile>();
        if (files.Count == 0) return null;
        var (main, extra, problems) = await _photos.AddForNewPlaceAsync("Hotel", x.HotelId, files, string.IsNullOrWhiteSpace(x.ImageUrl));
        if (main != null) x.ImageUrl = main;
        await Db.SaveChangesAsync();
        if (problems.Count > 0) TempData["Error"] = "Some photos were not added: " + string.Join(" ", problems);
        return PlacePhotoStore.Describe(main != null, extra);
    }
    protected override string Kind => "hotel";
    protected override Task<string?> CannotDeleteAsync(Hotel x) => OpenBookingsReason("Hotel", x.HotelId, NameOf(x));
    protected override string NameOf(Hotel x) => x.Name;
    protected override IQueryable<Hotel> ListQuery() =>
        Db.Hotels.Include(x => x.Location).OrderBy(x => x.Location!.City).ThenBy(x => x.Name);

    protected override void ValidateExtra(Hotel x)
    {
        if (x.RoomsAvailable > x.TotalRooms)
            ModelState.AddModelError(nameof(x.RoomsAvailable), "Rooms available cannot be more than total rooms.");
    }
}

/// <summary>/Admin/Restaurants</summary>
[Microsoft.AspNetCore.Mvc.Area("Admin")]
public class RestaurantsController : CrudController<Restaurant>
{
    private readonly PlacePhotoStore _photos;
    public RestaurantsController(KarnelDbContext db, PlacePhotoStore photos) : base(db) => _photos = photos;

    // Deleting a restaurant also deletes its extra photos (PlaceImages has no foreign key)
    // and its main photo file when that photo was uploaded from the admin pages
    protected override async Task BeforeDeleteAsync(Restaurant x)
    {
        await _photos.RemoveAllAsync("Restaurant", x.RestaurantId);
        _photos.DeleteFileIfUploaded(x.ImageUrl);
    }

    // Photos chosen on the Add form: the first becomes the main photo when Image URL is empty
    protected override async Task<string?> AfterCreateAsync(Restaurant x)
    {
        var files = Request.HasFormContentType ? Request.Form.Files.GetFiles("photos") : new List<IFormFile>();
        if (files.Count == 0) return null;
        var (main, extra, problems) = await _photos.AddForNewPlaceAsync("Restaurant", x.RestaurantId, files, string.IsNullOrWhiteSpace(x.ImageUrl));
        if (main != null) x.ImageUrl = main;
        await Db.SaveChangesAsync();
        if (problems.Count > 0) TempData["Error"] = "Some photos were not added: " + string.Join(" ", problems);
        return PlacePhotoStore.Describe(main != null, extra);
    }
    protected override string Kind => "restaurant";
    protected override Task<string?> CannotDeleteAsync(Restaurant x) => OpenBookingsReason("Restaurant", x.RestaurantId, NameOf(x));
    protected override string NameOf(Restaurant x) => x.Name;
    protected override IQueryable<Restaurant> ListQuery() =>
        Db.Restaurants.Include(x => x.Location).OrderBy(x => x.Location!.City).ThenBy(x => x.Name);

    protected override void ValidateExtra(Restaurant x)
    {
        if (x.SeatsAvailable > x.TotalSeats)
            ModelState.AddModelError(nameof(x.SeatsAvailable), "Seats available cannot be more than total seats.");
    }
}

/// <summary>/Admin/Resorts</summary>
[Microsoft.AspNetCore.Mvc.Area("Admin")]
public class ResortsController : CrudController<Resort>
{
    private readonly PlacePhotoStore _photos;
    public ResortsController(KarnelDbContext db, PlacePhotoStore photos) : base(db) => _photos = photos;

    // Deleting a resort also deletes its extra photos (PlaceImages has no foreign key)
    // and its main photo file when that photo was uploaded from the admin pages
    protected override async Task BeforeDeleteAsync(Resort x)
    {
        await _photos.RemoveAllAsync("Resort", x.ResortId);
        _photos.DeleteFileIfUploaded(x.ImageUrl);
    }

    // Photos chosen on the Add form: the first becomes the main photo when Image URL is empty
    protected override async Task<string?> AfterCreateAsync(Resort x)
    {
        var files = Request.HasFormContentType ? Request.Form.Files.GetFiles("photos") : new List<IFormFile>();
        if (files.Count == 0) return null;
        var (main, extra, problems) = await _photos.AddForNewPlaceAsync("Resort", x.ResortId, files, string.IsNullOrWhiteSpace(x.ImageUrl));
        if (main != null) x.ImageUrl = main;
        await Db.SaveChangesAsync();
        if (problems.Count > 0) TempData["Error"] = "Some photos were not added: " + string.Join(" ", problems);
        return PlacePhotoStore.Describe(main != null, extra);
    }
    protected override string Kind => "resort";
    protected override Task<string?> CannotDeleteAsync(Resort x) => OpenBookingsReason("Resort", x.ResortId, NameOf(x));
    protected override string NameOf(Resort x) => x.Name;
    protected override IQueryable<Resort> ListQuery() =>
        Db.Resorts.Include(x => x.Location).OrderBy(x => x.Location!.City).ThenBy(x => x.Name);

    protected override void ValidateExtra(Resort x)
    {
        if (x.UnitsAvailable > x.TotalUnits)
            ModelState.AddModelError(nameof(x.UnitsAvailable), "Units available cannot be more than total units.");
    }
}

/// <summary>/Admin/Transports</summary>
[Microsoft.AspNetCore.Mvc.Area("Admin")]
public class TransportsController : CrudController<Transport>
{
    public TransportsController(KarnelDbContext db) : base(db) { }
    protected override string Kind => "route";
    protected override Task<string?> CannotDeleteAsync(Transport x) => OpenBookingsReason("Transport", x.TransportId, NameOf(x));
    protected override string NameOf(Transport x) => $"{x.TransportType} #{x.TransportId}";
    protected override IQueryable<Transport> ListQuery() =>
        Db.Transports.Include(x => x.FromLocation).Include(x => x.ToLocation)
            .OrderBy(x => x.FromLocation!.City).ThenBy(x => x.ToLocation!.City);

    protected override void ValidateExtra(Transport x)
    {
        if (x.FromLocationId == x.ToLocationId)
            ModelState.AddModelError(nameof(x.ToLocationId), "The route must end in a different city.");
        if (!Transport.Types.Contains(x.TransportType))
            ModelState.AddModelError(nameof(x.TransportType), "Please choose a type from the list.");
    }
}

/// <summary>/Admin/Packages</summary>
[Microsoft.AspNetCore.Mvc.Area("Admin")]
public class PackagesController : CrudController<Package>
{
    public PackagesController(KarnelDbContext db) : base(db) { }
    protected override string Kind => "package";
    protected override Task<string?> CannotDeleteAsync(Package x) => OpenBookingsReason("Package", x.PackageId, NameOf(x));
    protected override string NameOf(Package x) => x.Title;
    protected override IQueryable<Package> ListQuery() =>
        Db.Packages.Include(x => x.Location).OrderByDescending(x => x.IsActive).ThenBy(x => x.ValidUntil);

    protected override void ValidateExtra(Package x)
    {
        if (x.ValidUntil < x.ValidFrom)
            ModelState.AddModelError(nameof(x.ValidUntil), "Valid until must be on or after valid from.");
    }
}
