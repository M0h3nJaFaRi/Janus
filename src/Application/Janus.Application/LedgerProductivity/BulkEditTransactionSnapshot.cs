using System.Text.Json;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;

namespace Janus.Application.LedgerProductivity;

internal sealed record BulkEditTransactionSnapshot(
    string? Memo,
    IReadOnlyList<BulkEditSplitSnapshot> Splits,
    IReadOnlyList<Guid> TagIds)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static BulkEditTransactionSnapshot Capture(LedgerTransaction txn) =>
        new(
            txn.Memo,
            txn.CategorySplits.Select(s => new BulkEditSplitSnapshot(s.CategoryId, s.Amount)).ToList(),
            txn.TagLinks.Select(t => t.TagId).ToList());

    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    public static BulkEditTransactionSnapshot FromJson(string json) =>
        JsonSerializer.Deserialize<BulkEditTransactionSnapshot>(json, JsonOptions)
        ?? throw new InvalidOperationException("Invalid bulk-edit snapshot JSON.");
}

internal sealed record BulkEditSplitSnapshot(Guid CategoryId, decimal Amount);