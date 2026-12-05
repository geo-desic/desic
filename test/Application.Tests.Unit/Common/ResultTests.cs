using AwesomeAssertions;
using Desic.Application.Common;

namespace Desic.Application.Tests.Unit.Common;

public class ResultTests
{
    [Fact]
    public void NewResult_WithNullValue_IsNullAndValueIsNull()
    {
        // act
        var result = new Result<TestModel>();

        // assert
        result.Value.Should().BeNull();
        result.Error.Should().BeNull();
        result.IsNull.Should().BeTrue();
        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeFalse();
    }

    [Fact]
    public void NewResult_WithNonNullValue_IsSuccessAndValueIsExpected()
    {
        // arrange
        var expectedValue = new TestModel();

        // act
        var result = new Result<TestModel>(expectedValue);

        // assert
        result.Value.Should().Be(expectedValue);
        result.Error.Should().BeNull();
        result.IsNull.Should().BeFalse();
        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
    }

    [Fact]
    public void NewResult_WithError_IsFailureAndErrorIsExpected()
    {
        // arrange
        var error = new Error(string.Empty);

        // act
        var result = new Result<TestModel>(error);

        // assert
        result.Value.Should().BeNull();
        result.Error.Should().Be(error);
        result.IsNull.Should().BeFalse();
        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Match_WithNullValueAndNoOnNullFunctionProvided_ThrowsExpectedException()
    {
        // arrange
        var result = new Result<TestModel>();
        var match = () => result.Match(onSuccess: x => true, onFailure: e => false);

        // act/assert
        match.Should().Throw<InvalidOperationException>().WithMessage(Result<TestModel>.ExceptionMessageNullResultWithoutOnNullFunction);
    }

    [Fact]
    public void Match_WithNullValueAndOnNullFunctionProvided_OnNullFunctionResultReturned()
    {
        // arrange
        var result = new Result<TestModel>();

        // act
        var matchResult = result.Match(onSuccess: x => false, onFailure: e => false, onNull: () => true); // only onNull function returns true

        // assert
        matchResult.Should().BeTrue();
    }

    [Fact]
    public void Match_WithNonNullValue_OnSuccessFunctionResultReturned()
    {
        // arrange
        var result = new Result<TestModel>(new TestModel());

        // act
        var matchResult = result.Match(onSuccess: x => true, onFailure: e => false, onNull: () => false); // only onSuccess function returns true

        // assert
        matchResult.Should().BeTrue();
    }

    [Fact]
    public void Match_WithError_OnFailureFunctionResultReturned()
    {
        // arrange
        var result = new Result<TestModel>(new Error(string.Empty));

        // act
        var matchResult = result.Match(onSuccess: x => false, onFailure: e => true, onNull: () => false); // only onFailure function returns true

        // assert
        matchResult.Should().BeTrue();
    }

    private class TestModel { }
}
