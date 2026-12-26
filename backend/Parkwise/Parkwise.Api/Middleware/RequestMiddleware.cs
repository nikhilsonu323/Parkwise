using System.Security.Claims;
using Parkwise.Api.Authorization;

namespace Parkwise.Api.Middleware;

public sealed class RequestContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IRequestContext requestContext)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var rawId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(rawId, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid user identifier in token.");
            }

            var employeeCode = context.User.FindFirstValue("employee_code") ?? string.Empty;
            var privileges = context.User.FindAll("privilege")
                .Select(c => c.Value)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            ((RequestContext)requestContext).Initialize(userId, employeeCode, privileges);
        }

        await next(context);
    }
}

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (UnauthorizedAccessException ex)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { message = "An unexpected error occurred." });
        }
    }
}
