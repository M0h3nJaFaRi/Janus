using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Categories;

namespace Janus.Application.Contracts.Categories.UpdateCategory;

public sealed record UpdateTransactionCategoryCommand(
  Guid LedgerId,
  Guid CategoryId,
  string Name,
  Guid? ParentId,
  int SortOrder,
  Guid IdempotencyId) : IIdempotentCommand<TransactionCategoryDto>;