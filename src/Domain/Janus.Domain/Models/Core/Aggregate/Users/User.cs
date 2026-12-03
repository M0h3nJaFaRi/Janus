using Common.Domain.Core;
using Janus.Domain.Models.Core.Aggregate.Users.Enums;
using Janus.Domain.Models.Core.Aggregate.Users.Events;
using Common.Domain.Events;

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
    /// CLT-01 client app lock mode (metadata for sync; secrets stay on device).
    /// </summary>
    public AppLockMode AppLockMode { get; private set; }

    /// <summary>
    /// CLT-02 hide monetary amounts in client UI when enabled.
    /// </summary>
    public bool HideAmountsEnabled { get; private set; }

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
    /// <param name="occurredAtUtc">UTC time for the created event.</param>
    public static User Create(
        Guid id,
        string displayName,
        string? email = null,
        string? phone = null,
        string preferredLocale = "fa-IR",
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        var locale = string.IsNullOrWhiteSpace(preferredLocale) ? "fa-IR" : preferredLocale.Trim();
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var user = new User(id)
        {
            DisplayName = displayName.Trim(),
            Email = NormalizeOptional(email),
            Phone = NormalizeOptional(phone),
            PreferredLocale = locale,
            AppLockMode = AppLockMode.None,
            HideAmountsEnabled = false,
        };

        user.RaiseDomainEvent(new UserCreatedEvent(user.Id, at));
        return user;
    }

    /// <summary>
    /// Updates profile fields.
    /// </summary>
    /// <param name="displayName">New display name.</param>
    /// <param name="email">New email.</param>
    /// <param name="phone">New phone.</param>
    /// <param name="preferredLocale">New locale.</param>
    /// <param name="modifiedBy">Actor snowflake id when known.</param>
    /// <param name="occurredAtUtc">UTC time for the edited event.</param>
    public void UpdateProfile(
        string displayName,
        string? email,
        string? phone,
        string preferredLocale,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        DisplayName = displayName.Trim();
        Email = NormalizeOptional(email);
        Phone = NormalizeOptional(phone);
        PreferredLocale = string.IsNullOrWhiteSpace(preferredLocale) ? "fa-IR" : preferredLocale.Trim();
        Touch(modifiedBy);

        RaiseDomainEvent(new UserEditedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Updates CLT-01/02 client preferences synced from devices (no lock secrets).
    /// </summary>
    public void UpdateClientSettings(
        AppLockMode appLockMode,
        bool hideAmountsEnabled,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        AppLockMode = appLockMode;
        HideAmountsEnabled = hideAmountsEnabled;
        Touch(modifiedBy);
        RaiseDomainEvent(new UserEditedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Soft-deletes the user.
    /// </summary>
    /// <param name="deletedBy">Actor snowflake id when known.</param>
    /// <param name="occurredAtUtc">UTC time for the deleted event.</param>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new UserDeletedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private User(Guid id) : base(id)
    {
        DisplayName = null!;
        PreferredLocale = null!;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}