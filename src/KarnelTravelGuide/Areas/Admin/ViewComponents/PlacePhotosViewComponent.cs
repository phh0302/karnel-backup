using KarnelTravelGuide.Areas.Admin.Models;
using KarnelTravelGuide.Services;
using Microsoft.AspNetCore.Mvc;

namespace KarnelTravelGuide.Areas.Admin.ViewComponents;

/// <summary>
/// Shows the main photo and the extra photos of a place with the forms to manage them.
/// Used on the Edit page of hotels, restaurants and resorts:
/// @await Component.InvokeAsync("PlacePhotos", new { placeType = "Hotel", placeId = 5, mainPhotoUrl = Model.ImageUrl })
/// </summary>
public class PlacePhotosViewComponent : ViewComponent
{
    private readonly PlacePhotoStore _photos;

    public PlacePhotosViewComponent(PlacePhotoStore photos) => _photos = photos;

    public async Task<IViewComponentResult> InvokeAsync(string placeType, int placeId, string? mainPhotoUrl)
    {
        return View(new PlacePhotosViewModel
        {
            PlaceType = placeType,
            PlaceId = placeId,
            MainPhotoUrl = mainPhotoUrl,
            Photos = await _photos.ListAsync(placeType, placeId)
        });
    }
}
