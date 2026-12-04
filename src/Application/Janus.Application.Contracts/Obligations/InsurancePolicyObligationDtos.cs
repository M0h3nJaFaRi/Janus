namespace Janus.Application.Contracts.Obligations;

public sealed record InsurancePolicyDetailsDto(
    string InsurerName,
    string PolicyNumber,
    DateOnly CoverageEndsOn,
    DateOnly PremiumDueOn,
    decimal PremiumAmount,
    InsurancePolicyStatusApi Status,
    DateOnly? PaidOn,
    DateOnly? ClosedOn,
    Guid? JournalEntryId,
    Guid? LedgerTransactionId);

public sealed record InsurancePolicyDto(
    Guid ObligationId,
    Guid LedgerId,
    string Title,
    string? Memo,
    ulong ObligationAccountId,
    string CurrencyCode,
    InsurancePolicyDetailsDto Policy);