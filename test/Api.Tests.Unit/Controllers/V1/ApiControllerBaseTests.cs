using AwesomeAssertions;
using Desic.Api.Controllers.V1;
using Desic.Application.Common;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Desic.Api.Tests.Unit.Controllers.V1;

public class ApiControllerBaseTests
{
    public class ApiControllerBaseTests001 : ApiControllerBaseTests
    {
        [Fact]
        public void Problem_ConflictError_Status409Conflict()
        {
            // arrange
            var error = new ConflictError("conflict");

            // act
            var result = InvokeProblem(error);

            // assert
            result.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        }
    }

    public class ApiControllerBaseTests002 : ApiControllerBaseTests
    {
        [Fact]
        public void Problem_NotFoundError_Status404NotFound()
        {
            // arrange
            var error = new NotFoundError("not found");

            // act
            var result = InvokeProblem(error);

            // assert
            result.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        }
    }

    public class ApiControllerBaseTests003 : ApiControllerBaseTests
    {
        [Fact]
        public void Problem_GenericError_Status400BadRequest()
        {
            // arrange
            var error = new Error("bad request");

            // act
            var result = InvokeProblem(error);

            // assert
            result.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        }
    }

    public class ApiControllerBaseTests004 : ApiControllerBaseTests
    {
        [Fact]
        public void Problem_ValidationError_Status400WithValidationProblemDetails()
        {
            // arrange
            var error = new ValidationError([new ValidationFailure("Property", "message")]);

            // act
            var result = InvokeProblem(error);

            // assert
            result.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            result.Value.Should().BeOfType<ValidationProblemDetails>();
        }
    }

    private static ObjectResult InvokeProblem(Error error) => (ObjectResult)new TestApiController().InvokeBaseProblem(error);

    // exposes the protected Problem(Error) mapping so it can be exercised directly
    private sealed class TestApiController : ApiControllerBase
    {
        public ActionResult InvokeBaseProblem(Error error) => Problem(error);
    }
}
