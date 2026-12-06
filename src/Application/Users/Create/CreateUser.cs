namespace Desic.Application.Users.Create;

public sealed record CreateUser
{
    // validated by CreateUserValidator (FluentValidation); "required" also makes the property mandatory in the request body json
    public required string Username { get; init; }
}
