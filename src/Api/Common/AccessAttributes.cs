using Microsoft.AspNetCore.Authorization;

namespace Desic.Api.Common;

// every endpoint must state who can call it in exactly one of these ways (verified by EndpointAccessTests):
// RequirePermission, AnyRegisteredUser, [Authorize(Policy = AuthenticationExtensions.ValidTokenPolicy)], or AllowAnonymous

// the calling user needs this permission (one of Domain.Authorization.Permissions); when used more than once all of them are needed
// being an AuthorizeAttribute also applies the default policy, i.e. a valid token of a registered and active user
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
internal sealed class RequirePermissionAttribute(string permission) : AuthorizeAttribute, IAuthorizationRequirementData
{
    public string Permission { get; } = permission;

    public IEnumerable<IAuthorizationRequirement> GetRequirements() => [new PermissionRequirement(Permission)];
}

// no permission is needed, so newly registered users can call it as well (and anyone with a valid token can register)
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
internal sealed class AnyRegisteredUserAttribute : AuthorizeAttribute
{
}
