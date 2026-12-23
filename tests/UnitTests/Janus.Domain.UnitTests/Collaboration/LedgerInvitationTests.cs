using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

namespace Janus.Domain.UnitTests.Collaboration;

public sealed class LedgerInvitationTests
{
    [Fact]
    public void Accept_happy_path_creates_membership_role()
    {
        var id = Guid.CreateVersion7();
        var ledgerId = Guid.CreateVersion7();
        var inviter = Guid.CreateVersion7();
        var expires = DateTimeOffset.UtcNow.AddDays(7);

        var invite = LedgerInvitation.Create(id, ledgerId, "User@Example.com", LedgerMemberRole.Editor, inviter, expires);
        var userId = Guid.CreateVersion7();
        var now = DateTimeOffset.UtcNow;

        invite.Accept(userId, "user@example.com", now);

        Assert.Equal(LedgerInvitationStatus.Accepted, invite.Status);
        Assert.Equal(userId, invite.AcceptedByUserId);
        Assert.Equal(LedgerMemberRole.Editor, invite.Role);
    }

    [Fact]
    public void Accept_rejects_email_mismatch()
    {
        var invite = LedgerInvitation.Create(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "a@b.com",
            LedgerMemberRole.Viewer,
            Guid.CreateVersion7(),
            DateTimeOffset.UtcNow.AddDays(1));

        Assert.Throws<InvalidOperationException>(() =>
            invite.Accept(Guid.CreateVersion7(), "other@b.com", DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Owner_role_cannot_be_invited()
    {
        Assert.Throws<InvalidOperationException>(() =>
            LedgerInvitation.Create(
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                "a@b.com",
                LedgerMemberRole.Owner,
                Guid.CreateVersion7(),
                DateTimeOffset.UtcNow.AddDays(1)));
    }
}