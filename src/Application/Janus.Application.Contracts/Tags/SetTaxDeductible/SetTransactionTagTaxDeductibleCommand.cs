using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Tags;

namespace Janus.Application.Contracts.Tags.SetTaxDeductible;

public sealed record SetTransactionTagTaxDeductibleCommand(
    Guid LedgerId,
    Guid TagId,
    bool IsTaxDeductible,
    Guid IdempotencyId) : IIdempotentCommand<TransactionTagDto>;