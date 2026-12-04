using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.CreateInstallmentPlan;

public sealed record CreateInstallmentPlanCommand(
    Guid LedgerId,
    ObligationDirectionApi Direction,
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    IReadOnlyList<InstallmentScheduleLineRequest> Schedule,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<InstallmentPlanDto>;