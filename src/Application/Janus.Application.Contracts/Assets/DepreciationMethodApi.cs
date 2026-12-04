namespace Janus.Application.Contracts.Assets;

/// <summary>API depreciation method.</summary>
public enum DepreciationMethodApi : byte
{
    StraightLine = 0,
    DecliningBalance = 1,
}