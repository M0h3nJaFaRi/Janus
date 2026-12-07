using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Accounts.Events;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Accounts;

/// <summary>
/// Chart-of-accounts node within a ledger (LED-08).
/// </summary>
public sealed class Account : AggregateRoot<ulong>, ILedgerScoped
{
    private Account()
    {
        Name = null!;
        CurrencyCode = null!;
    }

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

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Optional parent account id for hierarchy.
    /// </summary>
    public ulong? ParentId { get; private set; }

    /// <summary>
    /// Creates a ledger account.
    /// </summary>
    public static Account Create(
        Guid ledgerId,
        string name,
        AccountType type,
        string currencyCode,
        string? code = null,
        bool isSystem = false,
        LiquidAccountKind? liquidKind = null,
        LiabilityAccountKind? liabilityKind = null,
        BudgetParticipation? budgetParticipation = null,
        ulong? parentId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (liquidKind is not null && type != AccountType.Asset)
            throw new ArgumentException("Liquid kind applies only to asset accounts.", nameof(liquidKind));

        if (liabilityKind is not null && type != AccountType.Liability)
            throw new ArgumentException("Liability kind applies only to liability accounts.", nameof(liabilityKind));

        if (budgetParticipation is not null && type != AccountType.Asset)
            throw new ArgumentException("Budget participation applies only to asset accounts.", nameof(budgetParticipation));

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var account = new Account()
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetType(type)
            .SetCurrencyCode(currencyCode)
            .SetCode(code)
            .SetIsSystem(isSystem)
            .SetLiquidKind(liquidKind)
            .SetLiabilityKind(liabilityKind)
            .SetBudgetParticipation(
                budgetParticipation ?? AccountBudgetParticipationDefaults.ForNewAccount(type, liquidKind))
            .SetParentId(parentId);

        account.StampCreated(createdBy);
        account.RaiseDomainEvent(new AccountCreatedEvent(ledgerId, account.Id, at));
        return account;
    }

    /// <summary>
    /// Applies editable metadata from <paramref name="input"/>.
    /// </summary>
    public void Update(Account input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetType(input.Type);
        SetName(input.Name);
        SetCode(input.Code);
        SetIsSystem(input.IsSystem);
        SetLiquidKind(input.LiquidKind);
        SetLiabilityKind(input.LiabilityKind);
        SetBudgetParticipation(input.BudgetParticipation);
        SetLedgerId(input.LedgerId);
        SetParentId(input.ParentId);
        SetCurrencyCode(input.CurrencyCode);

        Touch(modifiedBy);
        RaiseDomainEvent(new AccountEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Sets LED-11 participation for an asset account.</summary>
    public void SetBudgetParticipation(BudgetParticipation participation, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Type != AccountType.Asset)
            throw new InvalidOperationException("Budget participation applies only to asset accounts.");

        if (BudgetParticipation == participation)
            return;

        BudgetParticipation = participation;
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

    internal Account SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal Account SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        return this;
    }

    internal Account SetType(AccountType type)
    {
        Type = type;
        return this;
    }

    internal Account SetCurrencyCode(string currencyCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        return this;
    }

    internal Account SetCode(string? code)
    {
        Code = string.IsNullOrWhiteSpace(code) ? null : code.Trim();
        return this;
    }

    internal Account SetIsSystem(bool isSystem)
    {
        IsSystem = isSystem;
        return this;
    }

    internal Account SetLiquidKind(LiquidAccountKind? liquidKind)
    {
        LiquidKind = liquidKind;
        return this;
    }

    internal Account SetLiabilityKind(LiabilityAccountKind? liabilityKind)
    {
        LiabilityKind = liabilityKind;
        return this;
    }

    internal Account SetBudgetParticipation(BudgetParticipation? budgetParticipation)
    {
        BudgetParticipation = budgetParticipation;
        return this;
    }

    internal Account SetParentId(ulong? parentId)
    {
        ParentId = parentId;
        return this;
    }

    internal bool HasChanges(Account input) =>
        Type != input.Type
        || Name != input.Name
        || Code != input.Code
        || IsSystem != input.IsSystem
        || LiquidKind != input.LiquidKind
        || LiabilityKind != input.LiabilityKind
        || BudgetParticipation != input.BudgetParticipation
        || LedgerId != input.LedgerId
        || ParentId != input.ParentId
        || CurrencyCode != input.CurrencyCode;
}