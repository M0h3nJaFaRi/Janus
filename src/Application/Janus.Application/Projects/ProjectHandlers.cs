using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Collaboration;
using Janus.Application.Contracts.Projects;
using Janus.Application.Contracts.Persistence;
using Janus.Application.LedgerTransactions;
using Janus.Application.Planning.Ports;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Projects;
using Janus.Domain.Models.Core.Aggregate.Projects.Repository;
using Janus.Domain.Models.Core.Collaboration;

namespace Janus.Application.Projects;

internal sealed class CreateLedgerProjectAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateLedgerProjectCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateLedgerProjectCommand request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ManageProjects, cancellationToken);
}

internal sealed class CreateLedgerProjectCommandHandler(
    ILedgerProjectRepository projects,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateLedgerProjectCommand, LedgerProjectDto>
{
    public async Task<LedgerProjectDto> HandleAsync(CreateLedgerProjectCommand request, CancellationToken cancellationToken)
    {
        var row = LedgerProject.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Name,
            request.Kind.ToDomain(),
            ProjectMapping.ToCurrency(request.CurrencyCode),
            request.BudgetAmount,
            request.StartsOn,
            request.EndsOn,
            request.Notes);

        await projects.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class UpdateLedgerProjectAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateLedgerProjectCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateLedgerProjectCommand request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ManageProjects, cancellationToken);
}

internal sealed class UpdateLedgerProjectCommandHandler(
    ILedgerProjectRepository projects,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateLedgerProjectCommand, LedgerProjectDto>
{
    public async Task<LedgerProjectDto> HandleAsync(UpdateLedgerProjectCommand request, CancellationToken cancellationToken)
    {
        var row = await projects.GetByIdForUpdateAsync(request.LedgerId, request.ProjectId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerProject", request.ProjectId);

        row.UpdateDetails(
            request.Name,
            request.Kind.ToDomain(),
            ProjectMapping.ToCurrency(request.CurrencyCode),
            request.BudgetAmount,
            request.StartsOn,
            request.EndsOn,
            request.Notes);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class ArchiveLedgerProjectAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ArchiveLedgerProjectCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ArchiveLedgerProjectCommand request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ManageProjects, cancellationToken);
}

internal sealed class ArchiveLedgerProjectCommandHandler(
    ILedgerProjectRepository projects,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ArchiveLedgerProjectCommand, LedgerProjectDto>
{
    public async Task<LedgerProjectDto> HandleAsync(ArchiveLedgerProjectCommand request, CancellationToken cancellationToken)
    {
        var row = await projects.GetByIdForUpdateAsync(request.LedgerId, request.ProjectId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerProject", request.ProjectId);
        row.Archive();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class ListLedgerProjectsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerProjectsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerProjectsQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ViewProjects, cancellationToken);
}

internal sealed class ListLedgerProjectsQueryHandler(ILedgerProjectRepository projects)
    : IQueryHandler<ListLedgerProjectsQuery, IReadOnlyList<LedgerProjectDto>>
{
    public async Task<IReadOnlyList<LedgerProjectDto>> HandleAsync(ListLedgerProjectsQuery request, CancellationToken cancellationToken)
    {
        var rows = await projects.ListAsync(request.LedgerId, request.IncludeArchived, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => r.ToDto()).ToList();
    }
}

internal sealed class GetLedgerProjectRollupQueryHandler(
    ILedgerProjectRepository projects,
    IPlanningInsightsReadModel insights) : IQueryHandler<GetLedgerProjectRollupQuery, LedgerProjectRollupDto>
{
    public async Task<LedgerProjectRollupDto> HandleAsync(GetLedgerProjectRollupQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.GetByIdAsync(request.LedgerId, request.ProjectId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerProject", request.ProjectId);

        var spent = await insights.GetProjectExpenseTotalAsync(request.LedgerId, request.ProjectId, cancellationToken).ConfigureAwait(false);
        var remaining = project.BudgetAmount is { } budget ? budget - spent : (decimal?)null;
        return new LedgerProjectRollupDto(request.ProjectId, spent, project.BudgetAmount, remaining);
    }
}

internal sealed class AssignLedgerTransactionProjectAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<AssignLedgerTransactionProjectCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(AssignLedgerTransactionProjectCommand request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ManageProjects, cancellationToken);
}

internal sealed class AssignLedgerTransactionProjectCommandHandler(
    ILedgerTransactionRepository transactions,
    ILedgerProjectRepository projects,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<AssignLedgerTransactionProjectCommand, Contracts.LedgerTransactions.LedgerTransactionDto>
{
    public async Task<Contracts.LedgerTransactions.LedgerTransactionDto> HandleAsync(
        AssignLedgerTransactionProjectCommand request,
        CancellationToken cancellationToken)
    {
        if (request.ProjectId is { } projectId)
        {
            _ = await projects.GetByIdAsync(request.LedgerId, projectId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("LedgerProject", projectId);
        }

        var txn = await transactions.GetByIdForUpdateAsync(request.LedgerId, request.LedgerTransactionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerTransaction", request.LedgerTransactionId);

        txn.AssignProject(request.ProjectId);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return txn.ToDto();
    }
}