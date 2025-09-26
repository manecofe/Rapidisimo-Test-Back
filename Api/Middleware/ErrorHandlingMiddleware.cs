using System.Net;
using System.Text.Json;
using AcademicRegistry.Domain.Exceptions;

namespace AcademicRegistry.Api.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException dex)
        {
            await HandleDomainException(context, dex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error");
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            var payload = new { error = new { code = "INTERNAL", message = "Error interno del servidor" } };
            await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
    }

    private async Task HandleDomainException(HttpContext context, DomainException dex)
    {
        var (status, code) = dex switch
        {
            ValidationException => (HttpStatusCode.BadRequest, "VALIDATION"),
            NotFoundException => (HttpStatusCode.NotFound, "NOT_FOUND"),
            ConflictException => (HttpStatusCode.Conflict, "CONFLICT"),
            _ => (HttpStatusCode.InternalServerError, "INTERNAL")
        };
        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/json";
        IEnumerable<string>? details = (dex as ValidationException)?.Errors;
        var payload = new { error = new { code, message = dex.Message, details } };
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}

public static class ErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder app)
        => app.UseMiddleware<ErrorHandlingMiddleware>();
}
