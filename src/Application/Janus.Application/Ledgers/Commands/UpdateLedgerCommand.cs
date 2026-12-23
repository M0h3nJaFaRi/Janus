using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Ledgers;
using Janus.Application.Contracts.Ledgers.UpdateLedger;
using Janus.Application.Contracts.Persistence;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Collaboration;
using Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;

namespace Janus.Application.Ledgers.Commands;

internal sealed class UpdateLedgerAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateLedgerCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateLedgerCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageLedgerSettings, cancellationToken);
}

internal sealed class UpdateLedgerCommandHandler(
    ILedgerRepository ledgers,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateLedgerCommand, LedgerDto>
{
    public async Task<LedgerDto> HandleAsync(UpdateLedgerCommand request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdForUpdateAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var currency = string.IsNullOrWhiteSpace(request.BaseCurrencyCode) ? ledger.BaseCurrencyCode : request.BaseCurrencyCode;
        ledger.UpdateSettings(LedgerName.Create(request.Name), currency);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ledger.ToDto();
    }
}