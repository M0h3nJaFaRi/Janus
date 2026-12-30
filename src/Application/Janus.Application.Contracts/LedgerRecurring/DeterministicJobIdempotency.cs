using System.Security.Cryptography;
using System.Text;

namespace Janus.Application.Contracts.LedgerRecurring;

/// <summary>Stable idempotency keys for scheduler-triggered commands.</summary>
public static class DeterministicJobIdempotency
{
    /// <summary>One materialization run per UTC civil day.</summary>
    public static Guid ForRecurringMaterialization(DateOnly asOfDate)
    {
        var payload = Encoding.UTF8.GetBytes($"recurring-materialize:{asOfDate:yyyy-MM-dd}");
        Span<byte> hash = stackalloc byte[32];
        SHA256.TryHashData(payload, hash, out _);
        var guidBytes = hash[..16].ToArray();
        guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50);
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80);
        return new Guid(guidBytes);
    }

    /// <summary>One due-reminder processing slice per UTC minute bucket.</summary>
    public static Guid ForDueReminderProcessing(DateTimeOffset asOfUtc) =>
        HashGuid($"obligation-reminder-due:{asOfUtc.UtcDateTime:yyyy-MM-ddTHH:mm}");

    /// <summary>One outbox dispatch slice per UTC minute bucket.</summary>
    public static Guid ForNotificationOutboxDispatch(DateTimeOffset asOfUtc) =>
        HashGuid($"notification-outbox-dispatch:{asOfUtc.UtcDateTime:yyyy-MM-ddTHH:mm}");

    /// <summary>One webhook outbox dispatch slice per UTC minute bucket.</summary>
    public static Guid ForWebhookOutboxDispatch(DateTimeOffset asOfUtc) =>
        HashGuid($"webhook-outbox-dispatch:{asOfUtc.UtcDateTime:yyyy-MM-ddTHH:mm}");

    /// <summary>One full reminder refresh sweep per UTC civil day.</summary>
    public static Guid ForReminderRefreshSweep(DateOnly asOfDate) =>
        HashGuid($"obligation-reminder-refresh:{asOfDate:yyyy-MM-dd}");

    /// <summary>One deposit interest accrual run per UTC civil day.</summary>
    public static Guid ForDepositInterestAccrual(DateOnly asOfDate) =>
        HashGuid($"deposit-interest-accrual:{asOfDate:yyyy-MM-dd}");

    /// <summary>One financial summary generation sweep per UTC civil day.</summary>
    public static Guid ForFinancialSummaryGeneration(DateOnly asOfDate) =>
        HashGuid($"financial-summary-generation:{asOfDate:yyyy-MM-dd}");

    private static Guid HashGuid(string payload)
    {
        var bytes = Encoding.UTF8.GetBytes(payload);
        Span<byte> hash = stackalloc byte[32];
        SHA256.TryHashData(bytes, hash, out _);
        var guidBytes = hash[..16].ToArray();
        guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50);
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80);
        return new Guid(guidBytes);
    }
}