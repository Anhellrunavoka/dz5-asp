namespace MyApp.Services;

public class AdminRequestFilter : IRequestFilter
{
    public bool ShouldAudit(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower();

        // Логируем только административные запросы
        if (path != null && path.StartsWith("/admin"))
            return true;

        // Логируем если специальный заголовок
        if (context.Request.Headers.TryGetValue("X-Audit", out var value)
            && value == "true")
            return true;

        return false;
    }
}
