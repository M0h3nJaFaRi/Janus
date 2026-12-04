using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Contracts.Tags;
using Janus.Application.Contracts.Tags.CreateTag;
using Janus.Application.Contracts.Tags.ListTags;
using Janus.Application.Contracts.Tags.SetTaxDeductible;
using Janus.Application.Ledgers;
using Janus.Application.Tags;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Tags;
using Janus.Domain.Models.Core.Aggregate.Tags.Repository;

namespace Janus.Application.Tags.Commands;

internal sealed class CreateTagAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<CreateTransactionTagCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(CreateTransactionTagCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateTransactionTagCommandHandler(
  ILedgerRepository ledgers,
  ITransactionTagRepository tags,
  IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateTransactionTagCommand, TransactionTagDto>
{
  public async Task<TransactionTagDto> HandleAsync(CreateTransactionTagCommand request, CancellationToken cancellationToken)
  {
    _ = await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
      ? true
      : throw new NotFoundException("Ledger", request.LedgerId);

    var existing = await tags.GetByNameAsync(request.LedgerId, request.Name, cancellationToken).ConfigureAwait(false);
    if (existing is not null)
      return existing.ToDto();

    var tag = TransactionTag.Create(Guid.CreateVersion7(), request.LedgerId, request.Name, request.IsTaxDeductible);
    await tags.AddAsync(tag, cancellationToken).ConfigureAwait(false);
    await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    return tag.ToDto();
  }
}

internal sealed class ListTagsAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<ListTransactionTagsQuery>
{
  public Task<AuthorizationResult> AuthorizeAsync(ListTransactionTagsQuery request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(
      currentUser, members, request.LedgerId, cancellationToken,
      LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListTransactionTagsQueryHandler(
  ITransactionTagRepository tags) : IQueryHandler<ListTransactionTagsQuery, IReadOnlyList<TransactionTagDto>>
{
  public async Task<IReadOnlyList<TransactionTagDto>> HandleAsync(
    ListTransactionTagsQuery request,
    CancellationToken cancellationToken)
  {
    var list = await tags.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
    return list.Select(t => t.ToDto()).ToList();
  }
}

internal sealed class SetTagTaxDeductibleAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<SetTransactionTagTaxDeductibleCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(SetTransactionTagTaxDeductibleCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class SetTransactionTagTaxDeductibleCommandHandler(
  ITransactionTagRepository tags,
  IJanusUnitOfWork unitOfWork) : ICommandHandler<SetTransactionTagTaxDeductibleCommand, TransactionTagDto>
{
  public async Task<TransactionTagDto> HandleAsync(SetTransactionTagTaxDeductibleCommand request, CancellationToken cancellationToken)
  {
    var tag = await tags.GetByIdForUpdateAsync(request.LedgerId, request.TagId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("TransactionTag", request.TagId);

    tag.SetTaxDeductible(request.IsTaxDeductible);
    await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    return tag.ToDto();
  }
}