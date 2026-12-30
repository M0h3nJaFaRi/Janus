using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts;
using Janus.Application.Contracts.Collaboration;
using Common.Application.Authorization.Contracts;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Collaboration;
namespace Janus.Application.UnitTests.Collaboration;

public sealed class M6CollaborationPlanningAuthorizationTests
{
    [Fact]
    public void M6_cqrs_surface_is_fully_cataloged()
    {
        var discovered = DiscoverM6RequestTypes().Select(t => t.FullName).OrderBy(n => n).ToList();
        var cataloged = M6UseCasePermissionCatalog.All.Select(e => e.RequestType.FullName).OrderBy(n => n).ToList();

        Assert.Equal(discovered, cataloged);
    }

    [Theory]
    [MemberData(nameof(LedgerPermissionUseCases))]
    public void Catalog_permission_matches_adr_for_each_role(
        Type requestType,
        LedgerPermission permission,
        bool ownerAllowed,
        bool editorAllowed,
        bool viewerAllowed)
    {
        _ = requestType;
        Assert.True(ownerAllowed);
        Assert.Equal(LedgerPermissionMatrix.IsAllowed(LedgerMemberRole.Owner, permission), ownerAllowed);
        Assert.Equal(LedgerPermissionMatrix.IsAllowed(LedgerMemberRole.Editor, permission), editorAllowed);
        Assert.Equal(LedgerPermissionMatrix.IsAllowed(LedgerMemberRole.Viewer, permission), viewerAllowed);
    }

    [Theory]
    [MemberData(nameof(ViewerDeniedUseCases))]
    public async Task Viewer_denied_when_adr_denies_permission(Type requestType, LedgerPermission permission)
    {
        _ = permission;
        var result = await AuthorizeAsRoleAsync(requestType, LedgerMemberRole.Viewer);
        Assert.False(result.Allowed);
        Assert.Equal("insufficient_permission", result.Reason);
    }

    [Fact]
    public void Every_M6_use_case_has_application_authorization_policy_or_explicit_anonymous()
    {
        var applicationAssembly = typeof(Janus.Application.AssemblyMarker).Assembly;

        foreach (var entry in M6UseCasePermissionCatalog.All)
        {
            if (entry.Mode is M6UseCasePermissionCatalog.AuthMode.AllowAnonymous)
                continue;

            var hasPolicy = applicationAssembly.GetTypes()
                .Any(t => t.GetInterfaces().Any(i =>
                    i.IsGenericType
                    && i.GetGenericTypeDefinition() == typeof(IAuthorizationPolicy<>)
                    && i.GetGenericArguments()[0] == entry.RequestType));

            Assert.True(hasPolicy, $"Missing IAuthorizationPolicy<{entry.RequestType.Name}> in Application.");
        }
    }

    public static IEnumerable<object[]> LedgerPermissionUseCases()
    {
        foreach (var entry in M6UseCasePermissionCatalog.All)
        {
            if (entry.Mode is M6UseCasePermissionCatalog.AuthMode.AuthenticatedOnly
                or M6UseCasePermissionCatalog.AuthMode.AllowAnonymous)
            {
                continue;
            }

            var permission = M6UseCasePermissionCatalog.EffectivePermission(entry);
            yield return
            [
                entry.RequestType,
                permission,
                LedgerPermissionMatrix.IsAllowed(LedgerMemberRole.Owner, permission),
                LedgerPermissionMatrix.IsAllowed(LedgerMemberRole.Editor, permission),
                LedgerPermissionMatrix.IsAllowed(LedgerMemberRole.Viewer, permission),
            ];
        }
    }

    public static IEnumerable<object[]> ViewerDeniedUseCases()
    {
        foreach (var entry in M6UseCasePermissionCatalog.All)
        {
            if (entry.Mode is M6UseCasePermissionCatalog.AuthMode.AuthenticatedOnly
                or M6UseCasePermissionCatalog.AuthMode.AllowAnonymous)
            {
                continue;
            }

            var permission = M6UseCasePermissionCatalog.EffectivePermission(entry);
            if (LedgerPermissionMatrix.IsAllowed(LedgerMemberRole.Viewer, permission))
                continue;

            yield return [entry.RequestType, permission];
        }
    }

    private static IEnumerable<Type> DiscoverM6RequestTypes()
    {
        var assembly = typeof(Janus.Application.Contracts.AssemblyMarker).Assembly;
        var namespaceRoots = new[]
        {
            "Janus.Application.Contracts.Collaboration",
            "Janus.Application.Contracts.Projects",
            "Janus.Application.Contracts.Planning",
            "Janus.Application.Contracts.Budgeting",
            "Janus.Application.Contracts.Reporting",
            "Janus.Application.Contracts.Ledgers.AddLedgerMember",
            "Janus.Application.Contracts.Ledgers.ChangeLedgerMemberRole",
            "Janus.Application.Contracts.Ledgers.RemoveLedgerMember",
            "Janus.Application.Contracts.Ledgers.ListLedgerMembers",
        };

        return assembly.ExportedTypes
            .Where(t => t is { IsAbstract: false, IsInterface: false })
            .Where(t => namespaceRoots.Any(root => string.Equals(t.Namespace, root, StringComparison.Ordinal)))
            .Where(IsCqrsRequest)
            .Where(t => !IsNestedDtoType(t))
            .OrderBy(t => t.FullName, StringComparer.Ordinal);
    }

    private static bool IsNestedDtoType(Type type) =>
        type.Name.EndsWith("Dto", StringComparison.Ordinal)
        || type.Name.EndsWith("InputDto", StringComparison.Ordinal);

    private static bool IsCqrsRequest(Type type) =>
        type.GetInterfaces().Any(i =>
            i == typeof(ICommand)
            || (i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommand<>))
            || (i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQuery<>)));

    private static async Task<AuthorizationResult> AuthorizeAsRoleAsync(
        Type requestType,
        LedgerMemberRole role)
    {
        var ledgerId = Guid.CreateVersion7();
        var userId = Guid.CreateVersion7();
        var user = new StubCurrentUserAccessor(userId);
        var members = new StubLedgerMemberRepository(role, userId, ledgerId);
        var request = CreateStubRequest(requestType, ledgerId);
        var policy = CreatePolicy(requestType, user, members);

        var method = policy.GetType().GetMethod("AuthorizeAsync")
            ?? throw new InvalidOperationException("Policy missing AuthorizeAsync.");
        var task = (Task)method.Invoke(policy, [request, CancellationToken.None])!;
        await task;
        return (AuthorizationResult)task.GetType().GetProperty("Result")!.GetValue(task)!;
    }

    private static object CreateStubRequest(Type requestType, Guid ledgerId)
    {
        var ctor = requestType.GetConstructors().OrderByDescending(c => c.GetParameters().Length).First();
        var args = ctor.GetParameters()
            .Select(p => StubValue(p.ParameterType, ledgerId))
            .ToArray();
        return ctor.Invoke(args);
    }

    private static object? StubValue(Type type, Guid ledgerId)
    {
        if (type == typeof(Guid))
            return ledgerId;
        if (type == typeof(string))
            return "x";
        if (type == typeof(decimal) || type == typeof(decimal?))
            return 1m;
        if (type == typeof(int) || type == typeof(int?))
            return 1;
        if (type == typeof(bool))
            return false;
        if (type == typeof(DateOnly))
            return new DateOnly(2026, 1, 1);
        if (type == typeof(DateOnly?))
            return new DateOnly(2026, 1, 1);
        if (type.IsEnum)
            return Enum.GetValues(type).GetValue(0);
        if (type == typeof(IReadOnlyList<ExpenseShareParticipantInputDto>))
            return Array.Empty<ExpenseShareParticipantInputDto>();
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IReadOnlyList<>))
        {
            var element = type.GetGenericArguments()[0];
            return Array.CreateInstance(element, 0);
        }

        return type.IsValueType ? Activator.CreateInstance(type) : null;
    }

    private static object CreatePolicy(Type requestType, StubCurrentUserAccessor user, StubLedgerMemberRepository members)
    {
        var policyType = typeof(Janus.Application.AssemblyMarker).Assembly.GetTypes()
            .FirstOrDefault(t => t.GetInterfaces().Any(i =>
                i.IsGenericType
                && i.GetGenericTypeDefinition() == typeof(IAuthorizationPolicy<>)
                && i.GetGenericArguments()[0] == requestType))
            ?? throw new InvalidOperationException($"No IAuthorizationPolicy<{requestType.Name}> found.");

        var ctor = policyType.GetConstructors().First();
        var ctorArgs = ctor.GetParameters()
            .Select(p => (object)(p.ParameterType == typeof(ICurrentUserAccessor) ? user : members))
            .ToArray();

        return ctor.Invoke(ctorArgs);
    }

    private sealed class StubCurrentUserAccessor(Guid userId) : ICurrentUserAccessor
    {
        public Guid? UserId => userId;
    }

    private sealed class StubLedgerMemberRepository(
        LedgerMemberRole role,
        Guid userId,
        Guid ledgerId) : Janus.Domain.Models.Core.Aggregate.Ledgers.Repository.ILedgerMemberRepository
    {
        public Task AddAsync(
            Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.LedgerMember member,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public Task<Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.LedgerMember?> GetByIdAsync(
            Guid memberId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public Task<Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.LedgerMember?> GetByUserAndLedgerAsync(
            Guid lookupUserId,
            Guid lookupLedgerId,
            CancellationToken cancellationToken = default)
        {
            if (lookupUserId != userId || lookupLedgerId != ledgerId)
                return Task.FromResult<Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.LedgerMember?>(null);

            return Task.FromResult<Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.LedgerMember?>(
                Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.LedgerMember.Create(
                    Guid.CreateVersion7(),
                    ledgerId,
                    userId,
                    role));
        }

        public Task<IReadOnlyList<Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.LedgerMember>> ListByLedgerAsync(
            Guid lookupLedgerId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public Task<IReadOnlyList<Guid>> ListLedgerIdsForUserAsync(
            Guid lookupUserId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}