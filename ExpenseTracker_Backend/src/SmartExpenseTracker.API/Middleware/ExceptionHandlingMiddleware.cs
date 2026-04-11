using System.Net;
using System.Text.Json;
using SmartExpenseTracker.Application.Common.Exceptions;
using SmartExpenseTracker.Domain.Common;
using ValidationException = SmartExpenseTracker.Application.Common.Exceptions.ValidationException;

namespace SmartExpenseTracker.API.Middleware;

public class ExceptionHandlingMiddleware
{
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var response = ex switch
        {
            NotFoundException notFound =>
                (StatusCode: HttpStatusCode.NotFound,
                 Response: ApiResponse<object>.Fail(notFound.Message)),

            ValidationException validation =>
                (StatusCode: HttpStatusCode.BadRequest,
                 Response: ApiResponse<object>.Fail(validation.Errors)),

            UnauthorizedAccessException =>
                (StatusCode: HttpStatusCode.Unauthorized,
                 Response: ApiResponse<object>.Fail("Unauthorized access.")),

            _ =>
                (StatusCode: HttpStatusCode.InternalServerError,
                 Response: ApiResponse<object>.Fail("An unexpected error occurred."))
        };

        context.Response.StatusCode = (int)response.StatusCode;

        var json = JsonSerializer.Serialize(response.Response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
