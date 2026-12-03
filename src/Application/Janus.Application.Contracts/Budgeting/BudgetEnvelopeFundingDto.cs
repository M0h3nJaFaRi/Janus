namespace Janus.Application.Contracts.Budgeting;

/// <summary>
/// Envelope funding row for a budget period.
/// </summary>
public sealed record BudgetEnvelopeFundingDto(
    Guid Id,
    Guid BudgetEnvelopeId,
    Guid BudgetPeriodId,
    decimal AssignedAmount,
    string CurrencyCode);