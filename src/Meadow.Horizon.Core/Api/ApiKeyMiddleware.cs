using System.Security.Cryptography;
using System.Text;
using Meadow.Horizon.Hosting;
using Microsoft.AspNetCore.Http;

namespace Meadow.Horizon.Api;

/// <summary>
/// Laesst ohne gueltigen Schluessel nur /api/health durch. Sitzt vor dem Routing, damit
/// ein neuer Endpunkt nie versehentlich offen steht.
/// </summary>
internal sealed class ApiKeyMiddleware(RequestDelegate next, string apiKey, ServerStatus status)
{
    public const string HealthPath = "/api/health";

    private readonly byte[] _expected = SHA256.HashData(Encoding.UTF8.GetBytes(apiKey));

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.Equals(HealthPath, StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        if (!IsValid(ReadKey(context.Request)))
        {
            context.Response.Headers.WWWAuthenticate = "Bearer";
            await Results.Problem(
                "Der API-Schlüssel fehlt oder ist falsch.", statusCode: StatusCodes.Status401Unauthorized)
                .ExecuteAsync(context);
            return;
        }

        status.RequestReceived(context.Connection.RemoteIpAddress?.MapToIPv4().ToString());
        await next(context);
    }

    private static string? ReadKey(HttpRequest request)
    {
        const string bearer = "Bearer ";
        var authorization = request.Headers.Authorization.ToString();
        return authorization.StartsWith(bearer, StringComparison.OrdinalIgnoreCase)
            ? authorization[bearer.Length..].Trim()
            : request.Headers["X-Api-Key"].ToString();
    }

    // Verglichen werden die Hashes: gleich lang, und die Dauer verraet nichts ueber den Schluessel.
    private bool IsValid(string? key) =>
        !string.IsNullOrEmpty(key) &&
        CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(key)), _expected);
}
