namespace TriggerDM.API.Middleware;

using System.Net;
using System.Text.Json;
using TriggerDM.Core.Exceptions;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            success = false,
            message = exception.Message,
            errors = (Dictionary<string, string[]>?)null
        };

        var statusCode = HttpStatusCode.InternalServerError;

        switch (exception)
        {
            case NotFoundException notFoundEx:
                statusCode = HttpStatusCode.NotFound;
                break;
            case UnauthorizedException unauthorizedEx:
                statusCode = HttpStatusCode.Unauthorized;
                break;
            case ForbiddenException forbiddenEx:
                statusCode = HttpStatusCode.Forbidden;
                break;
            case ValidationException validationEx:
                statusCode = HttpStatusCode.BadRequest;
                response = new
                {
                    success = false,
                    message = validationEx.Message,
                    errors = validationEx.Errors
                };
                break;
            case ConflictException conflictEx:
                statusCode = HttpStatusCode.Conflict;
                break;
        }

        context.Response.StatusCode = (int)statusCode;
        return context.Response.WriteAsJsonAsync(response);
    }
}
