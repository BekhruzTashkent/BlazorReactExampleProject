public partial class AppDbContext : DbContextBase
{
    private readonly IDbContextFactory<AuditDbContext> _auditContextFactory;
    public IServiceScopeFactory _serviceScopeFactory;

    [ActivatorUtilitiesConstructor]
    public AppDbContext(DbContextOptions<AppDbContext> options,
        IDbContextFactory<AuditDbContext> auditContextFactory,
      IServiceScopeFactory serviceScopeFactory) : base(options)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _auditContextFactory = auditContextFactory;
    }

    public DbSet<TodoEntity> Tasks { get; protected set; } = null!;

    // ActualLab.Fusion.EntityFramework tables
    public DbSet<DbUser<string>> Users { get; protected set; } = null!;
    public DbSet<DbUserIdentity<string>> UserIdentities { get; protected set; } = null!;
    public DbSet<DbSessionInfo<string>> Sessions { get; protected set; } = null!;
    public DbSet<DbKeyValue> KeyValues { get; protected set; } = null!;
    public DbSet<DbOperation> Operations { get; protected set; } = null!;
    public DbSet<DbEvent> Events { get; protected set; } = null!;

    public override int SaveChanges()
    {
        AddTimestamps();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AddTimestamps();

        using var scope = _serviceScopeFactory.CreateScope();
        var userContext = scope.ServiceProvider.GetService<UserContext>();
        if (userContext!.UserClaims.Count() > 1)
        {
            var identity = userContext.UserClaims.First(x => x.Type == ClaimTypes.NameIdentifier).Value;
            using var auditContext = _auditContextFactory.CreateDbContext();
            await auditContext.SaveChangesAndAuditAsync(
                this.ChangeTracker.Entries(), identity, cancellationToken: cancellationToken);
        }
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void AddTimestamps()
    {
        var entities = ChangeTracker.Entries()
            .Where(x => x.Entity is BaseEntity && (x.State == EntityState.Added || x.State == EntityState.Modified));

        foreach (var entity in entities)
        {
            var now = DateTime.UtcNow; // current datetime

            if (entity.State == EntityState.Added)
            {
                ((BaseEntity)entity.Entity).CreatedAt = now;
            }
            ((BaseEntity)entity.Entity).UpdatedAt = now;
        }
    }
}