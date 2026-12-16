using System.Text.Json;
using System.Text.Json.Serialization;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;

namespace Janus.Application.UnitTests.Reporting;

/// <summary>Loads M4-T9 spreadsheet golden expectations from JSON (see <c>Fixtures/m4-networth-golden.json</c>).</summary>
internal static class M4NetWorthGoldenFixture
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private static M4NetWorthGoldenDocument? _cached;

    public static M4NetWorthGoldenDocument Load()
    {
        if (_cached is not null)
            return _cached;

        var path = Path.Combine(AppContext.BaseDirectory, "Reporting", "Fixtures", "m4-networth-golden.json");
        var json = File.ReadAllText(path);
        _cached = JsonSerializer.Deserialize<M4NetWorthGoldenDocument>(json, JsonOptions)
            ?? throw new InvalidOperationException("Golden dataset JSON deserialized to null.");

        return _cached;
    }

    internal sealed class M4NetWorthGoldenDocument
    {
        public required string ReferenceId { get; init; }

        public required DateOnly AsOfOn { get; init; }

        public required DateOnly InflationBaseOn { get; init; }

        public required string FunctionalCurrencyCode { get; init; }

        public required IReadOnlyList<BalanceSheetAccountDto> BalanceSheetAccounts { get; init; }

        public required ExpectedTotalsDto Expected { get; init; }

        public required IReadOnlyList<ExchangeRateDto> ExchangeRates { get; init; }

        public required IReadOnlyList<GoldQuoteDto> GoldQuotes { get; init; }

        public required IReadOnlyList<InflationPointDto> InflationIndex { get; init; }

        public required IReadOnlyList<AssetProfitLossDto> AssetProfitLoss { get; init; }

        public required IReadOnlyList<PostedBalanceChangeDto> PostedBalanceTimeline { get; init; }
    }

    internal sealed class BalanceSheetAccountDto
    {
        public ulong AccountId { get; init; }

        public required string Name { get; init; }

        public AccountType Type { get; init; }

        public decimal FunctionalBalance { get; init; }
    }

    internal sealed class ExpectedTotalsDto
    {
        public decimal TotalAssets { get; init; }

        public decimal TotalLiabilities { get; init; }

        public decimal NetWorthFunctional { get; init; }

        public required MultiBasisExpectedDto MultiBasis { get; init; }

        public decimal InflationRealNetWorth { get; init; }
    }

    internal sealed class MultiBasisExpectedDto
    {
        public decimal Irr { get; init; }

        public decimal Usd { get; init; }

        public decimal GoldGram { get; init; }
    }

    internal sealed class ExchangeRateDto
    {
        public required string BaseCurrencyCode { get; init; }

        public required string QuoteCurrencyCode { get; init; }

        public decimal Rate { get; init; }

        public DateTimeOffset EffectiveAtUtc { get; init; }
    }

    internal sealed class GoldQuoteDto
    {
        public decimal PricePerGramInQuoteCurrency { get; init; }

        public DateOnly EffectiveOn { get; init; }
    }

    internal sealed class InflationPointDto
    {
        public DateOnly EffectiveOn { get; init; }

        public decimal IndexValue { get; init; }
    }

    internal sealed class AssetProfitLossDto
    {
        public required string Name { get; init; }

        public required string Kind { get; init; }

        public required string CurrencyCode { get; init; }

        public ulong AssetAccountId { get; init; }

        public required LotDto Lot { get; init; }

        public required IReadOnlyList<ValuationDto> Valuations { get; init; }

        public required AssetPlExpectedDto ExpectedAtAsOf { get; init; }
    }

    internal sealed class LotDto
    {
        public decimal Quantity { get; init; }

        public decimal UnitCost { get; init; }

        public decimal AcquisitionFees { get; init; }

        public DateOnly AcquiredOn { get; init; }
    }

    internal sealed class ValuationDto
    {
        public DateOnly EffectiveOn { get; init; }

        public decimal MarketValue { get; init; }
    }

    internal sealed class AssetPlExpectedDto
    {
        public decimal CostBasis { get; init; }

        public decimal MarketValue { get; init; }

        public decimal UnrealizedGainLoss { get; init; }

        public decimal RealizedGainLoss { get; init; }
    }

    internal sealed class PostedBalanceChangeDto
    {
        public DateOnly OccurredOn { get; init; }

        public ulong AccountId { get; init; }

        public required string Name { get; init; }

        public AccountType Type { get; init; }

        public decimal DeltaFunctional { get; init; }
    }
}