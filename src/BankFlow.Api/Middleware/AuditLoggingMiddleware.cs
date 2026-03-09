using BankFlow.Application.Abstractions;

namespace BankFlow.Api.Middleware;

public sealed class AuditLoggingMiddleware
{
    private static readonly HashSet<string> MutatingMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        HttpMethods.Post,
        HttpMethods.Put,
        HttpMethods.Patch,
        HttpMethods.Delete
    };

    private readonly RequestDelegate _next;

    public AuditLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAuditLogService auditLogService)
    {
        await _next(context);

        if (!MutatingMethods.Contains(context.Request.Method))
        {
            return;
        }

        var username = context.User.Identity?.Name ?? "anonymous";
        var action = $"{context.Request.Method}:{context.Request.Path}";
        var statusCode = context.Response.StatusCode;

        await auditLogService.LogAsync(
            action,
            context.Request.Method,
            context.Request.Path.Value ?? string.Empty,
            username,
            statusCode,
            null,
            context.RequestAborted);
    }
}
