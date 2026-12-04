using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.UtilityBills;

public sealed record ListUtilityBillsQuery(Guid LedgerId) : IQuery<IReadOnlyList<UtilityBillDto>>;

public sealed record GetUtilityBillQuery(Guid LedgerId, Guid ObligationId) : IQuery<UtilityBillDto>;

public sealed record MarkUtilityBillDueCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<UtilityBillDto>;

public sealed record MarkUtilityBillOverdueCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<UtilityBillDto>;

public sealed record CancelUtilityBillCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<UtilityBillDto>;

public sealed record PayUtilityBillCommand(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly PaidOn,
    ulong LiquidAccountId,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<PayObligationResultDto>;