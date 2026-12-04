using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.BulkIssuedChequeSeries;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;

namespace Janus.Application.Obligations;

internal sealed class CreateBulkIssuedChequeSeriesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateBulkIssuedChequeSeriesCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateBulkIssuedChequeSeriesCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser,
            members,
            request.LedgerId,
            cancellationToken,
            LedgerMemberRole.Owner,
            LedgerMemberRole.Editor);
}

internal sealed class CreateBulkIssuedChequeSeriesCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IChequeBookRepository chequeBooks,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateBulkIssuedChequeSeriesCommand, BulkIssuedChequeSeriesResultDto>
{
    public async Task<BulkIssuedChequeSeriesResultDto> HandleAsync(
        CreateBulkIssuedChequeSeriesCommand request,
        CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, request.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ObligationAccountId);
        ChequeObligationHelpers.ValidateObligationAccount(obligationAccount, ObligationDirection.Payable, request.CurrencyCode);

        ChequeBook? book = null;
        if (request.ChequeBookId.HasValue)
        {
            book = await chequeBooks.GetByIdForUpdateAsync(request.LedgerId, request.ChequeBookId.Value, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("ChequeBook", request.ChequeBookId.Value);
        }

        var created = new List<BulkIssuedChequeSeriesItemDto>(request.Count);
        for (var i = 0; i < request.Count; i++)
        {
            var obligationId = Guid.CreateVersion7();
            var dueOn = request.FirstDueOn.AddDays(i * request.IntervalDays);
            var title = request.Count == 1
                ? request.TitlePrefix.Trim()
                : $"{request.TitlePrefix.Trim()} {i + 1}/{request.Count}";

            string? chequeNumber = null;
            Guid? chequeBookId = null;
            Guid? chequeLeafId = null;

            if (book is not null)
            {
                var leaf = book.ReserveLeafForIssuance();
                chequeNumber = leaf.SerialNumber;
                chequeBookId = book.Id;
                chequeLeafId = leaf.Id;
                book.LinkLeafToIssuedCheque(leaf.Id, obligationId);
            }

            var bankName = book?.BankName;
            var cheque = Obligation.CreateIssuedCheque(
                obligationId,
                request.LedgerId,
                title,
                request.ObligationAccountId,
                request.CurrencyCode,
                dueOn,
                request.Amount,
                bankName: bankName,
                chequeNumber: chequeNumber,
                chequeBookId: chequeBookId,
                chequeLeafId: chequeLeafId,
                memo: request.Memo);

            await obligations.AddAsync(cheque, cancellationToken).ConfigureAwait(false);
            created.Add(new BulkIssuedChequeSeriesItemDto(obligationId, dueOn, request.Amount, chequeNumber, chequeLeafId));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new BulkIssuedChequeSeriesResultDto(request.ChequeBookId, created);
    }
}