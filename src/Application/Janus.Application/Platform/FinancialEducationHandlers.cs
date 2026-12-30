using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Janus.Application.Contracts.Platform;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Platform;

internal sealed class GetFinancialEducationAuthorizationPolicy : IAuthorizationPolicy<GetFinancialEducationContentQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetFinancialEducationContentQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(AuthorizationResult.Allow());
}

internal sealed class GetFinancialEducationContentQueryHandler
    : IQueryHandler<GetFinancialEducationContentQuery, FinancialEducationContentDto>
{
    public Task<FinancialEducationContentDto> HandleAsync(
        GetFinancialEducationContentQuery request,
        CancellationToken cancellationToken) =>
        Task.FromResult(FinancialEducationCatalog.Resolve(request.Context, request.Locale));
}

internal sealed class GetLedgerFinancialEducationAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetLedgerFinancialEducationContentQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetLedgerFinancialEducationContentQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetLedgerFinancialEducationContentQueryHandler
    : IQueryHandler<GetLedgerFinancialEducationContentQuery, FinancialEducationContentDto>
{
    public Task<FinancialEducationContentDto> HandleAsync(
        GetLedgerFinancialEducationContentQuery request,
        CancellationToken cancellationToken) =>
        Task.FromResult(FinancialEducationCatalog.ResolveForScreen(request.Screen, request.Locale));
}