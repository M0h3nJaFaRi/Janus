using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.MarkInstallmentDue;

public sealed record MarkInstallmentDueCommand(
    Guid LedgerId,
    Guid ObligationId,
    Guid InstallmentId,
    Guid IdempotencyId) : IIdempotentCommand<InstallmentPlanDto>;