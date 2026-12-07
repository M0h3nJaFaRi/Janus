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
        ulong? createdBy = null) =>
        new AssetPreciousMetalProfile(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetAssetId(assetId)
            .SetWeightGrams(weightGrams)
            .SetPurityKarat(purityKarat)
            .SetMakingChargeAmount(makingChargeAmount)
            .SetTaxAmount(taxAmount)
            .SetCoinDenomination(coinDenomination);

    /// <summary>Applies editable fields from <paramref name="input"/>.</summary>
    internal void Update(AssetPreciousMetalProfile input, ulong? modifiedBy = null)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetWeightGrams(input.WeightGrams);
        SetPurityKarat(input.PurityKarat);
        SetMakingChargeAmount(input.MakingChargeAmount);
        SetTaxAmount(input.TaxAmount);
        SetCoinDenomination(input.CoinDenomination);
        Touch(modifiedBy);
    }

    internal void Replace(
        decimal weightGrams,
        decimal purityKarat,
        decimal makingChargeAmount,
        decimal taxAmount,
        string? coinDenomination,
        ulong? modifiedBy = null)
    {
        var incoming = Create(
            Id,
            LedgerId,
            AssetId,
            weightGrams,
            purityKarat,
            makingChargeAmount,
            taxAmount,
            coinDenomination,
            modifiedBy);
        Update(incoming, modifiedBy);
    }

    /// <summary>Soft-deletes the profile row.</summary>
    internal void Delete(ulong? deletedBy = null) => MarkAsRemoved(deletedBy);

    internal AssetPreciousMetalProfile SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal AssetPreciousMetalProfile SetAssetId(Guid assetId)
    {
        AssetId = assetId;
        return this;
    }

    internal AssetPreciousMetalProfile SetWeightGrams(decimal weightGrams)
    {
        if (weightGrams <= 0m)
            throw new ArgumentOutOfRangeException(nameof(weightGrams), "Weight must be positive.");
        WeightGrams = weightGrams;
        return this;
    }

    internal AssetPreciousMetalProfile SetPurityKarat(decimal purityKarat)
    {
        if (purityKarat <= 0m || purityKarat > 24m)
            throw new ArgumentOutOfRangeException(nameof(purityKarat), "Purity karat must be in (0, 24].");
        PurityKarat = purityKarat;
        return this;
    }

    internal AssetPreciousMetalProfile SetMakingChargeAmount(decimal makingChargeAmount)
    {
        if (makingChargeAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(makingChargeAmount));
        MakingChargeAmount = makingChargeAmount;
        return this;
    }

    internal AssetPreciousMetalProfile SetTaxAmount(decimal taxAmount)
    {
        if (taxAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(taxAmount));
        TaxAmount = taxAmount;
        return this;
    }

    internal AssetPreciousMetalProfile SetCoinDenomination(string? coinDenomination)
    {
        CoinDenomination = NormalizeCoinDenomination(coinDenomination);
        return this;
    }

    internal bool HasChanges(AssetPreciousMetalProfile input) =>
        WeightGrams != input.WeightGrams
        || PurityKarat != input.PurityKarat
        || MakingChargeAmount != input.MakingChargeAmount
        || TaxAmount != input.TaxAmount
        || CoinDenomination != input.CoinDenomination;

    private static string? NormalizeCoinDenomination(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private AssetPreciousMetalProfile(Guid id, ulong? createdBy) : base(id, createdBy) { }
}