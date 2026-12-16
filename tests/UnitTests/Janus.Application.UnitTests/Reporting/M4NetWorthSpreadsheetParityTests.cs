using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;
using Janus.Domain.Models.Core.Services;
using static Janus.Application.UnitTests.Reporting.M4NetWorthGoldenFixture;

namespace Janus.Application.UnitTests.Reporting;

/// <summary>M4-T9: net worth, multi-basis, inflation, asset P&amp;L, and as-of stability vs spreadsheet fixture <c>M4-GOLDEN-01</c>.</summary>
public sealed class M4NetWorthSpreadsheetParityTests
{
    private static readonly Guid LedgerId = Guid.Parse("018f0b00-0000-7000-8000-00000000a401");

    [Fact]
    public void Golden_balance_sheet_totals_match_spreadsheet()
    {
        var doc = Load();
        var lines = doc.BalanceSheetAccounts
            .Select(a => new BalanceSheetAccountLine(a.AccountId, a.Name, a.Type, a.FunctionalBalance))
            .ToList();

        var sheet = PersonalBalanceSheetComposer.Compose(lines, doc.AsOfOn, doc.FunctionalCurrencyCode);

        Assert.Equal(doc.Expected.TotalAssets, sheet.TotalAssets);
        Assert.Equal(doc.Expected.TotalLiabilities, sheet.TotalLiabilities);
        Assert.Equal(doc.Expected.NetWorthFunctional, sheet.NetWorthFunctional);
    }

    [Fact]
    public void Golden_multi_basis_net_worth_matches_spreadsheet()
    {
        var doc = Load();
        var rates = doc.ExchangeRates
            .Select(r => ExchangeRate.Create(
                Guid.CreateVersion7(),
                r.BaseCurrencyCode,
                r.QuoteCurrencyCode,
                r.Rate,
                r.EffectiveAtUtc))
            .ToList();

        var gold = doc.GoldQuotes
            .Select(q => CommodityQuote.Create(
                Guid.CreateVersion7(),
                CommodityKind.GoldGram,
                doc.FunctionalCurrencyCode,
                q.PricePerGramInQuoteCurrency,
                q.EffectiveOn))
            .ToList();

        var snapshot = MultiBasisNetWorthConverter.Convert(
            doc.Expected.NetWorthFunctional,
            doc.FunctionalCurrencyCode,
            doc.AsOfOn,
            LedgerId,
            rates,
            gold);

        Assert.Equal(doc.Expected.MultiBasis.Irr, snapshot.Irr.Amount);
        Assert.Equal(doc.Expected.MultiBasis.Usd, snapshot.Usd.Amount);
        Assert.Equal(doc.Expected.MultiBasis.GoldGram, snapshot.GoldGram.Amount);
    }

    [Fact]
    public void Golden_inflation_adjusted_real_net_worth_matches_spreadsheet()
    {
        var doc = Load();
        var indexBase = doc.InflationIndex.Single(i => i.EffectiveOn == doc.InflationBaseOn).IndexValue;
        var indexAsOf = doc.InflationIndex.Single(i => i.EffectiveOn == doc.AsOfOn).IndexValue;

        var real = InflationRealValueCalculator.ToReal(
            doc.Expected.NetWorthFunctional,
            indexAsOf,
            indexBase);

        Assert.Equal(doc.Expected.InflationRealNetWorth, real);
    }

    [Fact]
    public void Golden_asset_profit_loss_lines_match_spreadsheet()
    {
        var doc = Load();
        var assets = doc.AssetProfitLoss.Select(s => BuildAsset(s, includeValuationsAfterAsOf: true)).ToList();
        var lines = AssetProfitLossReportComposer.Compose(assets, doc.AsOfOn);

        Assert.Equal(doc.AssetProfitLoss.Count, lines.Count);

        foreach (var expected in doc.AssetProfitLoss)
        {
            var line = Assert.Single(lines, l => l.Name == expected.Name);
            Assert.Equal(expected.ExpectedAtAsOf.CostBasis, line.CostBasis);
            Assert.Equal(expected.ExpectedAtAsOf.MarketValue, line.MarketValue);
            Assert.Equal(expected.ExpectedAtAsOf.UnrealizedGainLoss, line.UnrealizedGainLoss);
            Assert.Equal(expected.ExpectedAtAsOf.RealizedGainLoss, line.RealizedGainLoss);
        }
    }

    [Fact]
    public void Golden_as_of_asset_pl_stable_after_post_t1_valuations()
    {
        var doc = Load();
        var assets = doc.AssetProfitLoss.Select(s => BuildAsset(s, includeValuationsAfterAsOf: false)).ToList();

        var atT1 = AssetProfitLossReportComposer.Compose(assets, doc.AsOfOn);

        foreach (var spec in doc.AssetProfitLoss)
        {
            var asset = assets.Single(a => a.Name == spec.Name);
            foreach (var future in spec.Valuations.Where(v => v.EffectiveOn > doc.AsOfOn))
                asset.RecordManualValuation(future.EffectiveOn, future.MarketValue);
        }

        var atT1Again = AssetProfitLossReportComposer.Compose(assets, doc.AsOfOn);

        Assert.Equal(atT1.Count, atT1Again.Count);
        for (var i = 0; i < atT1.Count; i++)
        {
            Assert.Equal(atT1[i].CostBasis, atT1Again[i].CostBasis);
            Assert.Equal(atT1[i].MarketValue, atT1Again[i].MarketValue);
            Assert.Equal(atT1[i].UnrealizedGainLoss, atT1Again[i].UnrealizedGainLoss);
        }
    }

    [Fact]
    public void Golden_as_of_balance_sheet_stable_after_post_t1_journal_activity()
    {
        var doc = Load();
        var linesAtT1 = BalanceLinesAsOf(doc.PostedBalanceTimeline, doc.AsOfOn);
        var first = PersonalBalanceSheetComposer.Compose(linesAtT1, doc.AsOfOn, doc.FunctionalCurrencyCode);

        var linesLater = BalanceLinesAsOf(doc.PostedBalanceTimeline, new DateOnly(2025, 8, 1));
        Assert.Equal(170_000_000m, linesLater.Single(l => l.AccountId == 10).FunctionalBalance);

        var second = PersonalBalanceSheetComposer.Compose(linesAtT1, doc.AsOfOn, doc.FunctionalCurrencyCode);

        Assert.Equal(doc.Expected.NetWorthFunctional, first.NetWorthFunctional);
        Assert.Equal(first.NetWorthFunctional, second.NetWorthFunctional);
        Assert.Equal(first.TotalAssets, second.TotalAssets);
        Assert.Equal(first.TotalLiabilities, second.TotalLiabilities);
    }

    private static Asset BuildAsset(AssetProfitLossDto spec, bool includeValuationsAfterAsOf)
    {
        var doc = Load();
        var kind = Enum.Parse<AssetKind>(spec.Kind, ignoreCase: true);
        var asset = Asset.CreateWithInitialLot(
            Guid.CreateVersion7(),
            LedgerId,
            spec.Name,
            kind,
            spec.AssetAccountId,
            spec.CurrencyCode,
            spec.Lot.Quantity,
            spec.Lot.UnitCost,
            spec.Lot.AcquisitionFees,
            spec.Lot.AcquiredOn);

        foreach (var valuation in spec.Valuations.Where(v =>
                     v.EffectiveOn <= doc.AsOfOn || includeValuationsAfterAsOf))
            asset.RecordManualValuation(valuation.EffectiveOn, valuation.MarketValue);

        return asset;
    }

    private static List<BalanceSheetAccountLine> BalanceLinesAsOf(
        IReadOnlyList<PostedBalanceChangeDto> timeline,
        DateOnly asOfOn)
    {
        var balances = new Dictionary<ulong, (string Name, AccountType Type, decimal Balance)>();

        foreach (var change in timeline.Where(c => c.OccurredOn <= asOfOn))
        {
            if (!balances.TryGetValue(change.AccountId, out var existing))
            {
                existing = (change.Name, change.Type, 0m);
            }

            balances[change.AccountId] = (change.Name, change.Type, existing.Balance + change.DeltaFunctional);
        }

        return balances
            .Select(kv => new BalanceSheetAccountLine(kv.Key, kv.Value.Name, kv.Value.Type, kv.Value.Balance))
            .ToList();
    }
}