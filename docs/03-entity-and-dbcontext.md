# Step 3: Entity and DbContext

In this step, we'll define our domain entity, set up Entity Framework Core, and configure the database context.

## What is Entity Framework Core?

Entity Framework (EF) Core is an Object-Relational Mapping (ORM) framework that:
- Maps C# classes to database tables
- Handles database operations (CRUD)
- Manages database schema changes through migrations
- Provides LINQ queries that translate to SQL

## Installing EF Core Packages

We'll use SQLite for this tutorial (it requires no additional database server setup):

```bash
cd src/TaskManager.Api
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
```

**Why two packages?**
- `Microsoft.EntityFrameworkCore.Sqlite` - Core EF Core with SQLite provider
- `Microsoft.EntityFrameworkCore.Design` - Tools for migrations (required for `dotnet ef` commands)

## Defining the Domain Entity

An entity is a class that represents a table in your database. Let's create our `TaskItem` entity:

**Models/TaskItem.cs:**

```csharp
namespace TaskManager.Api.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; } = false;
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
```

**Key points:**
- `Id` - Primary key (EF Core convention: property named `Id` or `{ClassName}Id` becomes the primary key)
- `Title` - Required field (non-nullable string)
- `Description` - Optional field (nullable string)
- `IsCompleted` - Boolean with default value
- `DueDate` - Optional DateTime
- `CreatedAt` / `UpdatedAt` - Timestamps for auditing

## Creating the DbContext

The `DbContext` represents a session with the database and allows you to query and save data.

**Persistence/AppDbContext.cs:**

```csharp
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Models;

namespace TaskManager.Api.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TaskItem> TaskItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Description)
                .HasMaxLength(1000);
        });
    }
}
```

**What's happening:**
- `DbSet<TaskItem>` - Represents the `TaskItems` table in the database
- `OnModelCreating` - Configures entity properties, relationships, and constraints
- `HasKey` - Explicitly sets the primary key
- `IsRequired()` - Makes the property non-nullable
- `HasMaxLength()` - Sets maximum string length

## Configuring the Connection String

Add the connection string to `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=TaskManager.db"
  }
}
```

**SQLite connection string format:**
- `Data Source=TaskManager.db` - Creates/uses a file named `TaskManager.db` in the project directory

## Registering the DbContext

In `Program.cs`, register the DbContext with dependency injection:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
```

**What's happening:**
- `AddDbContext` - Registers the DbContext with the DI container
- `UseSqlite` - Configures EF Core to use SQLite
- `GetConnectionString` - Reads the connection string from configuration
- Default lifetime is **Scoped** (one instance per HTTP request)

## Creating the Database

For development, we can use `EnsureCreated()` to automatically create the database:

```csharp
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}
```

**Note:** `EnsureCreated()` is fine for development but **not recommended for production**. In production, use migrations (covered in advanced topics).

## Understanding DbContext Lifetime

The DbContext is registered as **Scoped**, which means:
- One instance is created per HTTP request
- The instance is disposed when the request completes
- This ensures thread safety and proper resource management

## Querying Data

Once configured, you can query data using LINQ:

```csharp
// Get all tasks
var tasks = await _context.TaskItems.ToListAsync();

// Get task by ID
var task = await _context.TaskItems.FindAsync(id);

// Filter tasks
var completedTasks = await _context.TaskItems
    .Where(t => t.IsCompleted == true)
    .ToListAsync();
```

**Important:** Always use `ToListAsync()`, `FirstOrDefaultAsync()`, etc. for async operations.

## Adding Data

```csharp
var task = new TaskItem
{
    Title = "Learn EF Core",
    Description = "Study Entity Framework Core",
    IsCompleted = false
};

_context.TaskItems.Add(task);
await _context.SaveChangesAsync();
```

## Updating Data

```csharp
var task = await _context.TaskItems.FindAsync(id);
if (task != null)
{
    task.IsCompleted = true;
    await _context.SaveChangesAsync();
}
```

## Deleting Data

```csharp
var task = await _context.TaskItems.FindAsync(id);
if (task != null)
{
    _context.TaskItems.Remove(task);
    await _context.SaveChangesAsync();
}
```

## Automatic Timestamp Updates

We can override `SaveChangesAsync` to automatically update timestamps:

```csharp
public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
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
```

## What's Next?

In the next step, we'll:
- Create DTOs (Data Transfer Objects) for request/response
- Implement the full CRUD operations in our controller
- Follow REST best practices with proper HTTP status codes

## Key Takeaways

- Entities are C# classes that map to database tables
- `DbContext` manages database connections and operations
- `DbSet<T>` represents a table in the database
- Always use async methods (`ToListAsync`, `SaveChangesAsync`)
- DbContext is scoped (one per HTTP request)
- Use `EnsureCreated()` for development, migrations for production

## Common Issues

**Database file location:**
- SQLite creates the `.db` file in the project directory by default
- Use absolute paths if you need a specific location: `Data Source=C:/Data/TaskManager.db`

**Migration tools not found:**
- Install EF Core tools: `dotnet tool install --global dotnet-ef`
- Verify installation: `dotnet ef --version`

