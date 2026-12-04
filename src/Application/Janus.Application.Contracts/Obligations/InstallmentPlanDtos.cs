namespace Janus.Application.Contracts.Obligations;

public sealed record InstallmentPlanInstallmentDto(
    Guid InstallmentId,
    int SequenceNumber,
    DateOnly DueOn,
    decimal Amount,
    InstallmentStatusApi Status,
    DateOnly? PaidOn,
    Guid? JournalEntryId,
    Guid? LedgerTransactionId);

public sealed record InstallmentPlanDto(
    Guid ObligationId,
    Guid LedgerId,
    ObligationDirectionApi Direction,
    string Title,
    string? Memo,
    ulong ObligationAccountId,
    string CurrencyCode,
    IReadOnlyList<InstallmentPlanInstallmentDto> Installments);

public sealed record PayInstallmentResultDto(
    Guid ObligationId,
    Guid InstallmentId,
    Guid LedgerTransactionId,
    Guid JournalEntryId,
    InstallmentStatusApi Status,
    decimal Amount,
    string CurrencyCode);