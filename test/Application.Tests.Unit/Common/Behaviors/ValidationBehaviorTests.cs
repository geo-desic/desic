using AwesomeAssertions;
using Desic.Application.Common;
using Desic.Application.Common.Behaviors;
using DispatchR.Abstractions.Send;
using FluentValidation;
using Moq;

namespace Desic.Application.Tests.Unit.Common.Behaviors;

public class ValidationBehaviorTests
{
    [Fact]
    public async Task Handle_ValidRequest_NextPipelineResultReturned()
    {
        // arrange
        var next = NewNextPipeline<ResultRequest, Result<string>>("handled");
        var behavior = new ValidationBehavior<ResultRequest, Result<string>>([new ResultRequestValidator()]) { NextPipeline = next.Object };

        // act
        var result = await behavior.Handle(new ResultRequest { Name = "name" }, TestContext.Current.CancellationToken);

        // assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("handled");
        next.Verify(x => x.Handle(It.IsAny<ResultRequest>(), It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task Handle_InvalidRequest_ValidationErrorReturnedAndNextPipelineNotCalled()
    {
        // arrange
        var next = NewNextPipeline<ResultRequest, Result<string>>("handled");
        var behavior = new ValidationBehavior<ResultRequest, Result<string>>([new ResultRequestValidator()]) { NextPipeline = next.Object };

        // act
        var result = await behavior.Handle(new ResultRequest { Name = string.Empty }, TestContext.Current.CancellationToken);

        // assert
        result.IsFailure.Should().BeTrue();
        var error = result.Error.Should().BeOfType<ValidationError>().Subject;
        error.Failures.Should().ContainKey(nameof(ResultRequest.Name));
        next.Verify(x => x.Handle(It.IsAny<ResultRequest>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task Handle_MultipleValidatorsWithFailures_AllFailuresReturned()
    {
        // arrange
        var next = NewNextPipeline<ResultRequest, Result<string>>("handled");
        var behavior = new ValidationBehavior<ResultRequest, Result<string>>([new ResultRequestValidator(), new ResultRequestCodeValidator()]) { NextPipeline = next.Object };

        // act
        var result = await behavior.Handle(new ResultRequest { Name = string.Empty, Code = string.Empty }, TestContext.Current.CancellationToken);

        // assert
        var error = result.Error.Should().BeOfType<ValidationError>().Subject;
        error.Failures.Keys.Should().BeEquivalentTo([nameof(ResultRequest.Name), nameof(ResultRequest.Code)]);
        next.Verify(x => x.Handle(It.IsAny<ResultRequest>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task Handle_NoValidators_NextPipelineResultReturned()
    {
        // arrange
        var next = NewNextPipeline<ResultRequest, Result<string>>("handled");
        var behavior = new ValidationBehavior<ResultRequest, Result<string>>([]) { NextPipeline = next.Object };

        // act
        var result = await behavior.Handle(new ResultRequest { Name = string.Empty }, TestContext.Current.CancellationToken);

        // assert
        result.IsSuccess.Should().BeTrue();
        next.Verify(x => x.Handle(It.IsAny<ResultRequest>(), It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task Handle_InvalidRequestWithNonResultResponse_ValidationExceptionThrown()
    {
        // arrange
        var next = NewNextPipeline<NonResultRequest, int>(1);
        var behavior = new ValidationBehavior<NonResultRequest, int>([new NonResultRequestValidator()]) { NextPipeline = next.Object };

        // act
        var act = () => behavior.Handle(new NonResultRequest { Name = string.Empty }, TestContext.Current.CancellationToken);

        // assert
        await act.Should().ThrowAsync<ValidationException>();
        next.Verify(x => x.Handle(It.IsAny<NonResultRequest>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task Handle_ValidRequestWithNonResultResponse_NextPipelineResultReturned()
    {
        // arrange
        var next = NewNextPipeline<NonResultRequest, int>(1);
        var behavior = new ValidationBehavior<NonResultRequest, int>([new NonResultRequestValidator()]) { NextPipeline = next.Object };

        // act
        var result = await behavior.Handle(new NonResultRequest { Name = "name" }, TestContext.Current.CancellationToken);

        // assert
        result.Should().Be(1);
    }

    private static Mock<IRequestHandler<TRequest, Task<TResponse>>> NewNextPipeline<TRequest, TResponse>(TResponse response)
        where TRequest : class, IRequest<TRequest, Task<TResponse>>
    {
        var result = new Mock<IRequestHandler<TRequest, Task<TResponse>>>();
        result.Setup(x => x.Handle(It.IsAny<TRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(response);
        return result;
    }

    public sealed class ResultRequest : IRequest<ResultRequest, Task<Result<string>>>
    {
        public string? Name { get; set; }
        public string? Code { get; set; } = "code";
    }

    public sealed class ResultRequestValidator : AbstractValidator<ResultRequest>
    {
        public ResultRequestValidator() => RuleFor(x => x.Name).NotEmpty();
    }

    public sealed class ResultRequestCodeValidator : AbstractValidator<ResultRequest>
    {
        public ResultRequestCodeValidator() => RuleFor(x => x.Code).NotEmpty();
    }

    public sealed class NonResultRequest : IRequest<NonResultRequest, Task<int>>
    {
        public string? Name { get; set; }
    }

    public sealed class NonResultRequestValidator : AbstractValidator<NonResultRequest>
    {
        public NonResultRequestValidator() => RuleFor(x => x.Name).NotEmpty();
    }
}
