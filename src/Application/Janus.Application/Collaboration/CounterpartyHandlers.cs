using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Collaboration;
using Janus.Application.Contracts.Collaboration.Enums;
using Janus.Application.Contracts.Persistence;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Counterparties;
using Janus.Domain.Models.Core.Aggregate.Counterparties.Enums;
using Janus.Domain.Models.Core.Aggregate.Counterparties.Repository;
using Janus.Domain.Models.Core.Collaboration;
using Janus.Domain.Models.Core.Services;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Application.Collaboration;

internal sealed class CreateLedgerCounterpartyAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateLedgerCounterpartyCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateLedgerCounterpartyCommand request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ManageCounterparties, cancellationToken);
}

internal sealed class CreateLedgerCounterpartyCommandHandler(
    ILedgerCounterpartyRepository counterparties,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateLedgerCounterpartyCommand, LedgerCounterpartyDto>
{
    public async Task<LedgerCounterpartyDto> HandleAsync(CreateLedgerCounterpartyCommand request, CancellationToken cancellationToken)
    {
        var row = LedgerCounterparty.Create(Guid.CreateVersion7(), request.LedgerId, request.DisplayName);
        await counterparties.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class ListLedgerCounterpartiesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerCounterpartiesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerCounterpartiesQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ViewCounterparties, cancellationToken);
}

internal sealed class ListLedgerCounterpartiesQueryHandler(ILedgerCounterpartyRepository counterparties)
    : IQueryHandler<ListLedgerCounterpartiesQuery, IReadOnlyList<LedgerCounterpartyDto>>
{
    public async Task<IReadOnlyList<LedgerCounterpartyDto>> HandleAsync(ListLedgerCounterpartiesQuery request, CancellationToken cancellationToken)
    {
        var rows = await counterparties.ListAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => r.ToDto()).ToList();
    }
}

internal sealed class PostCounterpartyLoanEntryAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<PostCounterpartyLoanEntryCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(PostCounterpartyLoanEntryCommand request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ManageCounterparties, cancellationToken);
}

internal sealed class PostCounterpartyLoanEntryCommandHandler(
    ILedgerCounterpartyRepository counterparties,
    ICounterpartyLoanEntryRepository entries,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<PostCounterpartyLoanEntryCommand, CounterpartyLoanEntryDto>
{
    public async Task<CounterpartyLoanEntryDto> HandleAsync(PostCounterpartyLoanEntryCommand request, CancellationToken cancellationToken)
    {
        _ = await counterparties.GetByIdAsync(request.LedgerId, request.CounterpartyId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerCounterparty", request.CounterpartyId);

        if (request.Amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(request.Amount));

        var kind = request.Kind.ToDomain();
        var money = Money.Create(request.Amount, request.CurrencyCode);

        if (kind is CounterpartyLoanEntryKind.SettleReceivable or CounterpartyLoanEntryKind.SettlePayable)
        {
            var existing = await entries.ListByCounterpartyAsync(request.LedgerId, request.CounterpartyId, cancellationToken)
                .ConfigureAwait(false);
            var lines = existing.Select(e => new CounterpartyLoanBalanceCalculator.EntryLine(e.Kind, e.Amount)).ToList();
            var balances = CounterpartyLoanBalanceCalculator.Compute(lines, request.CurrencyCode);

            if (kind == CounterpartyLoanEntryKind.SettleReceivable && request.Amount > balances.Receivable.Amount)
                throw new InvalidOperationException("Settlement exceeds outstanding receivable balance.");

            if (kind == CounterpartyLoanEntryKind.SettlePayable && request.Amount > balances.Payable.Amount)
                throw new InvalidOperationException("Settlement exceeds outstanding payable balance.");
        }

        var row = CounterpartyLoanEntry.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.CounterpartyId,
            kind,
            money,
            request.OccurredOn,
            request.Memo,
            request.LedgerTransactionId);

        await entries.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class ListCounterpartyLoanEntriesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListCounterpartyLoanEntriesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListCounterpartyLoanEntriesQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ViewCounterparties, cancellationToken);
}

internal sealed class ListCounterpartyLoanEntriesQueryHandler(ICounterpartyLoanEntryRepository entries)
    : IQueryHandler<ListCounterpartyLoanEntriesQuery, IReadOnlyList<CounterpartyLoanEntryDto>>
{
    public async Task<IReadOnlyList<CounterpartyLoanEntryDto>> HandleAsync(ListCounterpartyLoanEntriesQuery request, CancellationToken cancellationToken)
    {
        var rows = await entries.ListByCounterpartyAsync(request.LedgerId, request.CounterpartyId, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => r.ToDto()).ToList();
    }
}

internal sealed class GetCounterpartyBalanceAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetCounterpartyBalanceQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetCounterpartyBalanceQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ViewCounterparties, cancellationToken);
}

internal sealed class GetCounterpartyBalanceQueryHandler(ICounterpartyLoanEntryRepository entries)
    : IQueryHandler<GetCounterpartyBalanceQuery, CounterpartyBalanceDto>
{
    public async Task<CounterpartyBalanceDto> HandleAsync(GetCounterpartyBalanceQuery request, CancellationToken cancellationToken)
    {
        var rows = await entries.ListByCounterpartyAsync(request.LedgerId, request.CounterpartyId, cancellationToken)
            .ConfigureAwait(false);

        var byCurrency = rows
            .GroupBy(r => r.Amount.Currency.Value, StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var lines = g.Select(e => new CounterpartyLoanBalanceCalculator.EntryLine(e.Kind, e.Amount)).ToList();
                var b = CounterpartyLoanBalanceCalculator.Compute(lines, g.Key);
                return new CounterpartyCurrencyBalanceDto(
                    g.Key,
                    b.Receivable.Amount,
                    b.Payable.Amount,
                    b.Receivable.Amount - b.Payable.Amount);
            })
            .OrderBy(c => c.CurrencyCode)
            .ToList();

        return new CounterpartyBalanceDto(request.CounterpartyId, byCurrency);
    }
}