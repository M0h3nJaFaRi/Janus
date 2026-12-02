using Janus.Application.Contracts.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

namespace Janus.Application.Ledgers;

internal static class LedgerMapping
{
    public static LedgerDto ToDto(this Ledger ledger) =>
        new(ledger.Id, ledger.Name, ledger.BaseCurrencyCode, (LedgerEncryptionModeApi)ledger.EncryptionMode);

    public static LedgerMemberDto ToDto(this LedgerMember member) =>
        new(member.Id, member.LedgerId, member.UserId, (LedgerMemberRoleApi)member.Role);

    public static LedgerMemberRole ToDomain(this LedgerMemberRoleApi role) => (LedgerMemberRole)role;
}