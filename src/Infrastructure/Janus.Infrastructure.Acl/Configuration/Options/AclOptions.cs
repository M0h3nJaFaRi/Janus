namespace Janus.Infrastructure.Acl.Configuration.Options;

/// <summary>
/// API ACL options under <c>Infrastructure:Acl</c>.
/// </summary>
public sealed class AclOptions
{
    public const string SectionName = "Infrastructure:Acl";

    /// <summary>
    /// When true, honors <c>X-User-Id</c> for development authentication.
    /// </summary>
    public bool DevAuthEnabled { get; init; }
}