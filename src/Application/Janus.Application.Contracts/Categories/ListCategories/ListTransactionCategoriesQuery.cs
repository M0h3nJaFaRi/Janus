using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Categories;

namespace Janus.Application.Contracts.Categories.ListCategories;

public sealed record ListTransactionCategoriesQuery(Guid LedgerId) : IQuery<IReadOnlyList<TransactionCategoryDto>>;