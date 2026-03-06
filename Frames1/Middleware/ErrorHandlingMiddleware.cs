using Frames1.Exceptions;
using System.Text.Json;

namespace Frames1.Middleware;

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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        int statusCode;
        string errorCode;
        string message;

        switch (exception)
        {
            case ItemNotFoundException:
                statusCode = StatusCodes.Status404NotFound;
                errorCode = "ITEM_NOT_FOUND";
                message = exception.Message;
                break;
            case ValidationException:
                statusCode = StatusCodes.Status400BadRequest;
                errorCode = "VALIDATION_ERROR";
                message = exception.Message;
                break;
            default:
                statusCode = StatusCodes.Status500InternalServerError;
                errorCode = "INTERNAL_ERROR";
                message = "Произошла непредвиденная ошибка.";
                _logger.LogError(exception, "Необработанное исключение для запроса {RequestId}", context.TraceIdentifier);
                break;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var errorResponse = new
        {
            ErrorCode = errorCode,
            Message = message,
            RequestId = context.TraceIdentifier
        };

        var json = JsonSerializer.Serialize(errorResponse);
        await context.Response.WriteAsync(json);
    }
}