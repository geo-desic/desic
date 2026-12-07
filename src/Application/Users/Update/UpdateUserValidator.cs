using FluentValidation;

namespace Desic.Application.Users.Update;

public class UpdateUserValidator : AbstractValidator<UpdateUser>
{
    public UpdateUserValidator()
    {
        RuleFor(u => u.Username).ValidUsername();
    }
}
