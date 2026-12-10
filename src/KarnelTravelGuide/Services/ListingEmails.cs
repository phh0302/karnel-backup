using System.Net;
using KarnelTravelGuide.Models.Entities;

namespace KarnelTravelGuide.Services;

/// <summary>Emails sent to business owners about their "List your business" request.</summary>
public static class ListingEmails
{
    /// <summary>"We received your request" email, sent right after the form is submitted.</summary>
    public static (string Subject, string Html) Received(BusinessListing l, IConfiguration config)
    {
        string company = config["Company:Name"] ?? "Karnel Travels";
        string subject = $"{company} - We received your request to list {l.Name}";
        string body = $@"<p>Dear {E(l.OwnerName)},</p>
<p>Thank you for asking to list <b>{E(l.Name)}</b> ({E(l.PlaceType.ToLowerInvariant())}) on {E(company)}.
Your request number is <b>#{l.ListingId}</b>. Our team will check the details and photos and reply by email,
usually within 2 working days.</p>";
        return (subject, Wrap("Request received", body, config));
    }

    /// <summary>"Your business is now listed" email with a link to the new page.</summary>
    public static (string Subject, string Html) Approved(BusinessListing l, string pageUrl, IConfiguration config)
    {
        string company = config["Company:Name"] ?? "Karnel Travels";
        string subject = $"{company} - {l.Name} is now listed";
        string note = string.IsNullOrWhiteSpace(l.AdminNote) ? "" : $"<p>Note from our team: {E(l.AdminNote)}</p>";
        string body = $@"<p>Dear {E(l.OwnerName)},</p>
<p>Good news: your request <b>#{l.ListingId}</b> was approved and <b>{E(l.Name)}</b> is now shown on {E(company)}.</p>
<p><a href=""{E(pageUrl)}"" style=""color:#0b6e75"">View your page</a></p>
{note}
<p>To change the information or photos later, reply to this email or call our hotline {E(config["Company:Hotline"])}.</p>";
        return (subject, Wrap("Your business is listed", body, config));
    }

    /// <summary>"We could not list your business" email with the reason given by the admin.</summary>
    public static (string Subject, string Html) Rejected(BusinessListing l, IConfiguration config)
    {
        string company = config["Company:Name"] ?? "Karnel Travels";
        string subject = $"{company} - About your request to list {l.Name}";
        string body = $@"<p>Dear {E(l.OwnerName)},</p>
<p>Thank you for your interest in {E(company)}. We are sorry, but we could not list <b>{E(l.Name)}</b> (request <b>#{l.ListingId}</b>) at this time.</p>
<p><b>Reason:</b> {E(l.AdminNote)}</p>
<p>You are welcome to send a new request with updated details.</p>";
        return (subject, Wrap("About your listing request", body, config));
    }

    private static string E(string? s) => WebUtility.HtmlEncode(s ?? "");

    /// <summary>Common layout of the emails (same look as the booking confirmation).</summary>
    private static string Wrap(string title, string body, IConfiguration config)
    {
        string company = config["Company:Name"] ?? "Karnel Travels";
        return $@"<!DOCTYPE html>
<html><body style=""font-family:Segoe UI,Arial,sans-serif;color:#222;line-height:1.5"">
<h2 style=""color:#0b6e75;margin-bottom:4px"">{E(title)}</h2>
{body}
<p>Best regards,<br/>{E(company)}</p>
<hr style=""border:none;border-top:1px solid #eee""/>
<p style=""font-size:12px;color:#888"">{E(config["Company:Address"])} · {E(config["Company:OpeningHours"])}</p>
</body></html>";
    }
}
