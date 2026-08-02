using Microsoft.EntityFrameworkCore;
using TaskManage.Models;

public class DatabaseContext: DbContext
{
    public DatabaseContext(DbContextOptions options) : base(options) {}

    public DbSet<TaskModel> Tasks => Set<TaskModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskModel>().HasKey(t => t.Id);
    }
}
