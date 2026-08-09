using Dapper;

namespace PPMai.Service.Data;

public class PpmRepository(IDbConnectionFactory db)
{
    public Task<IEnumerable<PpmTemplate>> TemplatesForTenantAsync(Guid tenantId) =>
        db.Open().QueryAsync<PpmTemplate>(
            "SELECT t.Id, t.Name, t.Standard, t.UpdatedAt FROM PpmTemplates t WHERE t.TenantId = @tenantId AND t.IsDeleted = 0 ORDER BY t.Name",
            new { tenantId });
}
