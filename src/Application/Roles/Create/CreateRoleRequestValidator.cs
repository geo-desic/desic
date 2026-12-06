using FluentValidation;

namespace Desic.Application.Roles.Create;

// runs in the mediator pipeline (ValidationBehavior) before the handler
public class CreateRoleRequestValidator : AbstractValidator<CreateRoleRequest>
{
    public CreateRoleRequestValidator()
    {
        // the property name is cleared so failures are keyed as in the request body (e.g. "Name", not "Model.Name")
        RuleFor(x => x.Model).SetValidator(new CreateRoleValidator()).OverridePropertyName(string.Empty);
    }
}
