using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Tags;

namespace Janus.Application.Contracts.Tags.CreateTag;

public sealed record CreateTransactionTagCommand(
  Guid LedgerId,
  string Name,
  Guid IdempotencyId) : IIdempotentCommand<TransactionTagDto>;