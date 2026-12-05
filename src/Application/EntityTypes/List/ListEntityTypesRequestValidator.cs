using Desic.Application.Common.Validators;
using FluentValidation;

namespace Desic.Application.EntityTypes.List;

// runs in the mediator pipeline (ValidationBehavior) before the handler
public class ListEntityTypesRequestValidator : AbstractValidator<ListEntityTypesRequest>
{
    public ListEntityTypesRequestValidator()
    {
        // the property name is cleared so failures are keyed as before (e.g. "OrderBy", not "OrderingMethod.OrderBy")
        RuleFor(x => x.OrderingMethod).SetValidator(new OrderingMethodValidator()).OverridePropertyName(string.Empty);
    }
}
