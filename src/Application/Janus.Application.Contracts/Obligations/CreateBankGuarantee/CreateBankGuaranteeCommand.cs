using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.CreateBankGuarantee;

public sealed record CreateBankGuaranteeCommand(
    Guid LedgerId,
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    decimal Amount,
    string BeneficiaryName,
    string IssuingBankName,
    DateOnly ExpiresOn,
    string? CollateralMemo,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<BankGuaranteeDto>;