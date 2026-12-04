using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class InstallmentObligationStateMachineTests
{
    public static IEnumerable<object[]> TransitionMatrix() =>
        InstallmentObligationStateMachine.AllPairs()
            .Select(p => new object[]
            {
                p.From,
                p.To,
                InstallmentObligationStateMachine.CanTransition(p.From, p.To),
            });

    [Theory]
    [MemberData(nameof(TransitionMatrix))]
    public void CanTransition_matches_adr_matrix(InstallmentStatus from, InstallmentStatus to, bool expected) =>
        Assert.Equal(expected, InstallmentObligationStateMachine.CanTransition(from, to));

    [Fact]
    public void Terminal_states_have_no_outbound_transitions()
    {
        foreach (var target in InstallmentObligationStateMachine.AllowedTargets(InstallmentStatus.Paid))
            Assert.Fail($"Paid should be terminal but allows {target}");

        foreach (var target in InstallmentObligationStateMachine.AllowedTargets(InstallmentStatus.Prepaid))
            Assert.Fail($"Prepaid should be terminal but allows {target}");
    }
}