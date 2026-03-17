public interface IDbHealthCheckService : IComputeService
{
    [ComputeMethod(AutoInvalidationDelay = 900)]
    Task<bool> AppDbCheck(CancellationToken cancellationToken = default);
}