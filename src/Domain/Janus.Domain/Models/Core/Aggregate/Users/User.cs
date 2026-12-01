using Common.Domain.Core;

namespace Janus.Domain.Models.Core.Aggregate.Users;

/// <summary>
/// Platform identity record for authentication and profile hooks (IDN-01).
/// </summary>
public sealed class User : AggregateRoot<Guid>
{
    /// <summary>
    /// Unique email when the user signs in with email.
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// E.164 normalized phone when the user signs in with SMS.
    /// </summary>
    public string? Phone { get; private set; }

    /// <summary>
    /// Name shown in the product UI.
    /// </summary>
    public string DisplayName { get; private set; }

    /// <summary>
    /// BCP 47 locale for localized responses (e.g. fa-IR, en-US).
    /// </summary>
    public string PreferredLocale { get; private set; }

    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private User()
    {
        DisplayName = null!;
        PreferredLocale = null!;
    }

    /// <summary>
    /// Creates a new platform user.
    /// </summary>
    /// <param name="id">User identifier.</param>
    /// <param name="displayName">Display name.</param>
    /// <param name="email">Optional email.</param>
    /// <param name="phone">Optional phone.</param>
    /// <param name="preferredLocale">Locale; defaults to fa-IR when omitted.</param>
    public static User Create(
        Guid id,
        string displayName,
        string? email = null,
        string? phone = null,
        string preferredLocale = "fa-IR")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        var locale = string.IsNullOrWhiteSpace(preferredLocale) ? "fa-IR" : preferredLocale.Trim();

        return new User(id)
        {
            DisplayName = displayName.Trim(),
            Email = NormalizeOptional(email),
            Phone = NormalizeOptional(phone),
            PreferredLocale = locale,
        };
    }

    private User(Guid id) : base(id)
    {
        DisplayName = null!;
        PreferredLocale = null!;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}