using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence;

public sealed class TaskManagementDbContext(
    DbContextOptions<TaskManagementDbContext> options)
    : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(task => task.Id);
            entity.Property(task => task.Id).ValueGeneratedNever();
            entity.Property(task => task.Title)
                .HasMaxLength(TaskItem.TitleMaxLength)
                .IsRequired();
            entity.Property(task => task.Description)
                .HasMaxLength(TaskItem.DescriptionMaxLength)
                .IsRequired();
            entity.Property(task => task.CreatedAt).IsRequired();
            entity.HasOne<IdentityUser<Guid>>()
                .WithMany()
                .HasForeignKey(task => task.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(task => new { task.UserId, task.CreatedAt });
        });
    }
}
