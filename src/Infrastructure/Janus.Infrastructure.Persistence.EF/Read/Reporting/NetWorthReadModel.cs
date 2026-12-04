using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Enums;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.Reporting;

/// <summary>Ledger account balances for net worth (AST-07).</summary>
public sealed class NetWorthReadModel(JanusDbContext db) : INetWorthReadModel
{
    public async Task<IReadOnlyDictionary<AccountType, decimal>> GetPostedFunctionalBalancesByAccountTypeAsync(
        Guid ledgerId,
        DateOnly asOfOn,
        CancellationToken cancellationToken)
    {
        var rows = await (
            from line in db.JournalLines.AsNoTracking()
            join entry in db.JournalEntries.AsNoTracking() on line.JournalEntryId equals entry.Id
            join account in db.Accounts.AsNoTracking() on line.AccountId equals account.Id
            where entry.LedgerId == ledgerId
                  && account.LedgerId == ledgerId
                  && entry.Status == JournalEntryStatus.Posted
                  && entry.OccurredOn <= asOfOn
                  && account.DeletedAt == null
                  && (account.Type == AccountType.Asset || account.Type == AccountType.Liability)
            group line by account.Type into g
            select new
            {
                Type = g.Key,
                Balance = g.Sum(x => x.FunctionalAmount ?? x.SignedAmount),
            }).ToListAsync(cancellationToken).ConfigureAwait(false);

        return rows.ToDictionary(r => r.Type, r => r.Balance);
    }

    public async Task<IReadOnlyList<AccountFunctionalBalanceRow>> GetPostedFunctionalBalancesByAccountAsync(
        Guid ledgerId,
        DateOnly asOfOn,
        CancellationToken cancellationToken)
    {
        var rows = await (
            from line in db.JournalLines.AsNoTracking()
            join entry in db.JournalEntries.AsNoTracking() on line.JournalEntryId equals entry.Id
            join account in db.Accounts.AsNoTracking() on line.AccountId equals account.Id
            where entry.LedgerId == ledgerId
                  && account.LedgerId == ledgerId
                  && entry.Status == JournalEntryStatus.Posted
                  && entry.OccurredOn <= asOfOn
                  && account.DeletedAt == null
            group line by new { account.Id, account.Name, account.Type } into g
            select new AccountFunctionalBalanceRow(
                g.Key.Id,
                g.Key.Name,
                g.Key.Type,
                g.Sum(x => x.FunctionalAmount ?? x.SignedAmount)))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return rows;
    }
}