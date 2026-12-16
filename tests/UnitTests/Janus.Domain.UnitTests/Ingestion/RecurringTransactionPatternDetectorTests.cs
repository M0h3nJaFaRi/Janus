using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Ingestion;

public sealed class RecurringTransactionPatternDetectorTests
{
    [Fact]
    public void Detect_finds_monthly_pattern()
    {
        var id1 = Guid.CreateVersion7();
        var id2 = Guid.CreateVersion7();
        var id3 = Guid.CreateVersion7();
        var baseDate = new DateOnly(2026, 1, 1);

        var slices = new[]
        {
            new RecurringTransactionPatternDetector.TransactionSlice(id1, baseDate, 1000m, LedgerTransactionKind.Expense, 1, 2, "Rent"),
            new RecurringTransactionPatternDetector.TransactionSlice(id2, baseDate.AddDays(30), 1000m, LedgerTransactionKind.Expense, 1, 2, "Rent"),
            new RecurringTransactionPatternDetector.TransactionSlice(id3, baseDate.AddDays(60), 1000m, LedgerTransactionKind.Expense, 1, 2, "Rent"),
        };

        var result = RecurringTransactionPatternDetector.Detect(slices);

        Assert.Single(result);
        Assert.Equal(3, result[0].OccurrenceCount);
    }
}