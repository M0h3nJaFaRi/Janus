namespace Janus.Infrastructure.Persistence.EF.IntegrationTests;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class RequiresDockerFactAttribute : FactAttribute
{
    public RequiresDockerFactAttribute()
    {
        if (!DockerProbe.IsAvailable)
        {
            Skip = "Docker is not running (required for Testcontainers MySQL integration tests).";
        }
    }
}