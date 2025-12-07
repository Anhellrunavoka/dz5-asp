using MyApp.Models;

namespace MyApp.Services;

public class AuditService : IAuditService
{
    private readonly List<AuditRecord> _storage = new();
    private int _id = 1;

    public void Save(AuditRecord record)
    {
        record.Id = _id++;
        _storage.Add(record);

        Console.WriteLine($"[AUDIT] {record.Method} {record.Path} -> {record.StatusCode}");
    }

    public IEnumerable<AuditRecord> GetAll() => _storage;
}

