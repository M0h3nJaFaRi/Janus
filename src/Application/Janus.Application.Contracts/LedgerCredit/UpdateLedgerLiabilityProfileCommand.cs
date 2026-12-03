using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.LedgerCredit;

public sealed record UpdateLedgerLiabilityProfileCommand(
    Guid LedgerId,
    Guid ProfileId,
    Guid? PaymentReserveEnvelopeId,
    Guid? FeesInterestCategoryId,
    Guid IdempotencyId) : IIdempotentCommand<LedgerLiabilityProfileDto>;