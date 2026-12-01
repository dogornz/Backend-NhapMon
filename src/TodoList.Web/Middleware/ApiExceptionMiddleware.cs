using System.Text.Json;
using TodoList.SharedKernel.Errors;

namespace TodoList.Web.Middleware;

public sealed class ApiExceptionMiddleware(
    RequestDelegate next,
    ILogger<ApiExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException exception)
        {
            context.Response.StatusCode = exception.StatusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(
                new ApiErrorResponse(exception.Code, exception.Message, exception.Errors),
                JsonOptions));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled error while processing {Method} {Path}", context.Request.Method, context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(
                new ApiErrorResponse("INTERNAL_SERVER_ERROR", "Đã xảy ra lỗi hệ thống."),
                JsonOptions));
        }
    }

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
}
