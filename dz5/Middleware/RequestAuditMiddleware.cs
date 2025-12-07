using System.Diagnostics;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Middleware;

public class RequestAuditMiddleware
{
    private readonly RequestDelegate _next;

    public RequestAuditMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IAuditService auditService,
        IRequestFilter filter)
    {
        var sw = Stopwatch.StartNew();

        // Перед выполнением запроса
        await _next(context);

        sw.Stop();

        if (!filter.ShouldAudit(context))
            return;

        var record = new AuditRecord
        {
            Path = context.Request.Path,
            Method = context.Request.Method,
            Timestamp = DateTime.UtcNow,
            StatusCode = context.Response.StatusCode,
            DurationMs = sw.ElapsedMilliseconds,
            User = context.User.Identity?.Name ?? "Anonymous"
        };

        auditService.Save(record);
    }
}
