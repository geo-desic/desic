namespace Desic.Application.Users.Create;

public class CreateUser
{
    // validated by CreateUserValidator (FluentValidation); "required" also makes the property mandatory in the request body json
    public required string Username { get; set; }
}
