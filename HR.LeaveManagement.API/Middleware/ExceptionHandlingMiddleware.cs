using HR.LeaveManagement.Application.Exceptions;
using System.Text.Json;

namespace HR.LeaveManagement.API.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private sealed record ErrorDetails(int StatusCode, string Title, IReadOnlyCollection<string> Errors);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(exception, "Unhandled exception for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            await WriteErrorResponseAsync(context, exception);
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, Exception exception)
    {
        var errorDetails = exception switch
        {
            ValidationException validationException => new ErrorDetails(
                StatusCodes.Status400BadRequest, "Validation failed", validationException.Errors),
            BadRequestException badRequestException => new ErrorDetails(
                StatusCodes.Status400BadRequest, "Bad request", new[] { badRequestException.Message }),
            NotFoundException notFoundException => new ErrorDetails(
                StatusCodes.Status404NotFound, "Resource not found", new[] { notFoundException.Message }),
            _ => new ErrorDetails(
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred",
                Array.Empty<string>())
        };

        context.Response.StatusCode = errorDetails.StatusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            title = errorDetails.Title,
            status = errorDetails.StatusCode,
            errors = errorDetails.Errors
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
