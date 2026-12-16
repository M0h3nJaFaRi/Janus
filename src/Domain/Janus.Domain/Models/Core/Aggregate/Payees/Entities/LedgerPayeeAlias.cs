using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Payees.Entities;

/// <summary>Maps a raw memo/payee string to a canonical <see cref="LedgerPayee"/> (LED-14).</summary>
public sealed class LedgerPayeeAlias : Entity<Guid>, ILedgerScoped
{
    private LedgerPayeeAlias() { }

    public Guid LedgerId { get; private set; }

    public Guid LedgerPayeeId { get; private set; }

    public string AliasText { get; private set; } = null!;

    public string AliasNormalized { get; private set; } = null!;

    public static LedgerPayeeAlias Create(
        Guid id,
        Guid ledgerId,
        Guid ledgerPayeeId,
        string aliasText,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(aliasText);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new LedgerPayeeAlias(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetLedgerPayeeId(ledgerPayeeId)
            .SetAliasText(aliasText.Trim())
            .SetAliasNormalized(PayeeTextNormalizer.Normalize(aliasText));

        _ = at;
        return row;
    }

    internal LedgerPayeeAlias SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal LedgerPayeeAlias SetLedgerPayeeId(Guid ledgerPayeeId)
    {
        LedgerPayeeId = ledgerPayeeId;
        return this;
    }

    internal LedgerPayeeAlias SetAliasText(string aliasText)
    {
        AliasText = aliasText;
        return this;
    }

    internal LedgerPayeeAlias SetAliasNormalized(string aliasNormalized)
    {
        AliasNormalized = aliasNormalized;
        return this;
    }

    private LedgerPayeeAlias(Guid id, ulong? createdBy) : base(id, createdBy) { }
}