using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.LedgerTransactions.Classification;
using Janus.Application.Contracts.LedgerTransactions.Classification.GetClassification;
using Janus.Application.Contracts.LedgerTransactions.Classification.SetClassification;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Tags.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.LedgerTransactions;

internal sealed class SetClassificationAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<SetLedgerTransactionClassificationCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(SetLedgerTransactionClassificationCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class SetLedgerTransactionClassificationCommandHandler(
  ILedgerTransactionRepository transactions,
  ITransactionCategoryRepository categories,
  ITransactionTagRepository tags,
  ILedgerTransactionClassificationRepository classification,
  IJanusUnitOfWork unitOfWork) : ICommandHandler<SetLedgerTransactionClassificationCommand, LedgerTransactionClassificationDto>
{
  public async Task<LedgerTransactionClassificationDto> HandleAsync(
    SetLedgerTransactionClassificationCommand request,
    CancellationToken cancellationToken)
  {
    var txn = await transactions.GetByIdForUpdateAsync(request.LedgerId, request.LedgerTransactionId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("LedgerTransaction", request.LedgerTransactionId);

    TransactionSplitRules.EnsureSplitsSumToTotal(
      txn.Amount,
      request.Splits.Select(s => s.Amount).ToList());

    foreach (var split in request.Splits)
    {
      _ = await categories.GetByIdAsync(request.LedgerId, split.CategoryId, cancellationToken).ConfigureAwait(false)
        ?? throw new NotFoundException("TransactionCategory", split.CategoryId);
    }

    foreach (var tagId in request.TagIds)
    {
      _ = await tags.GetByIdAsync(request.LedgerId, tagId, cancellationToken).ConfigureAwait(false)
        ?? throw new NotFoundException("TransactionTag", tagId);
    }

    var splitEntities = request.Splits.Select(s =>
      LedgerTransactionCategorySplit.Create(
        Guid.CreateVersion7(),
        request.LedgerId,
        request.LedgerTransactionId,
        s.CategoryId,
        s.Amount)).ToList();

    var tagLinks = request.TagIds.Select(tagId =>
      LedgerTransactionTagLink.Create(
        Guid.CreateVersion7(),
        request.LedgerId,
        request.LedgerTransactionId,
        tagId)).ToList();

    await classification.ReplaceSplitsAsync(request.LedgerId, request.LedgerTransactionId, splitEntities, cancellationToken)
      .ConfigureAwait(false);
    await classification.ReplaceTagsAsync(request.LedgerId, request.LedgerTransactionId, tagLinks, cancellationToken)
      .ConfigureAwait(false);
    await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    return new LedgerTransactionClassificationDto(
      request.LedgerTransactionId,
      request.Splits,
      request.TagIds);
  }
}

internal sealed class GetClassificationAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<GetLedgerTransactionClassificationQuery>
{
  public Task<AuthorizationResult> AuthorizeAsync(GetLedgerTransactionClassificationQuery request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(
      currentUser, members, request.LedgerId, cancellationToken,
      LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetLedgerTransactionClassificationQueryHandler(
  ILedgerTransactionClassificationRepository classification) : IQueryHandler<GetLedgerTransactionClassificationQuery, LedgerTransactionClassificationDto>
{
  public async Task<LedgerTransactionClassificationDto> HandleAsync(
    GetLedgerTransactionClassificationQuery request,
    CancellationToken cancellationToken)
  {
    var splits = await classification.GetSplitsAsync(request.LedgerId, request.LedgerTransactionId, cancellationToken)
      .ConfigureAwait(false);
    var tagIds = await classification.GetTagIdsAsync(request.LedgerId, request.LedgerTransactionId, cancellationToken)
      .ConfigureAwait(false);

    var splitDtos = splits.Select(s => new LedgerTransactionCategorySplitDto(s.CategoryId, s.Amount)).ToList();
    return new LedgerTransactionClassificationDto(request.LedgerTransactionId, splitDtos, tagIds);
  }
}