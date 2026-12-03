using Janus.Application.Contracts.Accounts.Enums;

namespace Janus.Application.Contracts.LedgerCredit;

public sealed record LedgerLiabilityProfileDto(
    Guid Id,
    Guid LedgerId,
    ulong AccountId,
    LiabilityAccountKindApi Kind,
    Guid? PaymentReserveEnvelopeId,
    Guid? FeesInterestCategoryId);

public sealed record CreditPurchaseResultDto(
    Guid LedgerTransactionId,
    decimal Amount,
    string CurrencyCode,
    Guid? PaymentReserveEnvelopeId,
    decimal? PaymentReserveAssignedAmount);