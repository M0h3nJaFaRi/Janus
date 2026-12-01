using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Accounts.Events;
using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Accounts;

/// <summary>
/// Chart-of-accounts node within a ledger (LED-08).
/// </summary>
public sealed class Account : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>
    /// Ledger that owns this account.
    /// </summary>
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Optional human-readable code unique per ledger.
    /// </summary>
    public string? Code { get; private set; }

    /// <summary>
    /// Display name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Account classification.
    /// </summary>
    public AccountType Type { get; private set; }

    /// <summary>
    /// Functional currency for postings to this account.
    /// </summary>
    public string CurrencyCode { get; private set; }

    /// <summary>
    /// System-managed account (e.g. FX clearing) when true.
    /// </summary>
    public bool IsSystem { get; private set; }

    /// <summary>
    /// Optional parent for hierarchy.
    /// </summary>
    public Guid? ParentAccountId { get; private set; }

    private Account()
    {
        Name = null!;
        CurrencyCode = null!;
    }

    /// <summary>
    /// Creates a ledger account.
    /// </summary>
    public static Account Create(
        Guid id,
        Guid ledgerId,
        string name,
        AccountType type,
        string currencyCode,
        string? code = null,
        bool isSystem = false,
        Guid? parentAccountId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var account = new Account(id, createdBy)
        {
            LedgerId = ledgerId,
            Name = name.Trim(),
            Type = type,
            CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
            Code = string.IsNullOrWhiteSpace(code) ? null : code.Trim(),
            IsSystem = isSystem,
            ParentAccountId = parentAccountId,
        };

        account.RaiseDomainEvent(new AccountCreatedEvent(ledgerId, account.Id, at));
        return account;
    }

    /// <summary>
    /// Updates editable metadata (not posted journal history).
    /// </summary>
    public void Rename(string name, string? code, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        Code = string.IsNullOrWhiteSpace(code) ? null : code.Trim();
        Touch(modifiedBy);
        RaiseDomainEvent(new AccountEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Soft-deletes the account.
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new AccountDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private Account(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
        CurrencyCode = null!;
    }
}