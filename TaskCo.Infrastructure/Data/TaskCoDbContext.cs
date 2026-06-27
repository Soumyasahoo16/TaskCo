namespace TaskCo.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using TaskCo.Domain.Entities;

public class TaskCoDbContext : DbContext
{
    public TaskCoDbContext(DbContextOptions<TaskCoDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskCoDbContext).Assembly);
    }
}
