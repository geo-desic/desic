using Desic.Domain.UserIdentities;
using FluentValidation;

namespace Desic.Application.Users.Register;

// runs in the mediator pipeline (ValidationBehavior) before the handler
public class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        RuleFor(x => x.Identity.Issuer).NotEmpty().MaximumLength(UserIdentity.MaxLengthIssuer);
        RuleFor(x => x.Identity.Subject).NotEmpty().MaximumLength(UserIdentity.MaxLengthSubject);
        // the property name is cleared so failures are keyed as in the request body (e.g. "Username", not "Model.Username")
        RuleFor(x => x.Model).SetValidator(new RegisterUserValidator()).OverridePropertyName(string.Empty);
    }
}
