using System.Reflection;
using NetArchTest.Rules;

namespace Janus.ArchitectureTests;

public class LayerDependencyTests
{
    private static readonly Assembly DomainAssembly = typeof(Janus.Domain.AssemblyMarker).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(Janus.Application.AssemblyMarker).Assembly;
    private static readonly Assembly PersistenceAssembly = typeof(Janus.Infrastructure.Persistence.EF.AssemblyMarker).Assembly;
    private static readonly Assembly ApiAssembly = typeof(Janus.Api.AssemblyMarker).Assembly;
    private static readonly Assembly SchedulerAssembly = typeof(Janus.Scheduler.AssemblyMarker).Assembly;
    private static readonly Assembly ContractsAssembly = typeof(Janus.Application.Contracts.AssemblyMarker).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Janus.Infrastructure.AssemblyMarker).Assembly;
    private static readonly Assembly AclAssembly = typeof(Janus.Infrastructure.Acl.AssemblyMarker).Assembly;

    [Fact]
    public void Domain_must_not_reference_Infrastructure_or_EF()
    {
        var disallowed = new[]
        {
            "Janus.Infrastructure",
            "Janus.Infrastructure.Persistence.EF",
            "Janus.Infrastructure.Acl",
            "Microsoft.EntityFrameworkCore",
        };

        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(disallowed)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result, "Janus.Domain"));
    }

    [Fact]
    public void Application_must_not_reference_Infrastructure_layers()
    {
        var disallowed = new[]
        {
            "Janus.Infrastructure",
            "Janus.Infrastructure.Persistence.EF",
            "Janus.Infrastructure.Acl",
            "Janus.Api",
            "Janus.Scheduler",
        };

        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(disallowed)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result, "Janus.Application"));
    }

    [Fact]
    public void Api_must_not_reference_Domain_directly()
    {
        var result = Types.InAssembly(ApiAssembly)
            .ShouldNot()
            .HaveDependencyOn("Janus.Domain")
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result, "Janus.Api"));
    }

    [Fact]
    public void Infrastructure_Persistence_must_not_reference_Api_or_Scheduler()
    {
        var disallowed = new[] { "Janus.Api", "Janus.Scheduler" };

        var result = Types.InAssembly(PersistenceAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(disallowed)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result, "Janus.Infrastructure.Persistence.EF"));
    }

    [Fact]
    public void Application_Contracts_must_not_reference_Domain_or_Infrastructure()
    {
        var disallowed = new[]
        {
            "Janus.Domain",
            "Janus.Infrastructure",
            "Janus.Infrastructure.Persistence.EF",
            "Janus.Infrastructure.Acl",
            "Janus.Api",
            "Janus.Scheduler",
        };

        var result = Types.InAssembly(ContractsAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(disallowed)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result, "Janus.Application.Contracts"));
    }

    [Fact]
    public void Api_must_only_depend_on_contracts_and_shared_presentation()
    {
        var allowed = new[]
        {
            "Janus.Application.Contracts",
            "Janus.Api",
            "Janus.Root",
            "Common",
            "Asp",
            "Microsoft",
            "System",
            "FluentValidation",
            "Net",
        };

        var result = Types.InAssembly(ApiAssembly)
            .Should()
            .OnlyHaveDependenciesOn(allowed)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result, "Janus.Api"));
    }

    [Fact]
    public void Infrastructure_must_not_reference_hosts_or_Persistence_EF()
    {
        var disallowed = new[]
        {
            "Janus.Api",
            "Janus.Scheduler",
            "Janus.Infrastructure.Persistence.EF",
        };

        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(disallowed)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result, "Janus.Infrastructure"));
    }

    [Fact]
    public void Infrastructure_Acl_must_not_reference_hosts_or_Persistence_EF()
    {
        var disallowed = new[]
        {
            "Janus.Api",
            "Janus.Scheduler",
            "Janus.Infrastructure.Persistence.EF",
        };

        var result = Types.InAssembly(AclAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(disallowed)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result, "Janus.Infrastructure.Acl"));
    }

    [Fact]
    public void Scheduler_must_not_contain_business_handlers_in_Application_namespace()
    {
        // Thin host: Scheduler should not define Application-layer handlers under its assembly.
        var result = Types.InAssembly(SchedulerAssembly)
            .ShouldNot()
            .ResideInNamespace("Janus.Application")
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result, "Janus.Scheduler"));
    }

    private static string Describe(TestResult result, string layer)
    {
        if (result.IsSuccessful)
        {
            return string.Empty;
        }

        var failing = string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>());
        return $"{layer} architecture violation. Failing types: {failing}";
    }
}