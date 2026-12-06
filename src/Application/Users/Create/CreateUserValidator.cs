using Desic.Domain.Users;
using FluentValidation;

namespace Desic.Application.Users.Create;

public class CreateUserValidator : AbstractValidator<CreateUser>
{
    public CreateUserValidator()
    {
        RuleFor(u => u.Username)
            .NotEmpty()
            .Length(User.MinLengthUsername, User.MaxLengthUsername)
            .Matches(User.RegexUsername);
    }
}
