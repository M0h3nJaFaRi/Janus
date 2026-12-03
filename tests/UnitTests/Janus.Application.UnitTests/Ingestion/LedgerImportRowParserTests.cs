using Janus.Application.Ingestion;
using Janus.Application.Contracts.LedgerTransactions.Enums;

namespace Janus.Application.UnitTests.Ingestion;

public sealed class LedgerImportRowParserTests
{
    [Fact]
    public void TryParseImportDate_jalali_converts_to_gregorian()
    {
        Assert.True(LedgerImportRowParser.TryParseImportDate("1404/09/12", out var date));
        Assert.Equal(new DateOnly(2025, 12, 3), date);
    }

    [Fact]
    public void ComputeRowHash_is_stable()
    {
        var ledgerId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
        var a = LedgerImportRowParser.ComputeRowHash(
            ledgerId,
            LedgerTransactionKindApi.Expense,
            100m,
            "IRR",
            new DateOnly(2025, 1, 1),
            "memo",
            null,
            null);
        var b = LedgerImportRowParser.ComputeRowHash(
            ledgerId,
            LedgerTransactionKindApi.Expense,
            100m,
            "IRR",
            new DateOnly(2025, 1, 1),
            "memo",
            null,
            null);
        Assert.Equal(a, b);
    }
}