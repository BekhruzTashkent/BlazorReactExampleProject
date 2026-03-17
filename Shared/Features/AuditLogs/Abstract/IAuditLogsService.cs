public interface IAuditLogsService : IComputeService
{
    Task<TableResponse<AuditLogView>> GetAll(TableOptions options, CancellationToken cancellationToken = default);
}