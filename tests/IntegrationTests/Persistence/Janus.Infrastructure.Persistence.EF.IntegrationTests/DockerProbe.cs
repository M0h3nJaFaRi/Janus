using System.Diagnostics;

namespace Janus.Infrastructure.Persistence.EF.IntegrationTests;

internal static class DockerProbe
{
    private static readonly Lazy<bool> IsRunning = new(Probe);

    public static bool IsAvailable => IsRunning.Value;

    private static bool Probe()
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = "docker",
                Arguments = "info",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            });

            if (process is null)
            {
                return false;
            }

            process.WaitForExit(TimeSpan.FromSeconds(10));
            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }
}