using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;

namespace Janus.Application.Reporting.Ports;

/// <summary>Read-side balances for net-worth reports.</summary>
public interface INetWorthReadModel
{
    Task<IReadOnlyDictionary<AccountType, decimal>> GetPostedFunctionalBalancesByAccountTypeAsync(
        Guid ledgerId,
        DateOnly asOfOn,
        CancellationToken cancellationToken);
}