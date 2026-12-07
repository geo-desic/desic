using FluentValidation;

namespace Desic.Application.Users.Update;

// runs in the mediator pipeline (ValidationBehavior) before the handler
public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        // the property name is cleared so failures are keyed as in the request body (e.g. "Username", not "Model.Username")
        RuleFor(x => x.Model).SetValidator(new UpdateUserValidator()).OverridePropertyName(string.Empty);
    }
}
