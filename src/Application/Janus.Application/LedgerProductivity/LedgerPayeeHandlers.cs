using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Ledger.Payees;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Payees;
using Janus.Domain.Models.Core.Aggregate.Payees.Entities;
using Janus.Domain.Models.Core.Aggregate.Payees.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.LedgerProductivity;

internal static class LedgerPayeeAuthorization
{
    public static Task<AuthorizationResult> EditorAsync<T>(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, ledgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);

    public static Task<AuthorizationResult> ViewerAsync<T>(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser,
            members,
            ledgerId,
            cancellationToken,
            LedgerMemberRole.Owner,
            LedgerMemberRole.Editor,
            LedgerMemberRole.Viewer);
}

internal sealed class CreateLedgerPayeeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateLedgerPayeeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateLedgerPayeeCommand request, CancellationToken cancellationToken) =>
        LedgerPayeeAuthorization.EditorAsync<CreateLedgerPayeeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CreateLedgerPayeeCommandHandler(
    ILedgerPayeeRepository payees,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateLedgerPayeeCommand, LedgerPayeeDto>
{
    public async Task<LedgerPayeeDto> HandleAsync(CreateLedgerPayeeCommand request, CancellationToken cancellationToken)
    {
        var key = PayeeTextNormalizer.Normalize(request.DisplayName);
        var existing = await payees.GetByNormalizedKeyAsync(request.LedgerId, key, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
            return LedgerProductivityMapper.ToDto(existing);

        var payee = LedgerPayee.Create(Guid.CreateVersion7(), request.LedgerId, request.DisplayName);
        await payees.AddAsync(payee, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return LedgerProductivityMapper.ToDto(payee);
    }
}

internal sealed class AddLedgerPayeeAliasAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<AddLedgerPayeeAliasCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(AddLedgerPayeeAliasCommand request, CancellationToken cancellationToken) =>
        LedgerPayeeAuthorization.EditorAsync<AddLedgerPayeeAliasCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class AddLedgerPayeeAliasCommandHandler(
    ILedgerPayeeRepository payees,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<AddLedgerPayeeAliasCommand, LedgerPayeeAliasDto>
{
    public async Task<LedgerPayeeAliasDto> HandleAsync(AddLedgerPayeeAliasCommand request, CancellationToken cancellationToken)
    {
        _ = await payees.GetByIdAsync(request.LedgerId, request.LedgerPayeeId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerPayee", request.LedgerPayeeId);

        var normalized = PayeeTextNormalizer.Normalize(request.AliasText);
        var duplicate = await payees.GetAliasByNormalizedAsync(request.LedgerId, normalized, cancellationToken).ConfigureAwait(false);
        if (duplicate is not null)
            return LedgerProductivityMapper.ToDto(duplicate);

        var alias = LedgerPayeeAlias.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.LedgerPayeeId,
            request.AliasText);

        await payees.AddAliasAsync(alias, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return LedgerProductivityMapper.ToDto(alias);
    }
}

internal sealed class ListLedgerPayeesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerPayeesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerPayeesQuery request, CancellationToken cancellationToken) =>
        LedgerPayeeAuthorization.ViewerAsync<ListLedgerPayeesQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListLedgerPayeesQueryHandler(ILedgerPayeeRepository payees)
    : IQueryHandler<ListLedgerPayeesQuery, IReadOnlyList<LedgerPayeeDto>>
{
    public async Task<IReadOnlyList<LedgerPayeeDto>> HandleAsync(ListLedgerPayeesQuery request, CancellationToken cancellationToken)
    {
        var rows = await payees.ListAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return rows.Select(LedgerProductivityMapper.ToDto).ToList();
    }
}

internal sealed class ListPayeeAliasSuggestionsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListPayeeAliasSuggestionsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListPayeeAliasSuggestionsQuery request, CancellationToken cancellationToken) =>
        LedgerPayeeAuthorization.ViewerAsync<ListPayeeAliasSuggestionsQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListPayeeAliasSuggestionsQueryHandler(ILedgerPayeeRepository payees)
    : IQueryHandler<ListPayeeAliasSuggestionsQuery, IReadOnlyList<PayeeAliasSuggestionDto>>
{
    public async Task<IReadOnlyList<PayeeAliasSuggestionDto>> HandleAsync(
        ListPayeeAliasSuggestionsQuery request,
        CancellationToken cancellationToken)
    {
        var memos = await payees.ListDistinctMemosAsync(request.LedgerId, request.MaxSuggestions * 3, cancellationToken)
            .ConfigureAwait(false);
        var aliases = await payees.ListAliasesAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var payeeRows = await payees.ListAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);

        var aliasMap = aliases.ToDictionary(a => a.AliasNormalized, a => a.LedgerPayeeId);
        var payeeMap = payeeRows.ToDictionary(p => p.NormalizedKey, p => p.Id);

        var observations = memos.Select(m => new PayeeAliasSuggester.MemoObservation(m.Memo, m.Count)).ToList();
        var suggestions = PayeeAliasSuggester.Suggest(observations, aliasMap, payeeMap);

        return suggestions
            .Take(request.MaxSuggestions)
            .Select(s => new PayeeAliasSuggestionDto(s.AliasText, s.OccurrenceCount, s.ExistingPayeeId))
            .ToList();
    }
}

internal sealed class ResolvePayeeDisplayAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ResolvePayeeDisplayQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ResolvePayeeDisplayQuery request, CancellationToken cancellationToken) =>
        LedgerPayeeAuthorization.ViewerAsync<ResolvePayeeDisplayQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ResolvePayeeDisplayQueryHandler(ILedgerPayeeRepository payees)
    : IQueryHandler<ResolvePayeeDisplayQuery, ResolvePayeeDisplayDto>
{
    public async Task<ResolvePayeeDisplayDto> HandleAsync(ResolvePayeeDisplayQuery request, CancellationToken cancellationToken)
    {
        var aliases = await payees.ListAliasesAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var payeeRows = await payees.ListAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var payeeById = payeeRows.ToDictionary(p => p.Id, p => p.DisplayName);

        var normalized = PayeeTextNormalizer.Normalize(request.Memo);
        if (normalized.Length == 0)
            return new ResolvePayeeDisplayDto(request.Memo, request.Memo);

        var alias = aliases.FirstOrDefault(a => a.AliasNormalized == normalized);
        if (alias is null)
            return new ResolvePayeeDisplayDto(request.Memo, request.Memo);

        var display = payeeById.TryGetValue(alias.LedgerPayeeId, out var name) ? name : request.Memo;
        return new ResolvePayeeDisplayDto(request.Memo, display);
    }
}