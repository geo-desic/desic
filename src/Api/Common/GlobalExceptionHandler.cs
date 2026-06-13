using Desic.Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Desic.Api.Common;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment environment, IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly IHostEnvironment _environment = environment ?? throw new ArgumentNullException(nameof(environment));
    private readonly IProblemDetailsService _problemDetailsService = problemDetailsService ?? throw new ArgumentNullException(nameof(problemDetailsService));

    internal const string ExtensionExceptionTypeKey = "exceptionType";
    internal const string ExtensionTraceIdKey = "traceId";
    internal const string GenericDetail = "An unexpected error occurred while processing the request.";

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(LogEvents.UnhandledException, exception, "Unhandled exception processing {RequestMethod} {RequestPath}", httpContext.Request.Method, httpContext.Request.Path);

        var isDevelopment = _environment.IsDevelopment();

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred.",
            Detail = isDevelopment ? exception.Message : GenericDetail,
        };

        problemDetails.Extensions[ExtensionTraceIdKey] = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        if (isDevelopment)
        {
            problemDetails.Extensions[ExtensionExceptionTypeKey] = exception.GetType().FullName;
        }

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails,
        });
    }
}
