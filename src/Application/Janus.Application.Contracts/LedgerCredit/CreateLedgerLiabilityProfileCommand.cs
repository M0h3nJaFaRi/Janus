using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Accounts.Enums;

namespace Janus.Application.Contracts.LedgerCredit;

public sealed record CreateLedgerLiabilityProfileCommand(
    Guid LedgerId,
    ulong AccountId,
    LiabilityAccountKindApi Kind,
    Guid? PaymentReserveEnvelopeId,
    Guid? FeesInterestCategoryId,
    Guid IdempotencyId) : IIdempotentCommand<LedgerLiabilityProfileDto>;