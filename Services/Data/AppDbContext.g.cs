public partial class AppDbContext : DbContextBase
{
    public DbSet<CarEntity> Cars { get; protected set; } = null!;
    public DbSet<CategoryEntity> Categories { get; protected set; } = null!;
    public DbSet<TodoEntity> Todos { get; protected set; } = null!;
}