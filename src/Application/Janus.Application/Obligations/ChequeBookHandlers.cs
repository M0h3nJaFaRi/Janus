using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.ChequeBooks;
using Janus.Application.Contracts.Obligations.CreateChequeBook;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Obligations;

internal static class ChequeBookAuthorization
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
            currentUser, members, ledgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class CreateChequeBookAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateChequeBookCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateChequeBookCommand request, CancellationToken cancellationToken) =>
        ChequeBookAuthorization.EditorAsync<CreateChequeBookCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CreateChequeBookCommandHandler(
    ILedgerRepository ledgers,
    IChequeBookRepository chequeBooks,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateChequeBookCommand, ChequeBookDto>
{
    public async Task<ChequeBookDto> HandleAsync(CreateChequeBookCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var book = ChequeBook.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Title,
            request.SerialStart,
            request.LeafCount,
            request.BankName);

        await chequeBooks.AddAsync(book, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.ToDto();
    }
}

internal sealed class ListChequeBooksAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListChequeBooksQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListChequeBooksQuery request, CancellationToken cancellationToken) =>
        ChequeBookAuthorization.ViewerAsync<ListChequeBooksQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListChequeBooksQueryHandler(IChequeBookRepository chequeBooks)
    : IQueryHandler<ListChequeBooksQuery, IReadOnlyList<ChequeBookDto>>
{
    public async Task<IReadOnlyList<ChequeBookDto>> HandleAsync(ListChequeBooksQuery request, CancellationToken cancellationToken)
    {
        var books = await chequeBooks.ListAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return books.Select(b => b.ToDto()).ToArray();
    }
}

internal sealed class GetChequeBookAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetChequeBookQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetChequeBookQuery request, CancellationToken cancellationToken) =>
        ChequeBookAuthorization.ViewerAsync<GetChequeBookQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetChequeBookQueryHandler(IChequeBookRepository chequeBooks)
    : IQueryHandler<GetChequeBookQuery, ChequeBookDto>
{
    public async Task<ChequeBookDto> HandleAsync(GetChequeBookQuery request, CancellationToken cancellationToken)
    {
        var book = await chequeBooks.GetByIdAsync(request.LedgerId, request.ChequeBookId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("ChequeBook", request.ChequeBookId);
        return book.ToDto();
    }
}

internal sealed class SpoilChequeLeafAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<SpoilChequeLeafCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(SpoilChequeLeafCommand request, CancellationToken cancellationToken) =>
        ChequeBookAuthorization.EditorAsync<SpoilChequeLeafCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class SpoilChequeLeafCommandHandler(
    IChequeBookRepository chequeBooks,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<SpoilChequeLeafCommand, ChequeBookDto>
{
    public async Task<ChequeBookDto> HandleAsync(SpoilChequeLeafCommand request, CancellationToken cancellationToken)
    {
        var book = await chequeBooks.GetByIdForUpdateAsync(request.LedgerId, request.ChequeBookId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("ChequeBook", request.ChequeBookId);

        book.SpoilLeaf(request.ChequeLeafId);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.ToDto();
    }
}