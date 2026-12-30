namespace Janus.Domain.Models.Core.Services.Assets;

/// <summary>Deterministic pseudo-random source for reproducible simulations (AST-13).</summary>
public sealed class SeededRandomSource
{
    private readonly Random _random;

    public SeededRandomSource(int seed)
    {
        _random = new Random(seed);
    }

    public double NextDouble() => _random.NextDouble();

    /// <summary>Box-Muller transform for standard normal samples.</summary>
    public double NextStandardNormal()
    {
        var u1 = 1d - _random.NextDouble();
        var u2 = 1d - _random.NextDouble();
        return Math.Sqrt(-2d * Math.Log(u1)) * Math.Sin(2d * Math.PI * u2);
    }
}