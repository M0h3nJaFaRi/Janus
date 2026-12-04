using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class ObligationBankGuaranteeTransitionTests
{
    private static Obligation CreateGuarantee() =>
        Obligation.CreateBankGuarantee(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Tender guarantee",
            obligationAccountId: 30,
            currencyCode: "IRR",
            amount: 50_000_000m,
            beneficiaryName: "Employer",
            issuingBankName: "Test Bank",
            expiresOn: new DateOnly(2027, 1, 1));

    [Fact]
    public void Happy_path_to_released()
    {
        var g = CreateGuarantee();
        g.ActivateBankGuarantee();
        g.ReleaseBankGuarantee(new DateOnly(2026, 12, 1));
        Assert.Equal(BankGuaranteeStatus.Released, g.BankGuarantee!.Status);
        Assert.Equal(new DateOnly(2026, 12, 1), g.BankGuarantee.ClosedOn);
    }

    [Fact]
    public void Release_without_activate_forbidden()
    {
        var g = CreateGuarantee();
        Assert.Throws<InvalidOperationException>(() => g.ReleaseBankGuarantee(new DateOnly(2026, 12, 1)));
    }

    [Fact]
    public void Expire_from_active()
    {
        var g = CreateGuarantee();
        g.ActivateBankGuarantee();
        g.ExpireBankGuarantee(new DateOnly(2027, 1, 1));
        Assert.Equal(BankGuaranteeStatus.Expired, g.BankGuarantee!.Status);
    }
}