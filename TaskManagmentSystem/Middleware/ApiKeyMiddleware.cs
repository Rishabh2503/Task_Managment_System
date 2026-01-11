using TaskManagmentSystem.Constants;
using TaskManagmentSystem.Models.DTOs;

namespace TaskManagmentSystem.Middleware;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/swagger") || 
            context.Request.Path.StartsWithSegments("/api-docs"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(AppConstants.ApiKeyHeaderName, out var extractedApiKey))
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new ErrorResponse
            {
                Message = ErrorMessages.InvalidApiKey
            });
            return;
        }

        if (!AppConstants.DefaultApiKey.Equals(extractedApiKey))
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new ErrorResponse
            {
                Message = ErrorMessages.InvalidApiKey
            });
            return;
        }

        await _next(context);
    }
}
