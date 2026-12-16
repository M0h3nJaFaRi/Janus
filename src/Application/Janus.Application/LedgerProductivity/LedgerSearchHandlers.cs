using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Ledger.Search;
using Janus.Application.Contracts.Persistence;
using Janus.Application.LedgerTransactions.Ports;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.SavedSearches;
using Janus.Domain.Models.Core.Aggregate.SavedSearches.Repository;

namespace Janus.Application.LedgerProductivity;

internal sealed class SearchLedgerTransactionsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<SearchLedgerTransactionsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(SearchLedgerTransactionsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser,
            members,
            request.LedgerId,
            cancellationToken,
            LedgerMemberRole.Owner,
            LedgerMemberRole.Editor,
            LedgerMemberRole.Viewer);
}

internal sealed class SearchLedgerTransactionsQueryHandler(ILedgerTransactionSearchReadModel search)
    : IQueryHandler<SearchLedgerTransactionsQuery, IReadOnlyList<Janus.Application.Contracts.LedgerTransactions.LedgerTransactionDto>>
{
    public async Task<IReadOnlyList<Janus.Application.Contracts.LedgerTransactions.LedgerTransactionDto>> HandleAsync(
        SearchLedgerTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        var spec = LedgerProductivityMapper.ToDomain(request.Spec);
        spec.Validate();
        return await search.SearchAsync(request.LedgerId, spec, request.Skip, request.Take, cancellationToken)
            .ConfigureAwait(false);
    }
}

internal sealed class CreateLedgerSavedSearchFilterAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateLedgerSavedSearchFilterCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateLedgerSavedSearchFilterCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateLedgerSavedSearchFilterCommandHandler(
    ILedgerSavedSearchFilterRepository filters,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateLedgerSavedSearchFilterCommand, LedgerSavedSearchFilterDto>
{
    public async Task<LedgerSavedSearchFilterDto> HandleAsync(
        CreateLedgerSavedSearchFilterCommand request,
        CancellationToken cancellationToken)
    {
        var spec = LedgerProductivityMapper.ToDomain(request.Spec);
        spec.Validate();

        var filter = LedgerSavedSearchFilter.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Name,
            LedgerProductivityMapper.SerializeSpec(request.Spec));

        await filters.AddAsync(filter, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return LedgerProductivityMapper.ToDto(filter);
    }
}

internal sealed class UpdateLedgerSavedSearchFilterAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateLedgerSavedSearchFilterCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateLedgerSavedSearchFilterCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpdateLedgerSavedSearchFilterCommandHandler(
    ILedgerSavedSearchFilterRepository filters,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateLedgerSavedSearchFilterCommand, LedgerSavedSearchFilterDto>
{
    public async Task<LedgerSavedSearchFilterDto> HandleAsync(
        UpdateLedgerSavedSearchFilterCommand request,
        CancellationToken cancellationToken)
    {
        var spec = LedgerProductivityMapper.ToDomain(request.Spec);
        spec.Validate();

        var filter = await filters.GetByIdForUpdateAsync(request.LedgerId, request.FilterId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerSavedSearchFilter", request.FilterId);

        filter.Update(request.Name, LedgerProductivityMapper.SerializeSpec(request.Spec));
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return LedgerProductivityMapper.ToDto(filter);
    }
}

internal sealed class DeleteLedgerSavedSearchFilterAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DeleteLedgerSavedSearchFilterCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(DeleteLedgerSavedSearchFilterCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class DeleteLedgerSavedSearchFilterCommandHandler(
    ILedgerSavedSearchFilterRepository filters,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DeleteLedgerSavedSearchFilterCommand, Unit>
{
    public async Task<Unit> HandleAsync(DeleteLedgerSavedSearchFilterCommand request, CancellationToken cancellationToken)
    {
        var filter = await filters.GetByIdForUpdateAsync(request.LedgerId, request.FilterId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerSavedSearchFilter", request.FilterId);

        filter.Delete();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return default;
    }
}

internal sealed class ListLedgerSavedSearchFiltersAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerSavedSearchFiltersQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerSavedSearchFiltersQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser,
            members,
            request.LedgerId,
            cancellationToken,
            LedgerMemberRole.Owner,
            LedgerMemberRole.Editor,
            LedgerMemberRole.Viewer);
}

internal sealed class ListLedgerSavedSearchFiltersQueryHandler(ILedgerSavedSearchFilterRepository filters)
    : IQueryHandler<ListLedgerSavedSearchFiltersQuery, IReadOnlyList<LedgerSavedSearchFilterDto>>
{
    public async Task<IReadOnlyList<LedgerSavedSearchFilterDto>> HandleAsync(
        ListLedgerSavedSearchFiltersQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await filters.ListAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return rows.Select(LedgerProductivityMapper.ToDto).ToList();
    }
}