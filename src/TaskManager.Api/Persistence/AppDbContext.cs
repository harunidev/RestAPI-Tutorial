using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Models;

namespace TaskManager.Api.Persistence;

/// <summary>
/// Entity Framework Core DbContext for the Task Manager application.
/// This class manages the database connection and provides access to entity sets.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the AppDbContext.
    /// </summary>
    /// <param name="options">The options to be used by the DbContext.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// DbSet representing the TaskItems table in the database.
    /// This provides access to query and manipulate task items.
    /// </summary>
    public DbSet<TaskItem> TaskItems { get; set; }

    /// <summary>
    /// Configures the model that was discovered by convention from the entity types
    /// exposed in DbSet properties on your derived context.
    /// </summary>
    /// <param name="modelBuilder">The builder being used to construct the model for this context.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure TaskItem entity
        modelBuilder.Entity<TaskItem>(entity =>
        {
            // Set primary key
            entity.HasKey(e => e.Id);

            // Configure Title as required with max length
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            // Configure Description with max length
            entity.Property(e => e.Description)
                .HasMaxLength(1000);

            // Configure CreatedAt to have a default value
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("datetime('now')");

            // Configure UpdatedAt to have a default value and be updated on save
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("datetime('now')");
        });
    }

    /// <summary>
    /// Override SaveChangesAsync to automatically update the UpdatedAt timestamp
    /// for entities that have been modified.
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Update UpdatedAt for modified entities
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is TaskItem && 
                       (e.State == EntityState.Modified || e.State == EntityState.Added));

        foreach (var entityEntry in entries)
        {
            var taskItem = (TaskItem)entityEntry.Entity;
            
            if (entityEntry.State == EntityState.Added)
            {
                taskItem.CreatedAt = DateTime.UtcNow;
            }
            
            taskItem.UpdatedAt = DateTime.UtcNow;
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}

