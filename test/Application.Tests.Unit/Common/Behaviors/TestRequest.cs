using DispatchR.Abstractions.Send;

namespace Desic.Application.Tests.Unit.Common.Behaviors;

public sealed class TestRequest : IRequest<TestRequest, Task<TestResponse>>
{
    public string? Message { get; set; }
}
