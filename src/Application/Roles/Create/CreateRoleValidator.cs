using Desic.Domain.Roles;
using FluentValidation;

namespace Desic.Application.Roles.Create;

public class CreateRoleValidator : AbstractValidator<CreateRole>
{
    public CreateRoleValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Role.MaxLengthName)
            .Must(x => x == null || x == x.Trim()).WithMessage("'{PropertyName}' must not start or end with whitespace."); // would look the same as another role
    }
}
