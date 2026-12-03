using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.Tags;

/// <summary>
/// Free-form tag on ledger transactions (LED-05).
/// </summary>
public sealed class TransactionTag : AggregateRoot<Guid>, ILedgerScoped
{
    private TransactionTag() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Case-insensitive unique name per ledger (enforced in application).</summary>
    public string Name { get; private set; } = null!;

    public static TransactionTag Create(Guid id, Guid ledgerId, string name, ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new TransactionTag(id, createdBy)
        {
            LedgerId = ledgerId,
            Name = name.Trim(),
        };
    }

    public void Rename(string name, ulong? modifiedBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        Touch(modifiedBy);
    }

    public void Delete(ulong? deletedBy = null) => MarkAsRemoved(deletedBy);

    private TransactionTag(Guid id, ulong? createdBy) : base(id, createdBy) { }
}