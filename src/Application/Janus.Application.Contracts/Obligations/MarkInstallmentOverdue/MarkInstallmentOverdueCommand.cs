using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.MarkInstallmentOverdue;

public sealed record MarkInstallmentOverdueCommand(
    Guid LedgerId,
    Guid ObligationId,
    Guid InstallmentId,
    Guid IdempotencyId) : IIdempotentCommand<InstallmentPlanDto>;