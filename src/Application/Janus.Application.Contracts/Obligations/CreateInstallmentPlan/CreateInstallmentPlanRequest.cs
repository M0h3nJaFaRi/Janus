namespace Janus.Application.Contracts.Obligations.CreateInstallmentPlan;

public sealed record InstallmentScheduleLineRequest(DateOnly DueOn, decimal Amount);

public sealed record CreateInstallmentPlanRequest(
    byte Direction,
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
  IReadOnlyList<InstallmentScheduleLineRequest> Schedule,
    string? Memo);