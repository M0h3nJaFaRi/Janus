using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Categories;

namespace Janus.Application.Contracts.Categories.CreateCategory;

public sealed record CreateTransactionCategoryCommand(
  Guid LedgerId,
  string Name,
  Guid? ParentId,
  int SortOrder,
  Guid IdempotencyId) : IIdempotentCommand<TransactionCategoryDto>;