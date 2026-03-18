public static class DefaultDataInitializerService
{
    public async static Task InitializeDatabaseAsync(this WebApplication app)
    {
        var dbContextFactory = app.Services.GetRequiredService<IDbContextFactory<AppDbContext>>();
        using var dbContext = dbContextFactory.CreateDbContext();
        var configuration = app.Services.GetRequiredService<IConfiguration>();
        // dbContext.Database.EnsureCreated();
        await dbContext.Database.MigrateAsync();
    }
}