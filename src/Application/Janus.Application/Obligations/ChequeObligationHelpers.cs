using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Application.Obligations;

internal static class ChequeObligationHelpers
{
    public static void ValidateObligationAccount(Account account, ObligationDirection direction, string currencyCode)
    {
        var code = currencyCode.Trim().ToUpperInvariant();
        if (!string.Equals(account.CurrencyCode, code, StringComparison.Ordinal))
            throw new InvalidOperationException("Obligation currency must match the obligation account currency.");

        if (direction == ObligationDirection.Payable)
        {
            if (account.Type != AccountType.Liability)
                throw new InvalidOperationException("Payable cheques require a liability obligation account.");
        }
        else if (account.Type != AccountType.Asset)
        {
            throw new InvalidOperationException("Receivable cheques require an asset obligation account.");
        }
    }
}