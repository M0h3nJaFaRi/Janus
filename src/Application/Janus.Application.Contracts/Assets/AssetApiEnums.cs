namespace Janus.Application.Contracts.Assets;

/// <summary>API asset classification.</summary>
public enum AssetKindApi : byte
{
    Generic = 0,
    Investment = 1,
    Property = 2,
    Deposit = 3,
    Gold = 4,
    Coin = 5,
}