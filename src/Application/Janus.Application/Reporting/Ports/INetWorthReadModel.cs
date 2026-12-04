using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;

namespace Janus.Application.Reporting.Ports;

/// <summary>Read-side balances for net-worth reports.</summary>
public interface INetWorthReadModel
{
    Task<IReadOnlyDictionary<AccountType, decimal>> GetPostedFunctionalBalancesByAccountTypeAsync(
        Guid ledgerId,
        DateOnly asOfOn,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<AccountFunctionalBalanceRow>> GetPostedFunctionalBalancesByAccountAsync(
        Guid ledgerId,
        DateOnly asOfOn,
        CancellationToken cancellationToken);
}

public sealed record AccountFunctionalBalanceRow(
    ulong AccountId,
    string Name,
    AccountType Type,
    decimal FunctionalBalance);