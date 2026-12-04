namespace Janus.Application.Contracts.Obligations.CreateChequeBook;

public sealed record CreateChequeBookRequest(
    string Title,
    string SerialStart,
    int LeafCount,
    string? BankName);