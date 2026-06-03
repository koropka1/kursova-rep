using System.Net;
using System.Text.Json;
using AutoSchedule.Api.Application.Common;

namespace AutoSchedule.Api.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            var statusCode = ex is AppException appException ? appException.StatusCode : (int)HttpStatusCode.InternalServerError;
            _logger.LogError(ex, "Unhandled error while processing {Path}", context.Request.Path);

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                message = ex.Message,
                statusCode
            }));
        }
    }
}
