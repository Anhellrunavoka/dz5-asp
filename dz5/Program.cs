using MyApp.Middleware;
using MyApp.Services;

var builder = WebApplication.CreateBuilder(args);

// ===== Register services =====
builder.Services.AddSingleton<IAuditService, AuditService>();
builder.Services.AddSingleton<IRequestFilter, AdminRequestFilter>();

var app = builder.Build();

// ===== Register middleware =====
app.UseMiddleware<RequestAuditMiddleware>();

// ===== Demo endpoints =====
app.MapGet("/", () => "Hello world");

app.MapGet("/admin/data", () => "Admin data");

app.MapGet("/audit", (IAuditService audit) =>
{
    return audit.GetAll();
});

app.Run();
