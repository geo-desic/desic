using Desic.Application.Users.Current;
using Desic.Application.Users.Update;
using FluentValidation.TestHelper;

namespace Desic.Application.Tests.Unit.Users.Update;

public class UpdateUserRequestValidatorTests
{
    private readonly UpdateUserRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidModel_NoValidationErrors() => _validator.TestValidate(NewRequest("username.01")).ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Validate_InvalidUsername_ValidationErrorKeyedByModelPropertyName()
    {
        // act
        var result = _validator.TestValidate(NewRequest("invalid username")); // contains space character

        // assert
        // keyed as in the request body (not "Model.Username")
        result.ShouldHaveValidationErrorFor(nameof(UpdateUser.Username));
    }

    private static UpdateUserRequest NewRequest(string username) => new()
    {
        CurrentUser = new CurrentUser(Id: Guid.CreateVersion7(), Username: "current", Permissions: new HashSet<string>()),
        Id = Guid.CreateVersion7(),
        Model = new UpdateUser { Username = username },
        Version = Guid.CreateVersion7(),
    };
}
