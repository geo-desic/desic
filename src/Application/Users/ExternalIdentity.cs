namespace Desic.Application.Users;

// a login at an external identity provider, taken from a validated access token (see the UserIdentity entity)
public sealed record ExternalIdentity(string Issuer, string Subject);
