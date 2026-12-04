namespace Janus.Application.Contracts.Obligations;

public sealed record ChequeLeafDto(
    Guid ChequeLeafId,
    int SequenceNumber,
    string SerialNumber,
    ChequeLeafStatusApi Status,
    Guid? IssuedChequeObligationId);

public sealed record ChequeBookDto(
    Guid ChequeBookId,
    Guid LedgerId,
    string Title,
    string? BankName,
    string SerialStart,
    int LeafCount,
    IReadOnlyList<ChequeLeafDto> Leaves);

public sealed record BulkIssuedChequeSeriesItemDto(
    Guid ObligationId,
    DateOnly DueOn,
    decimal Amount,
    string? ChequeNumber,
    Guid? ChequeLeafId);

public sealed record BulkIssuedChequeSeriesResultDto(
    Guid? ChequeBookId,
    IReadOnlyList<BulkIssuedChequeSeriesItemDto> Cheques);