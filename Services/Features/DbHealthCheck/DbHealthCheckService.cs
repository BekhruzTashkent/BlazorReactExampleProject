public class DbHealthCheckService(IServiceProvider services) : DbServiceBase<AppDbContext>(services), IDbHealthCheckService
{
    public virtual async Task<bool> AppDbCheck(CancellationToken cancellationToken = default)
    {
        using var db = await DbHub.CreateDbContext(cancellationToken);
        return await db.Database.CanConnectAsync();
    }
}