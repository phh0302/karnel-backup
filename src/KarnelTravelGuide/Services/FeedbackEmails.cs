using System.Net;
using KarnelTravelGuide.Models.Entities;

namespace KarnelTravelGuide.Services;

/// <summary>Email sent to a customer when staff answer their feedback from the admin Feedback page.</summary>
public static class FeedbackEmails
{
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
