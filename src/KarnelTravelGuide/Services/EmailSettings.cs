namespace KarnelTravelGuide.Services;

/// <summary>
/// Outgoing mail settings, read from the "Email" section of appsettings.json.
/// If SmtpHost is empty the email is not sent over the network: it is saved as an .eml
/// file in PickupFolder instead, so the feature can be tested without a mail server.
/// </summary>
public class EmailSettings
{
    public string FromAddress { get; set; } = "admin@karnel.com";
    public string FromName { get; set; } = "Karnel Travels";
    public string? SmtpHost { get; set; }
    public int SmtpPort { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string PickupFolder { get; set; } = "App_Data/OutgoingMail";

    /// <summary>Where staff alerts go (for example a new 1-2 star feedback). Optional.</summary>
    public string? StaffAddress { get; set; }

    /// <summary>
    /// The address for staff alerts: StaffAddress when it is set, otherwise the SMTP account
    /// (Username, the mailbox the site sends from), otherwise FromAddress.
    /// </summary>
    public string StaffRecipient() =>
        !string.IsNullOrWhiteSpace(StaffAddress) ? StaffAddress.Trim()
        : !string.IsNullOrWhiteSpace(Username) && Username.Contains('@') ? Username.Trim()
        : FromAddress;
}
