namespace Janus.Domain.Models.Core.Services.Planning;

/// <summary>PLN-02 fixed-rate amortization with optional lump-sum prepayment.</summary>
public static class LoanAmortizationSimulator
{
    public sealed record Input(
        decimal Principal,
        decimal AnnualNominalRatePercent,
        int TermMonths,
        decimal PrepaymentAmount,
        int PrepaymentAfterMonth);

    public sealed record ScheduleRow(int MonthIndex, decimal Payment, decimal Interest, decimal Principal, decimal Balance);

    public sealed record Result(
        decimal MonthlyPayment,
        decimal EffectiveAnnualRatePercent,
        int MonthsToPayOff,
        IReadOnlyList<ScheduleRow> Schedule);

    public static Result Simulate(Input input)
    {
        if (input.Principal <= 0m || input.TermMonths <= 0)
            throw new ArgumentOutOfRangeException(nameof(input));

        var monthlyRate = input.AnnualNominalRatePercent / 100m / 12m;
        var payment = monthlyRate == 0m
            ? Math.Round(input.Principal / input.TermMonths, 4, MidpointRounding.ToEven)
            : Math.Round(
                input.Principal * monthlyRate * DecimalPow(1m + monthlyRate, input.TermMonths)
                / (DecimalPow(1m + monthlyRate, input.TermMonths) - 1m),
                4,
                MidpointRounding.ToEven);

        var effectiveAnnual = monthlyRate == 0m
            ? 0m
            : Math.Round((DecimalPow(1m + monthlyRate, 12) - 1m) * 100m, 4, MidpointRounding.ToEven);

        var balance = input.Principal;
        var schedule = new List<ScheduleRow>();
        var month = 0;

        while (balance > 0.0001m && month < input.TermMonths * 3)
        {
            month++;
            var interest = Math.Round(balance * monthlyRate, 4, MidpointRounding.ToEven);
            var principalPortion = Math.Round(Math.Min(payment - interest, balance), 4, MidpointRounding.ToEven);
            if (principalPortion < 0m)
                principalPortion = balance;

            var prepay = month == input.PrepaymentAfterMonth && input.PrepaymentAmount > 0m
                ? Math.Min(input.PrepaymentAmount, balance - principalPortion)
                : 0m;

            balance = Math.Round(balance - principalPortion - prepay, 4, MidpointRounding.ToEven);
            schedule.Add(new ScheduleRow(month, payment + prepay, interest, principalPortion + prepay, Math.Max(0m, balance)));
        }

        return new Result(payment, effectiveAnnual, month, schedule);
    }

    private static decimal DecimalPow(decimal value, int exponent)
    {
        var result = 1m;
        for (var i = 0; i < exponent; i++)
            result *= value;
        return result;
    }
}