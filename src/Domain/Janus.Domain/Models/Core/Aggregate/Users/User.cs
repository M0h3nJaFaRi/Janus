using Common.Domain.Core;

namespace Janus.Domain.Models.Core.Aggregate.Users;

/// <summary>
/// Minimal platform user (IDN-01 schema hook).
/// </summary>
public sealed class User : AggregateRoot<Guid>
{
    public string? Email { get; private set; }

    public string? Phone { get; private set; }

    public string DisplayName { get; private set; } = string.Empty;

    public string PreferredLocale { get; private set; } = "fa-IR";

    private User() { }

    public static User Create(
        Guid id,
        string displayName,
        string? email = null,
        string? phone = null,
        string preferredLocale = "fa-IR")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        return new User(id)
        {
            DisplayName = displayName.Trim(),
            Email = NormalizeOptional(email),
            Phone = NormalizeOptional(phone),
            PreferredLocale = string.IsNullOrWhiteSpace(preferredLocale) ? "fa-IR" : preferredLocale.Trim(),
        };
    }

    private User(Guid id) : base(id) { }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}