using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.EmergencyFund;

public sealed record ConfigureEmergencyFundCommand(
    Guid LedgerId,
    decimal MonthlyBaseline,
    int TargetMonths,
    bool CreateGoalIfMissing,
    Guid IdempotencyId) : IIdempotentCommand<EmergencyFundStatusDto>;