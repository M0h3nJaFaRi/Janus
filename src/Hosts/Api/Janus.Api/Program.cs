using System.Reflection;
using Janus.Root;

var builder = WebApplication.CreateBuilder(args);

var isEfDesignTool = Assembly.GetEntryAssembly()?.GetName().Name is "ef" or "dotnet-ef";

if (!isEfDesignTool)
{
    builder.Host.UseDefaultServiceProvider(spo =>
    {
        spo.ValidateScopes = true;
        spo.ValidateOnBuild = true;
    });
}
builder.Services.AddApiDependency(builder.Configuration, typeof(Janus.Api.AssemblyMarker).Assembly);
var app = builder.Build();
app.Services.ValidateAssembly();

app.UseApiPipeline()
   .MapApiEndpoints();

app.Run();

/// <summary>Expose entry point for integration tests.</summary>
public partial class Program;