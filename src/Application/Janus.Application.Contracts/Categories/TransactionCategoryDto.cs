namespace Janus.Application.Contracts.Categories;

public sealed record TransactionCategoryDto(
  Guid Id,
  Guid LedgerId,
  string Name,
  Guid? ParentId,
  int SortOrder);