using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.Users.Enums;
using Janus.Domain.Models.Core.Aggregate.Users.Events;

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

    private User(Guid id) : base(id)
    {
        DisplayName = null!;
        PreferredLocale = null!;
    }

    /// <summary>
    /// Creates a new platform user.
    /// </summary>
    public static User Create(
        Guid id,
        string displayName,
        string? email = null,
        string? phone = null,
        string preferredLocale = "fa-IR",
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var user = new User(id)
            .SetDisplayName(displayName)
            .SetEmail(email)
            .SetPhone(phone)
            .SetPreferredLocale(preferredLocale)
            .SetAppLockMode(AppLockMode.None)
            .SetHideAmountsEnabled(false);

        user.RaiseDomainEvent(new UserCreatedEvent(user.Id, at));
        return user;
    }

    /// <summary>
    /// Applies editable fields from <paramref name="input"/>.
    /// </summary>
    public void Update(User input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetDisplayName(input.DisplayName);
        SetEmail(input.Email);
        SetPhone(input.Phone);
        SetPreferredLocale(input.PreferredLocale);
        SetAppLockMode(input.AppLockMode);
        SetHideAmountsEnabled(input.HideAmountsEnabled);

        Touch(modifiedBy);
        RaiseDomainEvent(new UserEditedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Updates profile fields.
    /// </summary>
    public void UpdateProfile(
        string displayName,
        string? email,
        string? phone,
        string preferredLocale,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var normalizedLocale = string.IsNullOrWhiteSpace(preferredLocale) ? "fa-IR" : preferredLocale.Trim();
        var normalizedEmail = NormalizeOptional(email);
        var normalizedPhone = NormalizeOptional(phone);
        var normalizedName = displayName.Trim();

        if (DisplayName == normalizedName
            && Email == normalizedEmail
            && Phone == normalizedPhone
            && PreferredLocale == normalizedLocale)
        {
            return;
        }

        SetDisplayName(displayName);
        SetEmail(email);
        SetPhone(phone);
        SetPreferredLocale(preferredLocale);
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
        if (AppLockMode == appLockMode && HideAmountsEnabled == hideAmountsEnabled)
            return;

        SetAppLockMode(appLockMode);
        SetHideAmountsEnabled(hideAmountsEnabled);
        Touch(modifiedBy);
        RaiseDomainEvent(new UserEditedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Soft-deletes the user.
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new UserDeletedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal User SetDisplayName(string displayName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        DisplayName = displayName.Trim();
        return this;
    }

    internal User SetEmail(string? email)
    {
        Email = NormalizeOptional(email);
        return this;
    }

    internal User SetPhone(string? phone)
    {
        Phone = NormalizeOptional(phone);
        return this;
    }

    internal User SetPreferredLocale(string preferredLocale)
    {
        PreferredLocale = string.IsNullOrWhiteSpace(preferredLocale) ? "fa-IR" : preferredLocale.Trim();
        return this;
    }

    internal User SetAppLockMode(AppLockMode appLockMode)
    {
        AppLockMode = appLockMode;
        return this;
    }

    internal User SetHideAmountsEnabled(bool hideAmountsEnabled)
    {
        HideAmountsEnabled = hideAmountsEnabled;
        return this;
    }

    internal bool HasChanges(User input) =>
        DisplayName != input.DisplayName
        || Email != input.Email
        || Phone != input.Phone
        || PreferredLocale != input.PreferredLocale
        || AppLockMode != input.AppLockMode
        || HideAmountsEnabled != input.HideAmountsEnabled;

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}