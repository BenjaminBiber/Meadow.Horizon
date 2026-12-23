using Meadow.Horizon.Data;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Meadow.Horizon.Api;

/// <summary>Macht aus erwartbaren Fehlern eine Antwort, mit der der Aufrufer etwas anfangen kann.</summary>
internal sealed class HorizonExceptionHandler(
    IProblemDetailsService problems, ILogger<HorizonExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var (code, detail) = exception switch
        {
            InvalidRequestException => (StatusCodes.Status400BadRequest, exception.Message),
            HorizonUnavailableException => (StatusCodes.Status503ServiceUnavailable, exception.Message),
            // Der Aufrufer hat aufgelegt - die Antwort liest niemand mehr.
            OperationCanceledException when context.RequestAborted.IsCancellationRequested => (499, "Abgebrochen."),
            _ => (StatusCodes.Status500InternalServerError, "Unerwarteter Fehler, Näheres steht im Protokoll."),
        };

        // Ab .NET 10 protokolliert ASP.NET behandelte Ausnahmen nicht mehr selbst.
        if (code == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Fehler bei {Path}", context.Request.Path);
        }
        else if (code == StatusCodes.Status503ServiceUnavailable)
        {
            logger.LogWarning("{Message}", exception.Message);
        }

        context.Response.StatusCode = code;
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = { Status = code, Detail = detail },
        });
    }
}
