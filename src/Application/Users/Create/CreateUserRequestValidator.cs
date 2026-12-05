using FluentValidation;

namespace Desic.Application.Users.Create;

// runs in the mediator pipeline (ValidationBehavior) before the handler
public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        // the property name is cleared so failures are keyed as in the request body (e.g. "Username", not "Model.Username")
        RuleFor(x => x.Model).SetValidator(new CreateUserValidator()).OverridePropertyName(string.Empty);
    }
}
