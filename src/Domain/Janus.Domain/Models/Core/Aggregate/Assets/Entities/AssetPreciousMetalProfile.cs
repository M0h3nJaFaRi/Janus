using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities;

/// <summary>Weight, purity, ojrat (making charge), and tax for gold/coin assets (AST-09).</summary>
public sealed class AssetPreciousMetalProfile : Entity<Guid>, ILedgerScoped
{
    private AssetPreciousMetalProfile() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent asset.</summary>
    public Guid AssetId { get; private set; }

    /// <summary>Gross metal weight in grams (lot quantities are also in grams).</summary>
    public decimal WeightGrams { get; private set; }

    /// <summary>Purity expressed in karat (e.g. 18, 22, 24); fine weight uses karat/24.</summary>
    public decimal PurityKarat { get; private set; }

    /// <summary>Making charge (ojrat) capitalized into cost, in asset currency.</summary>
    public decimal MakingChargeAmount { get; private set; }

    /// <summary>Tax (e.g. VAT) capitalized into cost, in asset currency.</summary>
    public decimal TaxAmount { get; private set; }

    /// <summary>Optional label for coin type (Azadi, Emami, etc.).</summary>
    public string? CoinDenomination { get; private set; }

    internal static AssetPreciousMetalProfile Create(
        Guid id,
        Guid ledgerId,
        Guid assetId,
        decimal weightGrams,
        decimal purityKarat,
        decimal makingChargeAmount,
        decimal taxAmount,
        string? coinDenomination,
        ulong? createdBy = null)
    {
        ValidateMetrics(weightGrams, purityKarat, makingChargeAmount, taxAmount);

        return new AssetPreciousMetalProfile(id, createdBy)
        {
            LedgerId = ledgerId,
            AssetId = assetId,
            WeightGrams = weightGrams,
            PurityKarat = purityKarat,
            MakingChargeAmount = makingChargeAmount,
            TaxAmount = taxAmount,
            CoinDenomination = NormalizeCoinDenomination(coinDenomination),
        };
    }

    internal void Replace(
        decimal weightGrams,
        decimal purityKarat,
        decimal makingChargeAmount,
        decimal taxAmount,
        string? coinDenomination,
        ulong? modifiedBy = null)
    {
        ValidateMetrics(weightGrams, purityKarat, makingChargeAmount, taxAmount);

        WeightGrams = weightGrams;
        PurityKarat = purityKarat;
        MakingChargeAmount = makingChargeAmount;
        TaxAmount = taxAmount;
        CoinDenomination = NormalizeCoinDenomination(coinDenomination);
        Touch(modifiedBy);
    }

    private static void ValidateMetrics(
        decimal weightGrams,
        decimal purityKarat,
        decimal makingChargeAmount,
        decimal taxAmount)
    {
        if (weightGrams <= 0m)
            throw new ArgumentOutOfRangeException(nameof(weightGrams), "Weight must be positive.");

        if (purityKarat <= 0m || purityKarat > 24m)
            throw new ArgumentOutOfRangeException(nameof(purityKarat), "Purity karat must be in (0, 24].");

        if (makingChargeAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(makingChargeAmount));

        if (taxAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(taxAmount));
    }

    private static string? NormalizeCoinDenomination(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private AssetPreciousMetalProfile(Guid id, ulong? createdBy) : base(id, createdBy) { }
}