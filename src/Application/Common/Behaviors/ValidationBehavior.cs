using DispatchR.Abstractions.Send;
using FluentValidation;
using FluentValidation.Results;
using System.Reflection;

namespace Desic.Application.Common.Behaviors;

// validates each request with its registered IValidator<TRequest> implementations (FluentValidation) before the handler runs;
// for Result<T> responses a failure is returned as a ValidationError (so handlers can assume a valid request), any other response
// type throws a ValidationException since it can't carry the failure (a programming error: give such requests a Result<T> response)
//
// note: this behavior must stay fully generic over TResponse. DispatchR scans the assemblies for every pipeline behavior and closes
// each one with (TRequest, TResponse); a behavior constrained to Task<Result<TValue>> violates its generic constraints there and makes
// AddDispatchR throw, which breaks all mediator registration
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, Task<TResponse>>
    where TRequest : class, IRequest<TRequest, Task<TResponse>>
{
    // Result<T>(Error) constructor when TResponse is a Result<T>, otherwise null (resolved once per closed type)
    private static readonly ConstructorInfo? ResultFailureConstructor =
        typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>)
            ? typeof(TResponse).GetConstructor([typeof(Error)])
            : null;

    private readonly IValidator<TRequest>[] _validators = [.. validators];

    public required IRequestHandler<TRequest, Task<TResponse>> NextPipeline { get; set; }

    public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken)
    {
        if (_validators.Length > 0)
        {
            var failures = new List<ValidationFailure>();
            var context = new ValidationContext<TRequest>(request);
            foreach (var validator in _validators)
            {
                var validationResult = await validator.ValidateAsync(context, cancellationToken);
                failures.AddRange(validationResult.Errors);
            }
            if (failures.Count > 0)
            {
                if (ResultFailureConstructor is null) throw new ValidationException(failures);
                return (TResponse)ResultFailureConstructor.Invoke([new ValidationError(failures)]);
            }
        }
        return await NextPipeline.Handle(request, cancellationToken);
    }
}
