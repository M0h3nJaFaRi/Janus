namespace Janus.Application.Contracts.Obligations.CreateBankGuarantee;

public sealed record CreateBankGuaranteeRequest(
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    decimal Amount,
    string BeneficiaryName,
    string IssuingBankName,
    DateOnly ExpiresOn,
    string? CollateralMemo,
    string? Memo);