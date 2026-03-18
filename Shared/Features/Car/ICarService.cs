public interface ICarService : IComputeService
{
    [ComputeMethod]
    Task<TableResponse<CarView>> GetAll(TableOptions options, CancellationToken cancellationToken = default);

    [ComputeMethod]
    Task<CarView> Get(long Id, CancellationToken cancellationToken = default);

    [CommandHandler]
    Task Create(CreateCarCommand command, CancellationToken cancellationToken = default);

    [CommandHandler]
    Task Update(UpdateCarCommand command, CancellationToken cancellationToken = default);

    [CommandHandler]
    Task Delete(DeleteCarCommand command, CancellationToken cancellationToken = default);

    Task<Unit> Invalidate() { return TaskExt.UnitTask; }
}