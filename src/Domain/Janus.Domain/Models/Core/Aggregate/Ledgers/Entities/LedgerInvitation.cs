using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;

/// <summary>
/// Pending email invitation to join a shared ledger (CPT-02).
/// </summary>
public sealed class LedgerInvitation : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public Guid LedgerId { get; private set; }

    public string InviteeEmail { get; private set; } = null!;

    public LedgerMemberRole Role { get; private set; }

    public LedgerInvitationStatus Status { get; private set; }

    public Guid InvitedByUserId { get; private set; }

    public DateTimeOffset ExpiresAtUtc { get; private set; }

    public Guid? AcceptedByUserId { get; private set; }

    public DateTimeOffset? AcceptedAtUtc { get; private set; }

    private LedgerInvitation() { }

    public static LedgerInvitation Create(
        Guid id,
        Guid ledgerId,
        string inviteeEmail,
        LedgerMemberRole role,
        Guid invitedByUserId,
        DateTimeOffset expiresAtUtc,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inviteeEmail);
        if (role == LedgerMemberRole.Owner)
            throw new InvalidOperationException("Owner role cannot be granted via invitation.");

        var normalized = NormalizeEmail(inviteeEmail);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new LedgerInvitation(id, createdBy)
        {
            LedgerId = ledgerId,
            InviteeEmail = normalized,
            Role = role,
            Status = LedgerInvitationStatus.Pending,
            InvitedByUserId = invitedByUserId,
            ExpiresAtUtc = expiresAtUtc,
        };

        EntityDomainEventSupport.Raise(
            row._domainEvents,
            new LedgerInvitationCreatedEvent(ledgerId, row.Id, at));

        return row;
    }

    public void Revoke(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status != LedgerInvitationStatus.Pending)
            throw new InvalidOperationException("Only pending invitations can be revoked.");

        Status = LedgerInvitationStatus.Revoked;
        Touch(modifiedBy);

        EntityDomainEventSupport.Raise(
            _domainEvents,
            new LedgerInvitationRevokedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public void MarkExpired(DateTimeOffset nowUtc, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status != LedgerInvitationStatus.Pending)
            return;

        if (nowUtc < ExpiresAtUtc)
            return;

        Status = LedgerInvitationStatus.Expired;
        Touch(modifiedBy);

        EntityDomainEventSupport.Raise(
            _domainEvents,
            new LedgerInvitationExpiredEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public void Accept(Guid acceptingUserId, string acceptingUserEmail, DateTimeOffset nowUtc, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status != LedgerInvitationStatus.Pending)
            throw new InvalidOperationException("Invitation is not pending.");

        if (nowUtc >= ExpiresAtUtc)
        {
            Status = LedgerInvitationStatus.Expired;
            Touch(modifiedBy);
            throw new InvalidOperationException("Invitation has expired.");
        }

        if (!string.Equals(NormalizeEmail(acceptingUserEmail), InviteeEmail, StringComparison.Ordinal))
            throw new InvalidOperationException("Invitation email does not match the signed-in user.");

        Status = LedgerInvitationStatus.Accepted;
        AcceptedByUserId = acceptingUserId;
        AcceptedAtUtc = nowUtc;
        Touch(modifiedBy);

        EntityDomainEventSupport.Raise(
            _domainEvents,
            new LedgerInvitationAcceptedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();

    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    private LedgerInvitation(Guid id, ulong? createdBy) : base(id, createdBy) { }
}