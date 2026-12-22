using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KarnelTravelGuide.Models;

/// <summary>
/// "List your business" form: the owner of a hotel, restaurant or resort asks to be listed.
/// Fields that only apply to one kind of business (stars, cuisine, ...) are checked by
/// ListYourBusinessController.CheckTypeFields.
/// </summary>
public class BusinessListingForm
{
    // ---- The business ----

    [Display(Name = "Type of business")]
    [Required(ErrorMessage = "Please choose the type of business.")]
    public string PlaceType { get; set; } = "";

    [Display(Name = "Business name")]
    [Required(ErrorMessage = "Please enter the name of your business.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "The name must be 2 to 150 characters.")]
    [RegularExpression(InputRules.OneLine, ErrorMessage = "Please write the name on one line.")]
    public string Name { get; set; } = "";

    [Display(Name = "City")]
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a city.")]
    public int LocationId { get; set; }

    [Display(Name = "Address")]
    [Required(ErrorMessage = "Please enter the address.")]
    [StringLength(250, ErrorMessage = "The address can be at most 250 characters.")]
    [RegularExpression(InputRules.OneLine, ErrorMessage = "Please write the address on one line.")]
    public string Address { get; set; } = "";

    [Display(Name = "Business phone")]
    [Required(ErrorMessage = "Please enter the phone number of your business.")]
    [RegularExpression(@"^\+?[0-9][0-9 .\-]{7,18}$", ErrorMessage = "Please enter a valid phone number (digits, spaces, dots or dashes).")]
    public string Phone { get; set; } = "";

    [Display(Name = "Stars")]
    [Range(1, 5, ErrorMessage = "Stars must be from 1 to 5.")]
    public byte? Stars { get; set; }

    [Display(Name = "Cuisine")]
    [StringLength(50, ErrorMessage = "Cuisine can be at most 50 characters.")]
    public string? Cuisine { get; set; }

    [Display(Name = "Price level")]
    [Range(1, 4, ErrorMessage = "Price level must be from 1 to 4.")]
    public byte? PriceLevel { get; set; }

    [Display(Name = "Opening hours")]
    [StringLength(50, ErrorMessage = "Opening hours can be at most 50 characters.")]
    public string? OpenHours { get; set; }

    [Display(Name = "Facilities")]
    [StringLength(300, ErrorMessage = "Facilities can be at most 300 characters.")]
    public string? Facilities { get; set; }

    [Display(Name = "Price (VND)")]
    [Required(ErrorMessage = "Please enter the price.")]
    [Range(1000, 1_000_000_000, ErrorMessage = "Please enter a price from 1,000 VND.")]
    public decimal? Price { get; set; }

    [Display(Name = "Rooms / seats / villas")]
    [Required(ErrorMessage = "Please enter the number of rooms, seats or villas.")]
    [Range(1, 10_000, ErrorMessage = "Please enter a number from 1 to 10,000.")]
    public int? Capacity { get; set; }

    [Display(Name = "Description")]
    [Required(ErrorMessage = "Please describe your business.")]
    [StringLength(1000, MinimumLength = 30, ErrorMessage = "The description must be 30 to 1000 characters.")]
    public string Description { get; set; } = "";

    // ---- The owner (contact person) ----

    [Display(Name = "Your full name")]
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Please enter your full name.")]
    [RegularExpression(InputRules.OneLine, ErrorMessage = "Please enter your full name on one line.")]
    public string OwnerName { get; set; } = "";

    [Display(Name = "Your email")]
    [Required(ErrorMessage = "Please enter a valid email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [RegularExpression(InputRules.Email, ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150)]
    public string OwnerEmail { get; set; } = "";

    [Display(Name = "Your phone")]
    [Required(ErrorMessage = "Please enter a 10-digit phone number starting with 0.")]
    [RegularExpression(@"^0\d{9}$", ErrorMessage = "Please enter a 10-digit phone number starting with 0.")]
    public string OwnerPhone { get; set; } = "";

    [Display(Name = "I confirm that I own or manage this business and that the information and photos are correct.")]
    [Range(typeof(bool), "true", "true", ErrorMessage = "Please confirm that you own or manage this business.")]
    public bool Confirm { get; set; }

    /// <summary>Hidden field that people never see; bots that fill it in are ignored.</summary>
    public string? Website { get; set; }
}

/// <summary>What the "List your business" page needs: the form and the list of cities.</summary>
public class BusinessListingViewModel
{
    public BusinessListingForm Form { get; set; } = new();
    public List<SelectListItem> Cities { get; set; } = new();
}
