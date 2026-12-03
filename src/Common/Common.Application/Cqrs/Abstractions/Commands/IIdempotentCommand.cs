namespace Common.Application.Cqrs.Abstractions.Commands;

/// <summary>
/// Opt-in marker for commands that require idempotent handling.
/// </summary>
public interface IIdempotentCommand<TResponse> : ICommand<TResponse>
{
    /// <summary>
    /// Client-supplied identifier uniquely identifying this command attempt.
    /// </summary>
    Guid IdempotencyId { get; }
}