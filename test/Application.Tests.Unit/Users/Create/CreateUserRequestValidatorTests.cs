using Desic.Application.Users.Create;
using FluentValidation.TestHelper;

namespace Desic.Application.Tests.Unit.Users.Create;

public class CreateUserRequestValidatorTests
{
    private readonly CreateUserRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidModel_NoValidationErrors()
    {
        // arrange
        var request = new CreateUserRequest { Model = new CreateUser { Username = "username.01" } };

        // act
        var result = _validator.TestValidate(request);

        // assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_InvalidUsername_ValidationErrorKeyedByModelPropertyName()
    {
        // arrange
        var request = new CreateUserRequest { Model = new CreateUser { Username = "invalid username" } }; // contains space character

        // act
        var result = _validator.TestValidate(request);

        // assert
        // keyed as in the request body (not "Model.Username")
        result.ShouldHaveValidationErrorFor(nameof(CreateUser.Username));
    }
}
