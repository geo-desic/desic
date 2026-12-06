namespace Desic.Api.Common;

// bound from the "Authentication" configuration section
internal sealed class ExternalIdentityOptions
{
    public const string SectionName = "Authentication";

    // the access token claim holding the identity provider's permanent id for the login ("oid" is recommended for Entra, whose "sub" differs per app registration);
    // don't change this once users are registered, otherwise their logins no longer match
    public string SubjectClaimType { get; set; } = "sub";
}
