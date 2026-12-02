using System.Net;
using KarnelTravelGuide.Models.Entities;

namespace KarnelTravelGuide.Services;

/// <summary>Builds the emails sent to customers about their bookings.</summary>
public static class BookingEmails
{
    /// <summary>Subject and HTML body of the "booking confirmed" email.</summary>
    public static (string Subject, string Html) Confirmation(Booking b, string serviceName, IConfiguration config)
    {
        string E(string? s) => WebUtility.HtmlEncode(s ?? "");
        string company = config["Company:Name"] ?? "Karnel Travels";

        string subject = $"{company} - Booking #{b.BookingId} confirmed";

        string noteRow = string.IsNullOrWhiteSpace(b.Note)
            ? ""
            : $"<tr><td style=\"padding:6px 12px;color:#666\">Your note</td><td style=\"padding:6px 12px\">{E(b.Note)}</td></tr>";

        string html = $@"<!DOCTYPE html>
<html><body style=""font-family:Segoe UI,Arial,sans-serif;color:#222;line-height:1.5"">
<h2 style=""color:#0b6e75;margin-bottom:4px"">Your booking is confirmed</h2>
<p>Dear {E(b.Customer?.FullName)},</p>
<p>Thank you for booking with {E(company)}. Our staff has confirmed your booking below and reserved it for you.</p>
<table style=""border-collapse:collapse;border:1px solid #ddd"">
  <tr><td style=""padding:6px 12px;color:#666"">Booking number</td><td style=""padding:6px 12px""><b>#{b.BookingId}</b></td></tr>
  <tr><td style=""padding:6px 12px;color:#666"">Service</td><td style=""padding:6px 12px"">{E(b.ServiceType)}: {E(serviceName)}</td></tr>
  <tr><td style=""padding:6px 12px;color:#666"">Travel date</td><td style=""padding:6px 12px"">{b.TravelDate:dd/MM/yyyy}</td></tr>
  <tr><td style=""padding:6px 12px;color:#666"">Number of people</td><td style=""padding:6px 12px"">{b.NumberOfPeople}</td></tr>
  <tr><td style=""padding:6px 12px;color:#666"">Quantity</td><td style=""padding:6px 12px"">{b.Quantity}</td></tr>
  {noteRow}
</table>
<p>If you need to change or cancel this booking, please call our hotline {E(config["Company:Hotline"])} or reply to this email.</p>
<p>We wish you a great trip!<br/>{E(company)}</p>
<hr style=""border:none;border-top:1px solid #eee""/>
<p style=""font-size:12px;color:#888"">{E(config["Company:Address"])} · {E(config["Company:OpeningHours"])}</p>
</body></html>";

        return (subject, html);
    }
}
