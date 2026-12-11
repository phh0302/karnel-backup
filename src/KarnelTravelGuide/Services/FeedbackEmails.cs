using System.Net;
using KarnelTravelGuide.Models.Entities;

namespace KarnelTravelGuide.Services;

/// <summary>Emails about feedback: the reply to a customer, and the alert to staff about a low rating.</summary>
public static class FeedbackEmails
{
    /// <summary>Alert to staff about a new 1-2 star feedback, with the customer's details and a link to the admin page.</summary>
    public static (string Subject, string Html) LowRatingAlert(Feedback f, string adminLink, IConfiguration config)
    {
        string E(string? s) => WebUtility.HtmlEncode(s ?? "");
        string company = config["Company:Name"] ?? "Karnel Travels";
        string stars = new string('★', f.Rating) + new string('☆', 5 - f.Rating);
        string subject = $"[{company}] Low rating {f.Rating}/5 from {f.Customer?.FullName}" +
                         (string.IsNullOrWhiteSpace(f.Subject) ? "" : $": {f.Subject}");

        string html = $@"<!DOCTYPE html>
<html><body style=""font-family:Segoe UI,Arial,sans-serif;color:#222;line-height:1.5"">
<h2 style=""color:#c0392b;margin-bottom:4px"">New low-rated feedback ({f.Rating}/5)</h2>
<p style=""font-size:20px;color:#c0392b;margin:4px 0"">{stars}</p>
<table style=""border-collapse:collapse;border:1px solid #ddd"">
  <tr><td style=""padding:6px 12px;color:#666"">Customer</td><td style=""padding:6px 12px"">{E(f.Customer?.FullName)}</td></tr>
  <tr><td style=""padding:6px 12px;color:#666"">Email</td><td style=""padding:6px 12px"">{E(f.Customer?.Email)}</td></tr>
  <tr><td style=""padding:6px 12px;color:#666"">Phone</td><td style=""padding:6px 12px"">{E(f.Customer?.Phone)}</td></tr>
  <tr><td style=""padding:6px 12px;color:#666"">Sent</td><td style=""padding:6px 12px"">{f.CreatedAt:dd/MM/yyyy HH:mm}</td></tr>
  <tr><td style=""padding:6px 12px;color:#666"">Subject</td><td style=""padding:6px 12px"">{E(f.Subject ?? "(no subject)")}</td></tr>
</table>
<p style=""white-space:pre-line;border-left:3px solid #c0392b;padding:6px 12px;background:#fdf3f2"">{E(f.Message)}</p>
<p><a href=""{E(adminLink)}"" style=""color:#0b6e75"">Open the low-rated feedback in the admin area</a> to call the customer or reply by email.</p>
</body></html>";
        return (subject, html);
    }

    /// <summary>Subject and HTML body of the reply; the customer's own feedback is quoted below the answer.</summary>
    public static (string Subject, string Html) Reply(Feedback f, string reply, IConfiguration config)
    {
        string E(string? s) => WebUtility.HtmlEncode(s ?? "");
        string company = config["Company:Name"] ?? "Karnel Travels";
        string subject = string.IsNullOrWhiteSpace(f.Subject)
            ? $"{company} - Reply to your feedback"
            : $"{company} - Re: {f.Subject}";

        // Keep the line breaks the staff member typed
        string answer = E(reply).Replace("\r\n", "\n").Replace("\n", "<br/>");

        string html = $@"<!DOCTYPE html>
<html><body style=""font-family:Segoe UI,Arial,sans-serif;color:#222;line-height:1.5"">
<h2 style=""color:#0b6e75;margin-bottom:4px"">Thank you for your feedback</h2>
<p>Dear {E(f.Customer?.FullName)},</p>
<p>{answer}</p>
<p>Best regards,<br/>{E(company)}</p>
<div style=""margin-top:16px;padding:10px 14px;border-left:3px solid #ddd;color:#666;font-size:13px"">
  <div>Your feedback of {f.CreatedAt:dd/MM/yyyy} ({f.Rating}/5){(string.IsNullOrWhiteSpace(f.Subject) ? "" : ": " + E(f.Subject))}</div>
  <div style=""margin-top:4px"">{E(f.Message)}</div>
</div>
<hr style=""border:none;border-top:1px solid #eee""/>
<p style=""font-size:12px;color:#888"">{E(config["Company:Address"])} · Hotline {E(config["Company:Hotline"])}</p>
</body></html>";
        return (subject, html);
    }
}
