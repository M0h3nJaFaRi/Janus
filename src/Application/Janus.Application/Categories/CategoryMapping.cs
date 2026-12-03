using Janus.Application.Contracts.Categories;
using Janus.Domain.Models.Core.Aggregate.Categories;

namespace Janus.Application.Categories;

internal static class CategoryMapping
{
    internal static TransactionCategoryDto ToDto(this TransactionCategory category) =>
        new(category.Id, category.LedgerId, category.Name, category.ParentId, category.SortOrder);
}