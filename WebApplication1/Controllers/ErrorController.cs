using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrvosApi.Exceptions;

namespace OrvosApi.Controllers;

[ApiController]
public class ErrorController : ControllerBase
{
    [Route("/error")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult HandleError()
    {
        var exception = HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error;

        return exception switch
        {
            EntityNotFoundException => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Nem található",
                detail: exception.Message),

            BusinessRuleException => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Üzleti szabály megsértése",
                detail: exception.Message),

            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Szerverhiba",
                detail: exception?.Message)
        };
    }
}