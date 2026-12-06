using DispatchR.Abstractions.Send;

namespace Desic.Application.Tests.Unit.Common.Behaviors;

public sealed class TestRequestHandler : IRequestHandler<TestRequest, Task<TestResponse>>
{
    public Task<TestResponse> Handle(TestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new TestResponse { Message = request.Message + " Response" });
    }
}
