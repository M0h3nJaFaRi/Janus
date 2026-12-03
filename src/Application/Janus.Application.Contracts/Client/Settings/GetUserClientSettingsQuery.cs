using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Client.Settings;

/// <summary>CLT-01/02 synced preferences for the current user.</summary>
public sealed record GetUserClientSettingsQuery : IQuery<UserClientSettingsDto>;