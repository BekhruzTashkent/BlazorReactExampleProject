public static class FusionServerExtension
{
    public static FusionBuilder AddUtcServices(this FusionBuilder fusion)
    {
        fusion.AddService<ICarService, CarService>();
        fusion.AddService<ICategoryService, CategoryService>();
        fusion.AddService<ITodoService, TodoService>();

        fusion.AddService<IAuditLogsService, AuditLogService>();
        fusion.AddService<IDbHealthCheckService, DbHealthCheckService>();

        return fusion;
    }
}