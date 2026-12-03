namespace Janus.Application.Contracts.Users;

public sealed record UserProfileDto(
    Guid Id,
    string DisplayName,
    string PreferredLocale);