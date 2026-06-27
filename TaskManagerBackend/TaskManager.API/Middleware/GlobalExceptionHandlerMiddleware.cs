using System.Net;
using System.Text.Json;
using TaskManager.Application.Common.Exceptions;

namespace TaskManager.API.Middleware;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception occurred.");
            await HandleExceptionAsync(context, exception);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

        var response = new ErrorResponse();

        switch (exception)
        {
            case GlobalValidationException validationException:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response.Status = StatusCodes.Status400BadRequest;
                response.Title = "Validation Error";
                response.Detail = exception.Message;
                if (validationException.Errors != null)
                {
                    response.Errors = validationException.Errors
                        .ToDictionary(x => x.Key, x => (object)x.Value);
                }
                break;

            case NotFoundException notFoundException:
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                response.Status = StatusCodes.Status404NotFound;
                response.Title = "Not Found";
                response.Detail = notFoundException.Message;
                break;

            case UnauthorizedException unauthorizedException:
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                response.Status = StatusCodes.Status403Forbidden;
                response.Title = "Forbidden";
                response.Detail = unauthorizedException.Message;
                break;

            default:
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Status = StatusCodes.Status500InternalServerError;
                response.Title = "Internal Server Error";
                response.Detail = "An unexpected error occurred.";
                break;
        }

        return context.Response.WriteAsJsonAsync(response);
    }
}

public class ErrorResponse
{
    public int Status { get; set; }
    public string Title { get; set; } = null!;
    public string Detail { get; set; } = null!;
    public Dictionary<string, object>? Errors { get; set; }
}