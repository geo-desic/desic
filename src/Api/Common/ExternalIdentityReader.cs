using Desic.Application.Users;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace Desic.Api.Common;

public interface IExternalIdentityReader
{
    // null when the access token doesn't identify a login (the subject claim is missing)
    ExternalIdentity? Read(ClaimsPrincipal principal);
}

internal sealed class ExternalIdentityReader(IOptions<ExternalIdentityOptions> options) : IExternalIdentityReader
{
    private const string IssuerClaimType = "iss";

    private readonly ExternalIdentityOptions _options = options.Value;

    public ExternalIdentity? Read(ClaimsPrincipal principal)
    {
        var issuer = principal.FindFirstValue(IssuerClaimType);
        var subject = principal.FindFirstValue(_options.SubjectClaimType);
        return string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(subject) ? null : new ExternalIdentity(Issuer: issuer, Subject: subject);
    }
}
