namespace Desic.Application.Users.Update;

// replaces all of these values; being disabled or deleted is deliberately not one of them, since that has its own rules
public sealed record UpdateUser
{
    public required string Username { get; init; }
}
