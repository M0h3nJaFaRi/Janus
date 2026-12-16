using System.Text.Json;
using Janus.Application.Contracts.Ledger.BulkEdit;
using Janus.Application.Contracts.Ledger.Payees;
using Janus.Application.Contracts.Ledger.Search;
using Janus.Application.Contracts.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Aggregate.BulkEdits;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.ValueObjects;
using Janus.Domain.Models.Core.Aggregate.Payees;
using Janus.Domain.Models.Core.Aggregate.Payees.Entities;
using Janus.Domain.Models.Core.Aggregate.SavedSearches;

namespace Janus.Application.LedgerProductivity;

internal static class LedgerProductivityMapper
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static LedgerPayeeDto ToDto(LedgerPayee payee) =>
        new(payee.Id, payee.LedgerId, payee.DisplayName);

    public static LedgerPayeeAliasDto ToDto(LedgerPayeeAlias alias) =>
        new(alias.Id, alias.LedgerId, alias.LedgerPayeeId, alias.AliasText);

    public static LedgerBulkEditSessionDto ToDto(LedgerBulkEditSession session) =>
        new(
            session.Id,
            session.LedgerId,
            session.Status == LedgerBulkEditSessionStatus.Applied ? "Applied" : "Undone",
            session.Changes.Count,
            session.CreatedAt);

    public static LedgerTransactionSearchSpec ToDomain(LedgerTransactionSearchSpecDto dto)
    {
        var kinds = dto.Kinds?.Select(k => (LedgerTransactionKind)k).ToList() ?? [];
        return new LedgerTransactionSearchSpec
        {
            OccurredOnFrom = dto.OccurredOnFrom,
            OccurredOnTo = dto.OccurredOnTo,
            AmountMin = dto.AmountMin,
            AmountMax = dto.AmountMax,
            Kinds = kinds,
            PrimaryAccountIds = dto.PrimaryAccountIds ?? [],
            CategoryId = dto.CategoryId,
            TagId = dto.TagId,
            MemoContains = dto.MemoContains,
        };
    }

    public static LedgerTransactionSearchSpecDto ToDto(LedgerTransactionSearchSpec spec) =>
        new(
            spec.OccurredOnFrom,
            spec.OccurredOnTo,
            spec.AmountMin,
            spec.AmountMax,
            spec.Kinds.Select(k => (LedgerTransactionKindApi)k).ToList(),
            spec.PrimaryAccountIds.ToList(),
            spec.CategoryId,
            spec.TagId,
            spec.MemoContains);

    public static string SerializeSpec(LedgerTransactionSearchSpecDto spec) =>
        JsonSerializer.Serialize(spec, JsonOptions);

    public static LedgerTransactionSearchSpecDto DeserializeSpec(string json) =>
        JsonSerializer.Deserialize<LedgerTransactionSearchSpecDto>(json, JsonOptions)
        ?? throw new InvalidOperationException("Invalid saved search spec JSON.");

    public static LedgerSavedSearchFilterDto ToDto(LedgerSavedSearchFilter filter) =>
        new(filter.Id, filter.LedgerId, filter.Name, DeserializeSpec(filter.QuerySpecJson));
}