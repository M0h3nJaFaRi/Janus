using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Users.GetCurrentUserProfile;

public sealed record GetCurrentUserProfileQuery : IQuery<UserProfileDto>;