using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.CreateUtilityBill;

public sealed record CreateUtilityBillCommand(
    Guid LedgerId,
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    string ProviderName,
    string BillId,
    string PaymentId,
    DateOnly DueOn,
    decimal Amount,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<UtilityBillDto>;