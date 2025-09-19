using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var task = modelBuilder.Entity<TaskItem>();
        task.HasKey(t => t.Id);
        task.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);
        task.Property(t => t.Description)
            .HasMaxLength(2000);
        task.Property(t => t.IsCompleted)
            .HasDefaultValue(false);
        task.Property(t => t.CreatedAt)
            .HasConversion(
                v => v,
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
            );
    }
}
