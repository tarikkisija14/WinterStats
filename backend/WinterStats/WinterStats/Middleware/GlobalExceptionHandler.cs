using Microsoft.AspNetCore.Diagnostics;
using WinterStats.Model.Exceptions;

namespace WinterStats.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception exception, CancellationToken ct)
    {
        if (exception is AppException appEx)
        {
            ctx.Response.StatusCode = appEx.StatusCode;
            await ctx.Response.WriteAsJsonAsync(new { message = appEx.Message }, ct);
            return true;
        }

        _logger.LogError(exception, "Unhandled exception");
        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await ctx.Response.WriteAsJsonAsync(new { message = "An unexpected error occurred." }, ct);
        return true;
    }
}
