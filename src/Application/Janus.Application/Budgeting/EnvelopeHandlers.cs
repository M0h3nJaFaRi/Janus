using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Budgeting;
using Janus.Application.Contracts.Budgeting.CreateEnvelope;
using Janus.Application.Contracts.Budgeting.DeleteEnvelope;
using Janus.Application.Contracts.Budgeting.ListEnvelopes;
using Janus.Application.Contracts.Budgeting.UpdateEnvelope;
using Janus.Application.Contracts.Budgeting.UpsertEnvelopeFunding;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Budgeting;

internal sealed class ListBudgetEnvelopesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListBudgetEnvelopesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListBudgetEnvelopesQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListBudgetEnvelopesQueryHandler(IBudgetEnvelopeRepository envelopes)
    : IQueryHandler<ListBudgetEnvelopesQuery, IReadOnlyList<BudgetEnvelopeDto>>
{
    public async Task<IReadOnlyList<BudgetEnvelopeDto>> HandleAsync(
        ListBudgetEnvelopesQuery request,
        CancellationToken cancellationToken)
    {
        var list = await envelopes.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(e => e.ToDto()).ToArray();
    }
}

internal sealed class CreateBudgetEnvelopeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateBudgetEnvelopeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateBudgetEnvelopeCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateBudgetEnvelopeCommandHandler(
    ILedgerRepository ledgers,
    ITransactionCategoryRepository categories,
    IBudgetEnvelopeRepository envelopes,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateBudgetEnvelopeCommand, BudgetEnvelopeDto>
{
    public async Task<BudgetEnvelopeDto> HandleAsync(CreateBudgetEnvelopeCommand request, CancellationToken cancellationToken)
    {
        if (!await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false))
            throw new NotFoundException("Ledger", request.LedgerId);

        if (request.CategoryId is Guid categoryId)
        {
            _ = await categories.GetByIdAsync(request.LedgerId, categoryId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("TransactionCategory", categoryId);
        }

        var duplicate = await envelopes.GetByNameAsync(request.LedgerId, request.Name, cancellationToken).ConfigureAwait(false);
        if (duplicate is not null)
            throw new InvalidOperationException("An envelope with this name already exists.");

        var envelope = BudgetEnvelope.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Name,
            request.CategoryId,
            request.SortOrder);

        await envelopes.AddAsync(envelope, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return envelope.ToDto();
    }
}

internal sealed class UpdateBudgetEnvelopeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateBudgetEnvelopeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateBudgetEnvelopeCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpdateBudgetEnvelopeCommandHandler(
    ITransactionCategoryRepository categories,
    IBudgetEnvelopeRepository envelopes,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateBudgetEnvelopeCommand, BudgetEnvelopeDto>
{
    public async Task<BudgetEnvelopeDto> HandleAsync(UpdateBudgetEnvelopeCommand request, CancellationToken cancellationToken)
    {
        var envelope = await envelopes.GetByIdForUpdateAsync(request.LedgerId, request.EnvelopeId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetEnvelope", request.EnvelopeId);

        if (request.CategoryId is Guid categoryId)
        {
            _ = await categories.GetByIdAsync(request.LedgerId, categoryId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("TransactionCategory", categoryId);
        }

        var duplicate = await envelopes.GetByNameAsync(request.LedgerId, request.Name, cancellationToken).ConfigureAwait(false);
        if (duplicate is not null && duplicate.Id != envelope.Id)
            throw new InvalidOperationException("An envelope with this name already exists.");

        var incoming = BudgetEnvelope.Create(
            envelope.Id,
            request.LedgerId,
            request.Name,
            request.CategoryId,
            request.SortOrder);
        envelope.Update(incoming);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return envelope.ToDto();
    }
}

internal sealed class DeleteBudgetEnvelopeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DeleteBudgetEnvelopeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(DeleteBudgetEnvelopeCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class DeleteBudgetEnvelopeCommandHandler(
    IBudgetEnvelopeRepository envelopes,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DeleteBudgetEnvelopeCommand, bool>
{
    public async Task<bool> HandleAsync(DeleteBudgetEnvelopeCommand request, CancellationToken cancellationToken)
    {
        var envelope = await envelopes.GetByIdForUpdateAsync(request.LedgerId, request.EnvelopeId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetEnvelope", request.EnvelopeId);

        envelope.Delete();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

internal sealed class UpsertBudgetEnvelopeFundingAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpsertBudgetEnvelopeFundingCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpsertBudgetEnvelopeFundingCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpsertBudgetEnvelopeFundingCommandHandler(
    ILedgerRepository ledgers,
    IBudgetPeriodRepository periods,
    IBudgetEnvelopeRepository envelopes,
    IBudgetEnvelopeFundingRepository funding,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpsertBudgetEnvelopeFundingCommand, BudgetEnvelopeFundingDto>
{
    public async Task<BudgetEnvelopeFundingDto> HandleAsync(
        UpsertBudgetEnvelopeFundingCommand request,
        CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        _ = await periods.GetByIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.PeriodId);

        _ = await envelopes.GetByIdAsync(request.LedgerId, request.EnvelopeId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetEnvelope", request.EnvelopeId);

        var existing = await funding.GetForPeriodAndEnvelopeForUpdateAsync(
            request.LedgerId, request.PeriodId, request.EnvelopeId, cancellationToken).ConfigureAwait(false);

        if (existing is null)
        {
            var row = BudgetEnvelopeFunding.Create(
                Guid.CreateVersion7(),
                request.LedgerId,
                request.PeriodId,
                request.EnvelopeId,
                request.AssignedAmount,
                ledger.BaseCurrencyCode);
            await funding.AddAsync(row, cancellationToken).ConfigureAwait(false);
            await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return row.ToDto();
        }

        var incoming = BudgetEnvelopeFunding.Create(
            existing.Id,
            existing.LedgerId,
            existing.BudgetPeriodId,
            existing.BudgetEnvelopeId,
            request.AssignedAmount,
            existing.CurrencyCode);
        existing.Update(incoming);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return existing.ToDto();
    }
}