using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.CopyPeriod;

public sealed record CopyBudgetPeriodWithRolloverCommand(
    Guid LedgerId,
    Guid TargetPeriodId,
    Guid SourcePeriodId,
    Guid IdempotencyId) : IIdempotentCommand<BudgetPeriodDto>;