namespace Janus.Application.Assets.Ports;

public interface IInvestmentAnalyticsReadModel
{
    Task<IReadOnlyList<PortfolioDepositInterestRow>> ListPostedDepositInterestAsync(
        Guid ledgerId,
        DateOnly fromOn,
        DateOnly toOn,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PortfolioDividendIncomeRow>> ListDividendIncomeAsync(
        Guid ledgerId,
        DateOnly fromOn,
        DateOnly toOn,
        IReadOnlyList<Guid>? categoryIds,
        CancellationToken cancellationToken);

    public sealed record PortfolioDepositInterestRow(
        Guid AssetId,
        string AssetName,
        DateOnly PeriodEndOn,
        decimal Amount,
        string CurrencyCode);

    public sealed record PortfolioDividendIncomeRow(
        Guid? CategoryId,
        string? CategoryName,
        DateOnly ReceivedOn,
        decimal Amount,
        string CurrencyCode);
}