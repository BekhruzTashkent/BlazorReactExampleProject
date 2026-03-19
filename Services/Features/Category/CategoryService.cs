public class CategoryService(IServiceProvider services) : DbServiceBase<AppDbContext>(services), ICategoryService 
{
    #region Queries

    public async virtual Task<TableResponse<CategoryView>> GetAll(TableOptions options, CancellationToken cancellationToken = default)
    {
        await Invalidate();
        await using var dbContext = await DbHub.CreateDbContext(cancellationToken);
        var category = from s in dbContext.Categories select s;

        if (!string.IsNullOrEmpty(options.Search))
        {
            category = category.Where(s => 
                     s.CategoryName.Contains(options.Search)
                    || s.CarType.Contains(options.Search)
            );
        }

        Sorting(ref category, options);
        
        category = category.Include(x => x.Cars);
        var count = await category.AsNoTracking().CountAsync(cancellationToken);
        var items = await category.AsNoTracking().Paginate(options).MapToView().ToListAsync(cancellationToken);
        return new TableResponse<CategoryView>(){ Items = items, TotalItems = count };
    }

    public async virtual Task<CategoryView> Get(long Id, CancellationToken cancellationToken = default)
    {
        await Invalidate();
        await using var dbContext = await DbHub.CreateDbContext(cancellationToken);
        var category = await dbContext.Categories
            .Include(x => x.Cars)
            .MapToView()
            .FirstOrDefaultAsync(x => x.Id == Id, cancellationToken)
            ?? throw  new ValidationException("CategoryEntity Not Found");
        
        return category;
    }

    #endregion

    #region Mutations

    public async virtual Task Create(CreateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        if (Invalidation.IsActive)
        {
            _ = await Invalidate();
            _ = await Services.GetRequiredService<ICarService>().Invalidate();
            return;
        }

        await using var dbContext = await DbHub.CreateOperationDbContext(cancellationToken);
        CategoryEntity category = new();
        Reattach(category, command.Entity, dbContext); 
        
        dbContext.Update(category);
        await dbContext.SaveChangesAsync(cancellationToken);

    }

    public async virtual Task Update(UpdateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        if (Invalidation.IsActive)
        {
            _ = await Invalidate();
            _ = await Services.GetRequiredService<ICarService>().Invalidate();
            return;
        }
        await using var dbContext = await DbHub.CreateOperationDbContext(cancellationToken);
        var category = await dbContext.Categories
            .Include(x=>x.Cars)
            .FirstOrDefaultAsync(x => x.Id == command.Entity.Id, cancellationToken)
            ?? throw  new ValidationException("CategoryEntity Not Found");

        Reattach(category, command.Entity, dbContext);
        
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async virtual Task Delete(DeleteCategoryCommand command, CancellationToken cancellationToken = default)
    {
        if (Invalidation.IsActive)
        {
            _ = await Invalidate();
            _ = await Services.GetRequiredService<ICarService>().Invalidate();
            return;
        }
        await using var dbContext = await DbHub.CreateOperationDbContext(cancellationToken);
        var category = await dbContext.Categories
            .Include(x=>x.Cars)
            .FirstOrDefaultAsync(x => x.Id == command.Id, cancellationToken)
            ?? throw  new ValidationException("CategoryEntity Not Found");
        dbContext.Remove(category);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
    #endregion

    #region Helpers

    [ComputeMethod]
    public virtual Task<Unit> Invalidate() => TaskExt.UnitTask;

    private static void Reattach(CategoryEntity category, CategoryView categoryView, AppDbContext dbContext)
    {
        CategoryMapper.From(categoryView, category);

        if(category.Cars != null)
        category.Cars  = dbContext.Cars
        .Where(x => category.Cars.Select(tt => tt.Id).ToList().Contains(x.Id)).ToList();
    }

    private static void Sorting(ref IQueryable<CategoryEntity> category, TableOptions options) 
        => category = options.SortLabel switch
        {
            nameof(CategoryEntity.CategoryName) => category.Ordering(options, o => o.CategoryName),
            nameof(CategoryEntity.CarType) => category.Ordering(options, o => o.CarType),
            nameof(CategoryEntity.Cars) => category.Ordering(options, o => o.Cars),
            nameof(CategoryEntity.Id) => category.Ordering(options, o => o.Id),
            _ => category.OrderBy(o => o.Id),
        };

    #endregion
}