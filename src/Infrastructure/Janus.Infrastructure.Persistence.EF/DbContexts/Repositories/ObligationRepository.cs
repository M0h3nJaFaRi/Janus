using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class ObligationRepository(JanusDbContext dbContext) : IObligationRepository
{
    private IQueryable<Obligation> InstallmentPlans(Guid ledgerId) =>
        dbContext.Obligations
            .Where(o => o.LedgerId == ledgerId && o.Kind == ObligationKind.InstallmentPlan);

    public Task<Obligation?> GetInstallmentPlanByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        InstallmentPlans(ledgerId).AsNoTracking()
            .Include("_installments")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public Task<Obligation?> GetInstallmentPlanByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        InstallmentPlans(ledgerId)
            .Include("_installments")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public async Task<IReadOnlyList<Obligation>> ListInstallmentPlansAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await InstallmentPlans(ledgerId).AsNoTracking()
            .Include("_installments")
            .OrderBy(o => o.Title)
            .ToListAsync(cancellationToken);

    private IQueryable<Obligation> IssuedCheques(Guid ledgerId) =>
        dbContext.Obligations
            .Where(o => o.LedgerId == ledgerId && o.Kind == ObligationKind.IssuedCheque);

    public Task<Obligation?> GetIssuedChequeByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        IssuedCheques(ledgerId).AsNoTracking()
            .Include("_cheque")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public Task<Obligation?> GetIssuedChequeByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        IssuedCheques(ledgerId)
            .Include("_cheque")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public async Task<IReadOnlyList<Obligation>> ListIssuedChequesAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await IssuedCheques(ledgerId).AsNoTracking()
            .Include("_cheque")
            .OrderBy(o => o.Title)
            .ToListAsync(cancellationToken);

    private IQueryable<Obligation> ReceivedCheques(Guid ledgerId) =>
        dbContext.Obligations
            .Where(o => o.LedgerId == ledgerId && o.Kind == ObligationKind.ReceivedCheque);

    public Task<Obligation?> GetReceivedChequeByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        ReceivedCheques(ledgerId).AsNoTracking()
            .Include("_cheque")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public Task<Obligation?> GetReceivedChequeByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        ReceivedCheques(ledgerId)
            .Include("_cheque")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public async Task<IReadOnlyList<Obligation>> ListReceivedChequesAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await ReceivedCheques(ledgerId).AsNoTracking()
            .Include("_cheque")
            .OrderBy(o => o.Title)
            .ToListAsync(cancellationToken);

    private IQueryable<Obligation> PromissoryNotes(Guid ledgerId) =>
        dbContext.Obligations
            .Where(o => o.LedgerId == ledgerId && o.Kind == ObligationKind.PromissoryNote);

    public Task<Obligation?> GetPromissoryNoteByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        PromissoryNotes(ledgerId).AsNoTracking()
            .Include("_promissoryNote")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public Task<Obligation?> GetPromissoryNoteByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        PromissoryNotes(ledgerId)
            .Include("_promissoryNote")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public async Task<IReadOnlyList<Obligation>> ListPromissoryNotesAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await PromissoryNotes(ledgerId).AsNoTracking()
            .Include("_promissoryNote")
            .OrderBy(o => o.Title)
            .ToListAsync(cancellationToken);

    private IQueryable<Obligation> BankGuarantees(Guid ledgerId) =>
        dbContext.Obligations
            .Where(o => o.LedgerId == ledgerId && o.Kind == ObligationKind.BankGuarantee);

    public Task<Obligation?> GetBankGuaranteeByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        BankGuarantees(ledgerId).AsNoTracking()
            .Include("_bankGuarantee")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public Task<Obligation?> GetBankGuaranteeByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        BankGuarantees(ledgerId)
            .Include("_bankGuarantee")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public async Task<IReadOnlyList<Obligation>> ListBankGuaranteesAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await BankGuarantees(ledgerId).AsNoTracking()
            .Include("_bankGuarantee")
            .OrderBy(o => o.Title)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Obligation obligation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(obligation);
        await dbContext.Obligations.AddAsync(obligation, cancellationToken);
    }
}