using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Janus.Application.Contracts.Ledgers;
using Janus.Application.Contracts.Ledgers.CreateLedger;
using Janus.Application.Contracts.Persistence;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;

namespace Janus.Application.Ledgers.Commands;

internal sealed class CreateLedgerAuthorizationPolicy(ICurrentUserAccessor currentUser)
    : IAuthorizationPolicy<CreateLedgerCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateLedgerCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireAuthenticatedAsync(currentUser, cancellationToken);
}

internal sealed class CreateLedgerCommandHandler(
    ILedgerRepository ledgers,
    ILedgerMemberRepository members,
    IJanusUnitOfWork unitOfWork,
    ICurrentUserAccessor currentUser) : ICommandHandler<CreateLedgerCommand, LedgerDto>
{
    public async Task<LedgerDto> HandleAsync(CreateLedgerCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId!.Value;
        var ledgerId = Guid.CreateVersion7();
        var memberId = Guid.CreateVersion7();
        var currency = string.IsNullOrWhiteSpace(request.BaseCurrencyCode) ? "IRR" : request.BaseCurrencyCode;

        var ledger = Ledger.Create(ledgerId, LedgerName.Create(request.Name), currency);
        var member = ledger.AddMember(memberId, userId, LedgerMemberRole.Owner);

        await ledgers.AddAsync(ledger, cancellationToken).ConfigureAwait(false);
        await members.AddAsync(member, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return ledger.ToDto();
    }
}