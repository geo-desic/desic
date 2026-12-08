using Microsoft.AspNetCore.Mvc;

namespace Desic.Api.Tests.Functional.TestSupport;

// test-only controller that deliberately throws for testing the global exception handler end to end
// it is registered into the test host via AddApplicationPart (see GlobalExceptionHandlerFunctionalTests) which importanly means it is not included in the src Api project (and should never be added to it)
[ApiController]
[Route("test/exception")]
public class TestExceptionController : ControllerBase
{
    [HttpGet]
#pragma warning disable CA1822 // actions can't be static
    public IActionResult Throw() => throw new InvalidOperationException("Intentional exception thrown to test the global exception handler.");
#pragma warning restore CA1822
}
