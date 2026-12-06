using Desic.Domain.Common.Entities;
using Desic.Domain.Common.Interfaces;
using Desic.Domain.EntityTypes;

namespace Desic.Domain.UserIdentities;

// links a login at an external identity provider to a user; a user can have more than one, but each (issuer, subject) pair belongs to a single user
// both values come from a validated token and are compared exactly (case-sensitive); never link by email or name since those can change or be unverified
public class UserIdentity : CreatableEntity, IStaticEntityType
{
    public static SystemEntityType ClassEntityType => SystemEntityTypes.UserIdentity;
    public override SystemEntityType SystemEntityType => ClassEntityType;

    public required string Issuer { get; set; } // the identity provider ("iss" claim)
    public required string Subject { get; set; } // the provider's permanent id for the login (usually the "sub" claim)
    public Guid UserId { get; set; }

    public const int MaxLengthIssuer = 255;
    public const int MaxLengthSubject = 255; // maximum length of "sub" per the OpenID Connect specification
}
