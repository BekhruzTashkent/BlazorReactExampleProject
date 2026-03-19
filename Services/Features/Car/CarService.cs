public class CarService(IServiceProvider services) : DbServiceBase<AppDbContext>(services), ICarService 
{
    #region Queries

    public async virtual Task<TableResponse<CarView>> GetAll(TableOptions options, CancellationToken cancellationToken = default)
    {
        await Invalidate();
        await using var dbContext = await DbHub.CreateDbContext(cancellationToken);
        var car = from s in dbContext.Cars select s;

        if (!string.IsNullOrEmpty(options.Search))
        {
            car = car.Where(s => 
                     s.Name.Contains(options.Search)
                    || s.Image.Contains(options.Search)
                    || s.Price.Contains(options.Search)
                    || s.Color.Contains(options.Search)
            );
        }

        Sorting(ref car, options);
        
        car = car.Include(x => x.Category);
        var count = await car.AsNoTracking().CountAsync(cancellationToken);
        var items = await car.AsNoTracking().Paginate(options).MapToView().ToListAsync(cancellationToken);
        return new TableResponse<CarView>(){ Items = items, TotalItems = count };
    }

    public async virtual Task<CarView> Get(long Id, CancellationToken cancellationToken = default)
    {
        await Invalidate();
        await using var dbContext = await DbHub.CreateDbContext(cancellationToken);
        var car = await dbContext.Cars
            .Include(x => x.Category)
            .MapToView()
            .FirstOrDefaultAsync(x => x.Id == Id, cancellationToken)
            ?? throw  new ValidationException("CarEntity Not Found");
        
        return car;
    }

    #endregion

    #region Mutations

    public async virtual Task Create(CreateCarCommand command, CancellationToken cancellationToken = default)
    {
        if (Invalidation.IsActive)
        {
            _ = await Invalidate();
            _ = await Services.GetRequiredService<ICategoryService>().Invalidate();
            return;
        }

        await using var dbContext = await DbHub.CreateOperationDbContext(cancellationToken);
        CarEntity car = new();
        Reattach(car, command.Entity, dbContext); 
        
        dbContext.Update(car);
        await dbContext.SaveChangesAsync(cancellationToken);

    }

    public async virtual Task Update(UpdateCarCommand command, CancellationToken cancellationToken = default)
    {
        if (Invalidation.IsActive)
        {
            _ = await Invalidate();
            _ = await Services.GetRequiredService<ICategoryService>().Invalidate();
            return;
        }
        await using var dbContext = await DbHub.CreateOperationDbContext(cancellationToken);
        var car = await dbContext.Cars
            .Include(x=>x.Category)
            .FirstOrDefaultAsync(x => x.Id == command.Entity.Id, cancellationToken)
            ?? throw  new ValidationException("CarEntity Not Found");

        Reattach(car, command.Entity, dbContext);
        
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async virtual Task Delete(DeleteCarCommand command, CancellationToken cancellationToken = default)
    {
        if (Invalidation.IsActive)
        {
            _ = await Invalidate();
            _ = await Services.GetRequiredService<ICategoryService>().Invalidate();
            return;
        }
        await using var dbContext = await DbHub.CreateOperationDbContext(cancellationToken);
        var car = await dbContext.Cars
            .Include(x=>x.Category)
            .FirstOrDefaultAsync(x => x.Id == command.Id, cancellationToken)
            ?? throw  new ValidationException("CarEntity Not Found");
        dbContext.Remove(car);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
    #endregion

    #region Helpers

    [ComputeMethod]
    public virtual Task<Unit> Invalidate() => TaskExt.UnitTask;

    private static void Reattach(CarEntity car, CarView carView, AppDbContext dbContext)
    {
        CarMapper.From(carView, car);

        if(car.Category != null)
        car.Category = dbContext.Categories
        .First(x => x.Id == car.Category.Id);
    }

    private static void Sorting(ref IQueryable<CarEntity> car, TableOptions options) 
        => car = options.SortLabel switch
        {
            nameof(CarEntity.Name) => car.Ordering(options, o => o.Name),
            nameof(CarEntity.Image) => car.Ordering(options, o => o.Image),
            nameof(CarEntity.Price) => car.Ordering(options, o => o.Price),
            nameof(CarEntity.Color) => car.Ordering(options, o => o.Color),
            nameof(CarEntity.CategoryId) => car.Ordering(options, o => o.CategoryId),
            nameof(CarEntity.Category) => car.Ordering(options, o => o.Category),
            nameof(CarEntity.Id) => car.Ordering(options, o => o.Id),
            _ => car.OrderBy(o => o.Id),
        };

    #endregion
}