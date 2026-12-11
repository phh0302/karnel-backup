using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models.Entities;
using KarnelTravelGuide.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Areas.Admin.Controllers;

/// <summary>
/// /Admin/Feedbacks: read customer feedback (CRS FR-63). Low ratings (1-2 stars) that nobody has
/// handled yet come first and are highlighted; the list can be filtered by tab and by number of stars;
/// staff can answer a customer by email (FR-67 to FR-69).
/// </summary>
[Area("Admin")]
[Authorize]
public class FeedbacksController : Controller
{
    public const int MinReplyLength = 5;
    public const int MaxReplyLength = 2000;

    private readonly KarnelDbContext _db;
    private readonly IEmailSender _email;
    private readonly IConfiguration _config;
    private readonly ILogger<FeedbacksController> _logger;

    public FeedbacksController(KarnelDbContext db, IEmailSender email, IConfiguration config, ILogger<FeedbacksController> logger)
    {
        _db = db;
        _email = email;
        _config = config;
        _logger = logger;
    }

    // GET /Admin/Feedbacks?filter=low&stars=2   (filter: unread, low; empty = all. stars: 1-5; empty = any)
    // Order: low ratings not handled yet, then other unread feedback, then read feedback; newest first in each group.
    public async Task<IActionResult> Index(string? filter, int? stars)
    {
        var query = _db.Feedbacks.Include(f => f.Customer).AsQueryable();
        if (filter == "unread") query = query.Where(f => !f.IsRead);
        else if (filter == "low") query = query.Where(f => f.Rating <= Feedback.LowRating);
        else filter = null;

        if (stars is < 1 or > 5) stars = null;
        if (stars != null) query = query.Where(f => f.Rating == stars);

        // How many feedback have each rating (inside the chosen tab), for the star buttons
        var tab = _db.Feedbacks.AsQueryable();
        if (filter == "unread") tab = tab.Where(f => !f.IsRead);
        else if (filter == "low") tab = tab.Where(f => f.Rating <= Feedback.LowRating);
        ViewBag.StarCounts = await tab.GroupBy(f => f.Rating).Select(g => new { g.Key, N = g.Count() })
            .ToDictionaryAsync(x => (int)x.Key, x => x.N);
        ViewBag.Stars = stars;

        var list = await query
            .OrderBy(f => !f.IsRead && f.Rating <= Feedback.LowRating ? 0 : !f.IsRead ? 1 : 2)
            .ThenByDescending(f => f.CreatedAt)
            .ToListAsync();

        ViewBag.Filter = filter;
        ViewBag.UnreadCount = await _db.Feedbacks.CountAsync(f => !f.IsRead);
        ViewBag.LowCount = await _db.Feedbacks.CountAsync(f => f.Rating <= Feedback.LowRating);
        ViewBag.AllCount = await _db.Feedbacks.CountAsync();
        return View(list);
    }

    // POST /Admin/Feedbacks/MarkRead/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id, string? filter, int? stars)
    {
        var f = await _db.Feedbacks.FindAsync(id);
        if (f == null) return NotFound();
        f.IsRead = true;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { filter, stars });
    }

    // POST /Admin/Feedbacks/Reply/5
    // Emails the answer to the customer; only when the email is sent is the reply saved and the feedback marked as read.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int id, string? reply, string? filter, int? stars)
    {
        var f = await _db.Feedbacks.Include(x => x.Customer).FirstOrDefaultAsync(x => x.FeedbackId == id);
        if (f == null) return NotFound();

        reply = reply?.Trim();
        if (string.IsNullOrEmpty(reply) || reply.Length < MinReplyLength || reply.Length > MaxReplyLength)
        {
            TempData["Error"] = $"Please write a reply of {MinReplyLength} to {MaxReplyLength} characters.";
            return RedirectToAction(nameof(Index), new { filter, stars });
        }
        if (string.IsNullOrWhiteSpace(f.Customer?.Email))
        {
            TempData["Error"] = $"Feedback #{id} has no email address to reply to.";
            return RedirectToAction(nameof(Index), new { filter, stars });
        }

        try
        {
            var (subject, html) = FeedbackEmails.Reply(f, reply, _config);
            await _email.SendAsync(f.Customer.Email, f.Customer.FullName, subject, html);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not send the reply to feedback {FeedbackId}", id);
            TempData["Error"] = $"The reply could not be sent to {f.Customer.Email}: {ex.Message}. Nothing was saved; please try again.";
            return RedirectToAction(nameof(Index), new { filter, stars });
        }

        f.ReplyMessage = reply;
        f.RepliedAt = DateTime.Now;
        f.IsRead = true;
        await _db.SaveChangesAsync();

        TempData["Ok"] = $"Reply sent to {f.Customer.Email}.";
        return RedirectToAction(nameof(Index), new { filter, stars });
    }
}
