public static class FusionServerExtension
{
    public static FusionBuilder AddUtcServices(this FusionBuilder fusion)
    {
        fusion.AddService<IAuditLogsService, AuditLogService>();
        fusion.AddService<IDbHealthCheckService, DbHealthCheckService>();

        return fusion;
    }
}