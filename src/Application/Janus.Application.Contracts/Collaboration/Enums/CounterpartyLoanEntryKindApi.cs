namespace Janus.Application.Contracts.Collaboration.Enums;

public enum CounterpartyLoanEntryKindApi : byte
{
    OpenReceivable = 0,
    SettleReceivable = 1,
    OpenPayable = 2,
    SettlePayable = 3,
}