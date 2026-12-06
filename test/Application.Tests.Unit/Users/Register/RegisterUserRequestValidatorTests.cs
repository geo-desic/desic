using Desic.Application.Users;
using Desic.Application.Users.Register;
using FluentValidation.TestHelper;

namespace Desic.Application.Tests.Unit.Users.Register;

public class RegisterUserRequestValidatorTests
{
    private readonly RegisterUserRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_NoValidationErrors() => _validator.TestValidate(NewRequest()).ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Validate_InvalidUsername_ValidationErrorKeyedByModelPropertyName()
        => _validator.TestValidate(NewRequest(username: "invalid username")).ShouldHaveValidationErrorFor(nameof(RegisterUser.Username)); // contains space character

    [Theory]
    [InlineData(0)]
    [InlineData(256)]
    public void Validate_InvalidIssuerOrSubjectLength_ValidationErrors(int length)
    {
        // arrange
        var value = new string('a', length);

        // act
        var result = _validator.TestValidate(NewRequest(issuer: value, subject: value));

        // assert
        result.ShouldHaveValidationErrorFor(x => x.Identity.Issuer);
        result.ShouldHaveValidationErrorFor(x => x.Identity.Subject);
    }

    private static RegisterUserRequest NewRequest(string username = "username.01", string issuer = "issuer", string subject = "subject")
        => new() { Identity = new ExternalIdentity(Issuer: issuer, Subject: subject), Model = new RegisterUser { Username = username } };
}
