namespace KarnelTravelGuide.Models.Entities;

/// <summary>
/// An extra photo of a hotel, restaurant or resort (the place's own ImageUrl is the main photo).
/// PlaceType + PlaceId point to a row in Hotels, Restaurants or Resorts.
/// Maps to table dbo.PlaceImages (Database/05_place_images.sql).
/// </summary>
public class PlaceImage
{
    /// <summary>Allowed place types; must match the CHECK constraint in SQL.</summary>
    public static readonly string[] PlaceTypes = { "Hotel", "Restaurant", "Resort" };

    public int ImageId { get; set; }
    public string PlaceType { get; set; } = "";
    public int PlaceId { get; set; }
    public string ImageUrl { get; set; } = "";
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
}
