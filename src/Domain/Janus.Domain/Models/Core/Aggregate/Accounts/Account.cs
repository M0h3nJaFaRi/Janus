using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Accounts.Events;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Accounts;

/// <summary>
/// Chart-of-accounts node within a ledger (LED-08).
/// </summary>
public sealed class Account : AggregateRoot<ulong>
{
    private Account() { }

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
    /// LED-01 classification when <see cref="Type"/> is <see cref="AccountType.Asset"/> and the account is user-facing.
    /// </summary>
    public LiquidAccountKind? LiquidKind { get; private set; }

    /// <summary>
    /// LED-12 classification when <see cref="Type"/> is <see cref="AccountType.Liability"/> and the account is user-facing.
    /// </summary>
    public LiabilityAccountKind? LiabilityKind { get; private set; }

    /// <summary>LED-11 budget scope for asset accounts; null for non-asset types.</summary>
    public BudgetParticipation? BudgetParticipation { get; private set; }

    /// <summary>
    /// Ledger that owns this account.
    /// </summary>
    public Ledger Ledger { get; private set; }
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Optional parent for hierarchy.
    /// </summary>
    public Account? Parent { get; private set; }
    public ulong? ParentId { get; private set; }

    /// <summary>
    /// Creates a ledger account.
    /// </summary>
    public static Account Create(Guid ledgerId,
                                 string name,
                                 AccountType type,
                                 string currencyCode,
                                 string? code = null,
                                 bool isSystem = false,
                                 LiquidAccountKind? liquidKind = null,
                                 LiabilityAccountKind? liabilityKind = null,
                                 BudgetParticipation? budgetParticipation = null,
                                 Account? parent = null,
                                 ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);

        if (liquidKind is not null && type != AccountType.Asset)
            throw new ArgumentException("Liquid kind applies only to asset accounts.", nameof(liquidKind));

        if (liabilityKind is not null && type != AccountType.Liability)
            throw new ArgumentException("Liability kind applies only to liability accounts.", nameof(liabilityKind));

        if (budgetParticipation is not null && type != AccountType.Asset)
            throw new ArgumentException("Budget participation applies only to asset accounts.", nameof(budgetParticipation));

        var account = new Account()
        {
            Type = type,
            Parent = null,
            ParentId = null,
            Name = name.Trim(),
            LedgerId = ledgerId,
            IsSystem = isSystem,
            LiquidKind = liquidKind,
            LiabilityKind = liabilityKind,
            BudgetParticipation = budgetParticipation
                ?? AccountBudgetParticipationDefaults.ForNewAccount(type, liquidKind),
            CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
            Code = string.IsNullOrWhiteSpace(code) ? null : code.Trim()
        };

        if (parent is not null)
        {
            account.Parent = parent;
            account.ParentId = parent.Id;
        }

        account.StampCreated(createdBy);
        
        account.RaiseDomainEvent(new AccountCreatedEvent(ledgerId, account.Id, DomainEventTiming.Resolve()));

        return account;
    }

    /// <summary>
    /// Updates editable metadata (not posted journal history).
    /// </summary>
    public void Update(Account incoming, ulong? modifiedBy = null)
    {
        ArgumentNullException.ThrowIfNull(incoming);

        Type = incoming.Type;
        Name = incoming.Name;
        Code = incoming.Code;
        IsSystem = incoming.IsSystem;
        LiquidKind = incoming.LiquidKind;
        LiabilityKind = incoming.LiabilityKind;
        BudgetParticipation = incoming.BudgetParticipation;
        LedgerId = incoming.LedgerId;
        ParentId = incoming.ParentId;
        CurrencyCode = incoming.CurrencyCode;

        Touch(modifiedBy);
        
        RaiseDomainEvent(new AccountEditedEvent(LedgerId, Id, DomainEventTiming.Resolve()));
    }

    /// <summary>Sets LED-11 participation for an asset account.</summary>
    public void SetBudgetParticipation(BudgetParticipation participation, ulong? modifiedBy = null)
    {
        if (Type != AccountType.Asset)
            throw new InvalidOperationException("Budget participation applies only to asset accounts.");

        BudgetParticipation = participation;
        Touch(modifiedBy);
        RaiseDomainEvent(new AccountEditedEvent(LedgerId, Id, DomainEventTiming.Resolve()));
    }

    /// <summary>
    /// Soft-deletes the account.
    /// </summary>
    public void Delete(ulong? deletedBy = null)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new AccountDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve()));
    }
}