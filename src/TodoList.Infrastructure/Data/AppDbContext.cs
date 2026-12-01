using Microsoft.EntityFrameworkCore;
using TodoList.Core.Entities;
using TodoList.SharedKernel.Enums;

namespace TodoList.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<TodoTask> Tasks => Set<TodoTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Email).HasMaxLength(320).IsRequired();
            entity.Property(user => user.NormalizedEmail).HasMaxLength(320).IsRequired();
            entity.HasIndex(user => user.NormalizedEmail).IsUnique();
            entity.Property(user => user.PasswordHash).IsRequired();
            entity.Property(user => user.FullName).HasMaxLength(120).IsRequired();
            entity.Property(user => user.Role).HasConversion<string>().HasMaxLength(20);
            entity.HasMany(user => user.Tasks)
                .WithOne(task => task.User)
                .HasForeignKey(task => task.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TodoTask>(entity =>
        {
            entity.HasKey(task => task.Id);
            entity.Property(task => task.Title).HasMaxLength(200).IsRequired();
            entity.Property(task => task.Description).HasMaxLength(4000);
            entity.Property(task => task.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(task => task.Priority).HasConversion<string>().HasMaxLength(20);
            entity.Property(task => task.RowVersion).IsRowVersion();
            entity.HasIndex(task => new { task.UserId, task.DueDate });
            entity.HasQueryFilter(task => !task.DeleteFlag);
        });
    }
}
