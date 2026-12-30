using Janus.Application.Contracts.LedgerTransactions;
using Janus.Application.Contracts.LedgerTransactions.Enums;
using Janus.Application.LedgerTransactions.Ports;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.ValueObjects;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.LedgerTransactions;

public sealed class LedgerTransactionSearchReadModel(JanusDbContext db) : ILedgerTransactionSearchReadModel
{
    public async Task<IReadOnlyList<LedgerTransactionDto>> SearchAsync(
        Guid ledgerId,
        LedgerTransactionSearchSpec spec,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(spec);
        spec.Validate();

        var query = db.LedgerTransactions.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId);

        if (spec.OccurredOnFrom is { } from)
            query = query.Where(t => t.OccurredOn >= from);

        if (spec.OccurredOnTo is { } to)
            query = query.Where(t => t.OccurredOn <= to);

        if (spec.AmountMin is { } amountMin)
            query = query.Where(t => t.Amount >= amountMin);

        if (spec.AmountMax is { } amountMax)
            query = query.Where(t => t.Amount <= amountMax);

        if (spec.Kinds.Count > 0)
        {
            var kinds = spec.Kinds.ToList();
            query = query.Where(t => kinds.Contains(t.Kind));
        }

        if (spec.PrimaryAccountIds.Count > 0)
        {
            var accountIds = spec.PrimaryAccountIds.ToList();
            query = query.Where(t => accountIds.Contains(t.PrimaryAccountId));
        }

        if (spec.CategoryId is { } categoryId)
        {
            query = query.Where(t =>
                db.LedgerTransactionCategorySplits.Any(s =>
                    s.LedgerId == ledgerId
                    && s.LedgerTransactionId == t.Id
                    && s.CategoryId == categoryId));
        }

        if (spec.TagId is { } tagId)
        {
            query = query.Where(t =>
                db.LedgerTransactionTagLinks.Any(l =>
                    l.LedgerId == ledgerId
                    && l.LedgerTransactionId == t.Id
                    && l.TagId == tagId));
        }

        if (!string.IsNullOrWhiteSpace(spec.MemoContains))
        {
            var pattern = spec.MemoContains.Trim();
            query = query.Where(t => t.Memo != null && Microsoft.EntityFrameworkCore.EF.Functions.Like(t.Memo, $"%{pattern}%"));
        }

        var rows = await query
            .OrderByDescending(t => t.OccurredOn)
            .ThenByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return rows.Select(ToDto).ToList();
    }

    private static LedgerTransactionDto ToDto(Domain.Models.Core.Aggregate.LedgerTransactions.LedgerTransaction transaction) =>
        new(
            transaction.Id,
            transaction.LedgerId,
            (LedgerTransactionKindApi)transaction.Kind,
            transaction.JournalEntryId,
            transaction.OccurredOn,
            transaction.Amount,
            transaction.CurrencyCode,
            transaction.PrimaryAccountId,
            transaction.CounterAccountId,
            transaction.Memo,
            transaction.ProjectId);
}