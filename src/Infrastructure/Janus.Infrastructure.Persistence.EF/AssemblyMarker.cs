using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Janus.Infrastructure.Persistence.EF.UnitTests")]
[assembly: InternalsVisibleTo("Janus.Infrastructure.Persistence.EF.IntegrationTests")]
[assembly: InternalsVisibleTo("Janus.Infrastructure.UnitTests")]

namespace Janus.Infrastructure.Persistence.EF;

/// <summary>
/// Marker type used for assembly discovery and registration.
/// </summary>
public sealed class AssemblyMarker;
