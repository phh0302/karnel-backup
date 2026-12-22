namespace KarnelTravelGuide.Models;

/// <summary>
/// Patterns shared by the public forms (used in [RegularExpression] attributes, so they are
/// checked in the browser and again on the server).
/// </summary>
public static class InputRules
{
    /// <summary>
    /// Email: no spaces, one @, a dot in the domain and no two dots in a row.
    /// [EmailAddress] alone accepted "john smith@example.com" and "a@b".
    /// </summary>
    public const string Email = @"^(?!.*\.\.)[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$";

    /// <summary>One line only: names and subjects go into email subjects, where a line break breaks the email.</summary>
    public const string OneLine = @"^[^\r\n\t]*$";
}
