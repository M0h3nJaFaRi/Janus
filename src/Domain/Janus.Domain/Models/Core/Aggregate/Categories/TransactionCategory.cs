using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.Categories;

/// <summary>
/// Hierarchical user category for classifying ledger transactions (LED-04).
/// </summary>
public sealed class TransactionCategory : AggregateRoot<Guid>, ILedgerScoped
{
    private TransactionCategory() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Display name.</summary>
    public string Name { get; private set; } = null!;

    /// <summary>Adjacency-list parent for hierarchy.</summary>
    public Guid? ParentId { get; private set; }

  /// <summary>Sort order among siblings.</summary>
  public int SortOrder { get; private set; }

    /// <summary>
    /// Creates a category within a ledger.
    /// </summary>
    public static TransactionCategory Create(
        Guid id,
        Guid ledgerId,
        string name,
        Guid? parentId = null,
        int sortOrder = 0,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new TransactionCategory(id, createdBy)
        {
            LedgerId = ledgerId,
            Name = name.Trim(),
            ParentId = parentId,
            SortOrder = sortOrder,
        };
    }

    /// <summary>
    /// Renames or reparents the category.
    /// </summary>
    public void Update(string name, Guid? parentId, int sortOrder, ulong? modifiedBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        ParentId = parentId;
        SortOrder = sortOrder;
        Touch(modifiedBy);
    }

    /// <summary>Soft-deletes the category.</summary>
    public void Delete(ulong? deletedBy = null) => MarkAsRemoved(deletedBy);

    private TransactionCategory(Guid id, ulong? createdBy) : base(id, createdBy) { }
}