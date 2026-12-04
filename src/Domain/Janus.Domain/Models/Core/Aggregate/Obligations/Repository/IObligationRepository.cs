namespace Janus.Domain.Models.Core.Aggregate.Obligations.Repository;

/// <summary>Persistence port for obligations.</summary>
public interface IObligationRepository
{
    Task<Obligation?> GetInstallmentPlanByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetInstallmentPlanByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Obligation>> ListInstallmentPlansAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetIssuedChequeByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetIssuedChequeByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Obligation>> ListIssuedChequesAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetReceivedChequeByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetReceivedChequeByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Obligation>> ListReceivedChequesAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetPromissoryNoteByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetPromissoryNoteByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Obligation>> ListPromissoryNotesAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetBankGuaranteeByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetBankGuaranteeByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Obligation>> ListBankGuaranteesAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetUtilityBillByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetUtilityBillByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Obligation>> ListUtilityBillsAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetSubscriptionByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetSubscriptionByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Obligation>> ListSubscriptionsAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetInsurancePolicyByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetInsurancePolicyByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Obligation>> ListInsurancePoliciesAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(Obligation obligation, CancellationToken cancellationToken = default);

    /// <summary>Loads an obligation with all specialization navigations for reminder refresh.</summary>
    Task<Obligation?> GetByIdForReminderRefreshAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    /// <summary>Loads all obligations with navigations required for cash-flow projection.</summary>
    Task<IReadOnlyList<Obligation>> ListForCashFlowForecastAsync(Guid ledgerId, CancellationToken cancellationToken = default);
}