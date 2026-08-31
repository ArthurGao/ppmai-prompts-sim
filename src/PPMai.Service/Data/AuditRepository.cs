using Dapper;

namespace PPMai.Service.Data;

public class AuditRepository(IDbConnectionFactory db)
{
    public Task RecordAsync(Guid tenantId, string promptId, string version) =>
        db.Open().ExecuteAsync(
            "INSERT INTO PromptAudit (TenantId, PromptId, Version, UsedAt) VALUES (@tenantId, @promptId, @version, SYSUTCDATETIME())",
            new { tenantId, promptId, version });
}
