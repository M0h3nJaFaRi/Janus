using Janus.Root;
using Janus.Scheduler;

var builder = Host.CreateApplicationBuilder(args);
builder.Services
    .AddSchedulerDependency(builder.Configuration, typeof(Janus.Scheduler.AssemblyMarker).Assembly)
    .AddJanusSchedulerJobs(builder.Configuration);

var host = builder.Build();

host.Services.ValidateAssembly();

host.Run();