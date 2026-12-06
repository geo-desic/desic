namespace Desic.Application.Users.Register;

// what callers may choose when registering themselves; kept separate from CreateUser so properties added there later (e.g. permissions) can't be self-assigned
public sealed record RegisterUser
{
    public required string Username { get; init; }
}
