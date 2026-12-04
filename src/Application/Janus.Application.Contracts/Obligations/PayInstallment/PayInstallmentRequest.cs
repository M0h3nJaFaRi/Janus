namespace Janus.Application.Contracts.Obligations.PayInstallment;

public sealed record PayInstallmentRequest(
    DateOnly PaidOn,
    ulong LiquidAccountId,
    string? Memo);