namespace Janus.Application.Contracts.Obligations;

public sealed record BankGuaranteeDetailsDto(
    decimal Amount,
    string BeneficiaryName,
    string IssuingBankName,
    DateOnly ExpiresOn,
    string? CollateralMemo,
    BankGuaranteeStatusApi Status,
    DateOnly? ClosedOn);

public sealed record BankGuaranteeDto(
    Guid ObligationId,
    Guid LedgerId,
    string Title,
    string? Memo,
    ulong ObligationAccountId,
    string CurrencyCode,
    BankGuaranteeDetailsDto Guarantee);