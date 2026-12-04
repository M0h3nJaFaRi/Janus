namespace Janus.Application.Contracts.Obligations.CreateInsurancePolicy;

public sealed record CreateInsurancePolicyRequest(
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    string InsurerName,
    string PolicyNumber,
    DateOnly CoverageEndsOn,
    DateOnly PremiumDueOn,
    decimal PremiumAmount,
    string? Memo);