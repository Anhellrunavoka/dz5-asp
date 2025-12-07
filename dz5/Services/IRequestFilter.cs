namespace MyApp.Services;

public interface IRequestFilter
{
    bool ShouldAudit(HttpContext context);
}
