using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.PayInstallment;

public sealed record PayInstallmentCommand(
    Guid LedgerId,
    Guid ObligationId,
    Guid InstallmentId,
    DateOnly PaidOn,
    ulong LiquidAccountId,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<PayInstallmentResultDto>;