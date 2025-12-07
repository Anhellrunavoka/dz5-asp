using MyApp.Models;

namespace MyApp.Services;

public interface IAuditService
{
    void Save(AuditRecord record);
    IEnumerable<AuditRecord> GetAll();
}

