using FluentValidation;

namespace Desic.Application.Users.Create;

public class CreateUserValidator : AbstractValidator<CreateUser>
{
    public CreateUserValidator()
    {
        RuleFor(u => u.Username).ValidUsername();
    }
}
