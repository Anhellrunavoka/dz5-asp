namespace MyApp.Models;

public class AuditRecord
{
    public int Id { get; set; }
    public string Path { get; set; }
    public string Method { get; set; }
    public string User { get; set; } = "Anonymous";
    public DateTime Timestamp { get; set; }
    public int StatusCode { get; set; }
    public long DurationMs { get; set; }
}

