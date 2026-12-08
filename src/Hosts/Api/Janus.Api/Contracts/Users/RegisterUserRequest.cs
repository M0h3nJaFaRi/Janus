namespace Janus.Api.Contracts.Users;

public sealed record RegisterUserRequest(
    string DisplayName,
    string? Email,
    string? Phone,
    string PreferredLocale = "fa-IR");