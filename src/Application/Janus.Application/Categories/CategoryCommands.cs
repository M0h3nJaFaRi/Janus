using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Categories;
using Janus.Application.Contracts.Categories;
using Janus.Application.Contracts.Categories.CreateCategory;
using Janus.Application.Contracts.Categories.ListCategories;
using Janus.Application.Contracts.Categories.UpdateCategory;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Categories;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Categories.Commands;

internal sealed class CreateCategoryAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<CreateTransactionCategoryCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(CreateTransactionCategoryCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateTransactionCategoryCommandHandler(
  ILedgerRepository ledgers,
  ITransactionCategoryRepository categories,
  IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateTransactionCategoryCommand, TransactionCategoryDto>
{
  public async Task<TransactionCategoryDto> HandleAsync(CreateTransactionCategoryCommand request, CancellationToken cancellationToken)
  {
    _ = await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
      ? true
      : throw new NotFoundException("Ledger", request.LedgerId);

    if (request.ParentId is not null)
    {
      _ = await categories.GetByIdAsync(request.LedgerId, request.ParentId.Value, cancellationToken).ConfigureAwait(false)
        ?? throw new NotFoundException("TransactionCategory", request.ParentId.Value);
    }

    var category = TransactionCategory.Create(
      Guid.CreateVersion7(),
      request.LedgerId,
      request.Name,
      request.ParentId,
      request.SortOrder);

    await categories.AddAsync(category, cancellationToken).ConfigureAwait(false);
    await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    return category.ToDto();
  }
}

internal sealed class UpdateCategoryAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateTransactionCategoryCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(UpdateTransactionCategoryCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpdateTransactionCategoryCommandHandler(
  ITransactionCategoryRepository categories,
  IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateTransactionCategoryCommand, TransactionCategoryDto>
{
  public async Task<TransactionCategoryDto> HandleAsync(UpdateTransactionCategoryCommand request, CancellationToken cancellationToken)
  {
    var category = await categories.GetByIdForUpdateAsync(request.LedgerId, request.CategoryId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("TransactionCategory", request.CategoryId);

    var all = await categories.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
    var parentMap = all.ToDictionary(c => c.Id, c => c.ParentId);

    if (CategoryHierarchyRules.WouldCreateCycle(request.CategoryId, request.ParentId, parentMap))
      throw new InvalidOperationException("Category reparenting would create a cycle.");

    var incoming = TransactionCategory.Create(
      request.CategoryId,
      request.LedgerId,
      request.Name,
      request.ParentId,
      request.SortOrder);
    category.Update(incoming);
    await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    return category.ToDto();
  }
}

internal sealed class ListCategoriesAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<ListTransactionCategoriesQuery>
{
  public Task<AuthorizationResult> AuthorizeAsync(ListTransactionCategoriesQuery request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(
      currentUser, members, request.LedgerId, cancellationToken,
      LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListTransactionCategoriesQueryHandler(
  ITransactionCategoryRepository categories) : IQueryHandler<ListTransactionCategoriesQuery, IReadOnlyList<TransactionCategoryDto>>
{
  public async Task<IReadOnlyList<TransactionCategoryDto>> HandleAsync(
    ListTransactionCategoriesQuery request,
    CancellationToken cancellationToken)
  {
    var list = await categories.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
    return list.Select(c => c.ToDto()).ToList();
  }
}