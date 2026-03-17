public static class AddDB
{
    public static IServiceCollection AddDataBase<TContext>(this IServiceCollection services, IWebHostEnvironment env,
    ConfigurationManager cfg, DataBaseType dataBaseType) where TContext : DbContext
    {
        services.AddTransient(_ => new DbOperationScope<TContext>.Options
        {
            IsolationLevel = IsolationLevel.RepeatableRead
        });

        services.AddDbContextServices<TContext>(ctx =>
        {
            ctx.AddOperations(operations =>
             {
                 operations.ConfigureOperationLogReader(_ => new DbOperationLogReader<TContext>.Options
                 {
                     CheckPeriod = TimeSpan.FromSeconds(env.IsDevelopment() ? 60 : 5),
                 });
                 if (dataBaseType == DataBaseType.PostgreSQL)
                 {
                     operations.AddNpgsqlOperationLogWatcher();
                 }
                 else
                 {
                     operations.AddFileSystemOperationLogWatcher();
                 }
             });

            ctx.Services.AddDbContextFactory<TContext>((c, db) =>
            {
                switch (dataBaseType)
                {
                    case DataBaseType.SQLite:
                        var dbPath = "/App.db";
                        db.UseSqlite($"Data Source={Directory.GetCurrentDirectory() + dbPath}");

                        break;
                    case DataBaseType.PostgreSQL:
                        db.UseNpgsql(cfg!.GetConnectionString("Default")!, x =>
                        {
                            x.EnableRetryOnFailure(0);
                        });

                        db.UseNpgsqlHintFormatter();
                        break;
                }

                if (env.IsDevelopment()) db.EnableSensitiveDataLogging();
            });
        });

        return services;
    }
}

public enum DataBaseType
{
    PostgreSQL,
    SQLite
}