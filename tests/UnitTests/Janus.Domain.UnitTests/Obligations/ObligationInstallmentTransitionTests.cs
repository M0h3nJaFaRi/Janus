using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class ObligationInstallmentTransitionTests
{
    private static Obligation CreatePlan() =>
        Obligation.CreateInstallmentPlan(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ObligationDirection.Payable,
            "Loan",
            obligationAccountId: 10,
            currencyCode: "IRR",
            schedule: [(new DateOnly(2026, 6, 15), 1_000_000m)]);

    [Fact]
    public void MarkDue_allows_scheduled_to_due()
    {
        var plan = CreatePlan();
        var id = plan.Installments[0].Id;
        plan.MarkInstallmentDue(id);
        Assert.Equal(InstallmentStatus.Due, plan.Installments[0].Status);
    }

    [Fact]
    public void MarkDue_forbidden_from_paid()
    {
        var plan = CreatePlan();
        var line = plan.Installments[0].Id;
        plan.MarkInstallmentDue(line);
        plan.PayInstallment(line, new DateOnly(2026, 6, 15), Guid.NewGuid(), Guid.NewGuid());
        Assert.Throws<InvalidOperationException>(() => plan.MarkInstallmentDue(line));
    }

    [Fact]
    public void Pay_early_prepaid_from_scheduled()
    {
        var plan = CreatePlan();
        var line = plan.Installments[0].Id;
        plan.PayInstallment(line, new DateOnly(2026, 6, 1), Guid.NewGuid(), Guid.NewGuid());
        Assert.Equal(InstallmentStatus.Prepaid, plan.Installments[0].Status);
    }

    [Fact]
    public void Pay_on_time_from_scheduled_goes_due_then_paid()
    {
        var plan = CreatePlan();
        var line = plan.Installments[0].Id;
        plan.PayInstallment(line, new DateOnly(2026, 6, 15), Guid.NewGuid(), Guid.NewGuid());
        Assert.Equal(InstallmentStatus.Paid, plan.Installments[0].Status);
    }

    [Fact]
    public void Overdue_to_paid_allowed()
    {
        var plan = CreatePlan();
        var line = plan.Installments[0].Id;
        plan.MarkInstallmentDue(line);
        plan.MarkInstallmentOverdue(line);
        plan.PayInstallment(line, new DateOnly(2026, 7, 1), Guid.NewGuid(), Guid.NewGuid());
        Assert.Equal(InstallmentStatus.Paid, plan.Installments[0].Status);
    }

    [Fact]
    public void Overdue_to_prepaid_forbidden()
    {
        var plan = CreatePlan();
        var line = plan.Installments[0].Id;
        plan.MarkInstallmentDue(line);
        plan.MarkInstallmentOverdue(line);
        Assert.Throws<InvalidOperationException>(() =>
            plan.PayInstallment(line, new DateOnly(2026, 6, 1), Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public void Paid_to_due_forbidden()
    {
        var plan = CreatePlan();
        var line = plan.Installments[0].Id;
        plan.PayInstallment(line, new DateOnly(2026, 6, 1), Guid.NewGuid(), Guid.NewGuid());
        Assert.Throws<InvalidOperationException>(() => plan.MarkInstallmentDue(line));
    }
}