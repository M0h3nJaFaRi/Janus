using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;

/// <summary>Ledger-scoped webhook endpoint subscription (PLT-05).</summary>
public sealed class WebhookSubscription : AggregateRoot<Guid>, ILedgerScoped
{
    public const int MaxNameLength = 128;
    public const int MaxUrlLength = 2048;
    public const int MaxSecretLength = 256;
    public const int MaxEventFilterLength = 512;

    private WebhookSubscription() { }

    public Guid LedgerId { get; private set; }

    public string Name { get; private set; } = null!;

    public string TargetUrl { get; private set; } = null!;

    public string SigningSecret { get; private set; } = null!;

    public bool IsEnabled { get; private set; }

    /// <summary>Comma-separated event types; empty means all events.</summary>
    public string? EventFilter { get; private set; }

    public static WebhookSubscription Create(
        Guid id,
        Guid ledgerId,
        string name,
        string targetUrl,
        string signingSecret,
        bool isEnabled = true,
        string? eventFilter = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(signingSecret);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new WebhookSubscription(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetTargetUrl(targetUrl)
            .SetSigningSecret(signingSecret)
            .SetIsEnabled(isEnabled)
            .SetEventFilter(eventFilter);

        row.RaiseDomainEvent(new WebhookSubscriptionCreatedEvent(ledgerId, id, at));
        return row;
    }

    public void Update(
        string name,
        string targetUrl,
        bool isEnabled,
        string? eventFilter,
        string? signingSecret = null,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        SetName(name);
        SetTargetUrl(targetUrl);
        SetIsEnabled(isEnabled);
        SetEventFilter(eventFilter);
        if (!string.IsNullOrWhiteSpace(signingSecret))
            SetSigningSecret(signingSecret);

        Touch(modifiedBy);
        RaiseDomainEvent(new WebhookSubscriptionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new WebhookSubscriptionDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public bool AcceptsEventType(string eventType)
    {
        if (string.IsNullOrWhiteSpace(EventFilter))
            return true;

        return EventFilter.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Any(f => string.Equals(f, eventType, StringComparison.OrdinalIgnoreCase));
    }

    internal WebhookSubscription SetLedgerId(Guid ledgerId) { LedgerId = ledgerId; return this; }

    internal WebhookSubscription SetName(string name)
    {
        name = name.Trim();
        if (name.Length > MaxNameLength)
            throw new ArgumentOutOfRangeException(nameof(name));
        Name = name;
        return this;
    }

    internal WebhookSubscription SetTargetUrl(string targetUrl)
    {
        targetUrl = targetUrl.Trim();
        if (targetUrl.Length > MaxUrlLength)
            throw new ArgumentOutOfRangeException(nameof(targetUrl));
        TargetUrl = targetUrl;
        return this;
    }

    internal WebhookSubscription SetSigningSecret(string signingSecret)
    {
        signingSecret = signingSecret.Trim();
        if (signingSecret.Length > MaxSecretLength)
            throw new ArgumentOutOfRangeException(nameof(signingSecret));
        SigningSecret = signingSecret;
        return this;
    }

    internal WebhookSubscription SetIsEnabled(bool isEnabled) { IsEnabled = isEnabled; return this; }

    internal WebhookSubscription SetEventFilter(string? eventFilter)
    {
        if (string.IsNullOrWhiteSpace(eventFilter))
        {
            EventFilter = null;
            return this;
        }

        var trimmed = eventFilter.Trim();
        if (trimmed.Length > MaxEventFilterLength)
            throw new ArgumentOutOfRangeException(nameof(eventFilter));
        EventFilter = trimmed;
        return this;
    }

    private WebhookSubscription(Guid id, ulong? createdBy) : base(id, createdBy) { }
}