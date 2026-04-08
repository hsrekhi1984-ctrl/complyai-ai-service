using System.Net;
using System.Text.Json;
using complyai_ai_service.Exceptions;

namespace complyai_ai_service.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception for request {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteResponseAsync(context, exception);
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, Exception exception)
    {
        var statusCode = exception switch
        {
            ExternalServiceException => HttpStatusCode.BadGateway,
            InvalidOperationException => HttpStatusCode.BadRequest,
            _ => HttpStatusCode.InternalServerError
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var payload = JsonSerializer.Serialize(new
        {
            error = exception.Message,
            traceId = context.TraceIdentifier
        });

        await context.Response.WriteAsync(payload);
    }
}
