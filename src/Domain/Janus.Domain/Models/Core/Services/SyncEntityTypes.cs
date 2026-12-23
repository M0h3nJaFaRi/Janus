using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Payees;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Stable <c>change_log.entity_type</c> names for sync clients (PLT-06).</summary>
public static class SyncEntityTypes
{
    public const string LedgerTransaction = "ledger_transaction";
    public const string LedgerPayee = "ledger_payee";

    public static string For(Type entityClrType)
    {
        if (entityClrType == typeof(LedgerTransaction))
            return LedgerTransaction;
        if (entityClrType == typeof(LedgerPayee))
            return LedgerPayee;

        throw new NotSupportedException($"Entity type '{entityClrType.Name}' is not exposed on the sync feed.");
    }

    public static bool IsTracked(Type entityClrType) =>
        entityClrType == typeof(LedgerTransaction) || entityClrType == typeof(LedgerPayee);
}