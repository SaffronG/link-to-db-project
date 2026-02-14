using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<CharacterEntity> Characters => Set<CharacterEntity>();
    public DbSet<EmployeeEntity> Employees => Set<EmployeeEntity>(); // Fixed typo: DBSet -> DbSet

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Optional: Fluent API configurations
        modelBuilder.Entity<CharacterEntity>().HasKey(c => c.Id);
        modelBuilder.Entity<EmployeeEntity>().HasKey(e => e.Id);
    }
}
