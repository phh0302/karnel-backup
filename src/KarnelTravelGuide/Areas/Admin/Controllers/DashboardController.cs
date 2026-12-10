using KarnelTravelGuide.Areas.Admin.Models;
using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Areas.Admin.Controllers;

/// <summary>/Admin: counts, low-rated feedback, the average rating of the last 30 days and the latest bookings.</summary>
[Area("Admin")]
[Authorize]
public class DashboardController : Controller
{
    private readonly KarnelDbContext _db;

    public DashboardController(KarnelDbContext db) => _db = db;

    // GET /Admin  - dashboard with the counts and the 5 latest bookings
    public async Task<IActionResult> Index()
    {
        var since = DateTime.Now.AddDays(-30);   // window for the average rating tile
        var latest = await _db.Bookings.Include(b => b.Customer)
            .OrderByDescending(b => b.CreatedAt).Take(5).ToListAsync();

        var model = new DashboardViewModel
        {
            NewBookings = await _db.Bookings.CountAsync(b => b.Status == "New"),
            UnreadFeedback = await _db.Feedbacks.CountAsync(f => !f.IsRead),
            PendingListings = await _db.BusinessListings.CountAsync(l => l.Status == "Pending"),
            LowFeedback = await _db.Feedbacks.CountAsync(f => !f.IsRead && f.Rating <= Feedback.LowRating),
            Feedback30 = await _db.Feedbacks.CountAsync(f => f.CreatedAt >= since),
            AverageRating30 = await _db.Feedbacks.Where(f => f.CreatedAt >= since).AverageAsync(f => (double?)f.Rating),
            Spots = await _db.TouristSpots.CountAsync(),
            Hotels = await _db.Hotels.CountAsync(),
            Restaurants = await _db.Restaurants.CountAsync(),
            Resorts = await _db.Resorts.CountAsync(),
            Routes = await _db.Transports.CountAsync(),
            Packages = await _db.Packages.CountAsync(),
            LatestBookings = await BookingsController.WithServiceNames(_db, latest)
        };
        return View(model);
    }
}
