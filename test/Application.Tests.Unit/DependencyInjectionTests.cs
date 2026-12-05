using AwesomeAssertions;
using Desic.Application.Common;
using Desic.Application.Common.Interfaces;
using Desic.Application.EntityTypes.List;
using Desic.Application.Users.Create;
using DispatchR;
using DispatchR.Abstractions.Send;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Desic.Application.Tests.Unit;

public class DependencyInjectionTests
{
    [Fact]
    public void AddApplication_ToServiceCollection_RegistersExpectedServices()
    {
        // arrange
        var serviceCollection = NewServiceCollection();

        // act
        serviceCollection.AddApplication();

        // assert
        // at least one validator is registered (FluentAssertions)
        serviceCollection.SingleOrDefault(d => d.ServiceType == typeof(IValidator<CreateUser>)).Should().NotBeNull();
        serviceCollection.SingleOrDefault(d => d.ServiceType == typeof(IValidator<CreateUserRequest>)).Should().NotBeNull();
        // at least one request handler is registered
        serviceCollection.SingleOrDefault(d => d.ServiceType == typeof(IRequestHandler<ListEntityTypesRequest, Task<Result<ListEntityTypesResult>>>)).Should().NotBeNull();
    }

    [Fact]
    public async Task AddApplication_InvalidRequestSent_ValidationErrorReturnedByPipelineWithoutHandlingRequest()
    {
        // arrange
        var serviceCollection = NewServiceCollection();
        serviceCollection.AddLogging();
        var dbContext = new Mock<IApplicationDbContext>(MockBehavior.Strict); // any use by the handler would throw
        serviceCollection.AddScoped(_ => dbContext.Object);
        serviceCollection.AddApplication();
        await using var serviceProvider = serviceCollection.BuildServiceProvider();
        await using var scope = serviceProvider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var request = new CreateUserRequest { Model = new CreateUser { Username = "invalid username" } }; // contains space character

        // act
        var result = await mediator.Send(request, TestContext.Current.CancellationToken);

        // assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationError>().Which.Failures.Should().ContainKey(nameof(CreateUser.Username));
        dbContext.VerifyNoOtherCalls();
    }

    private static IServiceCollection NewServiceCollection()
    {
        return new ServiceCollection();
    }
}
