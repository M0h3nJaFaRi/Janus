using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.CreatePeriod;

public sealed record CreateBudgetPeriodCommand(
    Guid LedgerId,
    int JalaliYear,
    int JalaliMonth,
    Guid IdempotencyId) : IIdempotentCommand<BudgetPeriodDto>;