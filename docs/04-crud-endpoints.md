# Step 4: CRUD Endpoints

In this step, we'll implement the complete CRUD (Create, Read, Update, Delete) operations for our Task Manager API, following REST best practices.

## What are DTOs?

**DTOs (Data Transfer Objects)** are objects that carry data between processes. We use them to:
- Separate the API contract from the domain model
- Control what data is exposed to clients
- Validate incoming data
- Shape response data

## Creating DTOs

### Create DTO

**Dtos/TaskItemCreateDto.cs:**

```csharp
using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Dtos;

public class TaskItemCreateDto
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }
}
```

**Why separate from the entity?**
- We don't want clients to set `Id`, `CreatedAt`, or `IsCompleted` directly
- Allows us to change the entity without breaking the API contract

### Update DTO

**Dtos/TaskItemUpdateDto.cs:**

```csharp
using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Dtos;

public class TaskItemUpdateDto
{
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string? Title { get; set; }

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    public bool? IsCompleted { get; set; }

    public DateTime? DueDate { get; set; }
}
```

**Why are all fields nullable?**
- Supports partial updates (PATCH-like behavior with PUT)
- Client only sends fields they want to update

### Response DTO

**Dtos/TaskItemResponseDto.cs:**

```csharp
namespace TaskManager.Api.Dtos;

public class TaskItemResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

**Why a separate response DTO?**
- Allows us to shape the response (add computed fields, hide sensitive data)
- Decouples the API contract from the database schema

## Creating a Service Layer

While we could put all logic in the controller, using a service layer provides:
- Separation of concerns
- Easier testing
- Reusability

**Services/ITaskService.cs:**

```csharp
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;

namespace TaskManager.Api.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllTasksAsync();
    Task<TaskItem?> GetTaskByIdAsync(int id);
    Task<TaskItem> CreateTaskAsync(TaskItemCreateDto createDto);
    Task<TaskItem?> UpdateTaskAsync(int id, TaskItemUpdateDto updateDto);
    Task<bool> DeleteTaskAsync(int id);
}
```

**Services/TaskService.cs:**

```csharp
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;
using TaskManager.Api.Persistence;

namespace TaskManager.Api.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
    {
        return await _context.TaskItems
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        return await _context.TaskItems.FindAsync(id);
    }

    public async Task<TaskItem> CreateTaskAsync(TaskItemCreateDto createDto)
    {
        var taskItem = new TaskItem
        {
            Title = createDto.Title,
            Description = createDto.Description,
            DueDate = createDto.DueDate,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.TaskItems.Add(taskItem);
        await _context.SaveChangesAsync();

        return taskItem;
    }

    public async Task<TaskItem?> UpdateTaskAsync(int id, TaskItemUpdateDto updateDto)
    {
        var taskItem = await _context.TaskItems.FindAsync(id);
        
        if (taskItem == null)
        {
            return null;
        }

        // Partial update - only update provided fields
        if (updateDto.Title != null)
        {
            taskItem.Title = updateDto.Title;
        }

        if (updateDto.Description != null)
        {
            taskItem.Description = updateDto.Description;
        }

        if (updateDto.IsCompleted.HasValue)
        {
            taskItem.IsCompleted = updateDto.IsCompleted.Value;
        }

        if (updateDto.DueDate.HasValue)
        {
            taskItem.DueDate = updateDto.DueDate;
        }

        taskItem.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return taskItem;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var taskItem = await _context.TaskItems.FindAsync(id);
        
        if (taskItem == null)
        {
            return false;
        }

        _context.TaskItems.Remove(taskItem);
        await _context.SaveChangesAsync();

        return true;
    }
}
```

**Register the service in Program.cs:**

```csharp
builder.Services.AddScoped<ITaskService, TaskService>();
```

## Implementing the Controller

Now let's implement the full CRUD controller:

**Controllers/TasksController.cs:**

```csharp
using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    // GET: api/tasks
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskItemResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskItemResponseDto>>> GetTasks()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        var response = tasks.Select(MapToResponseDto);
        return Ok(response);
    }

    // GET: api/tasks/5
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskItemResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemResponseDto>> GetTask(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);

        if (task == null)
        {
            return NotFound(new { message = $"Task with ID {id} was not found." });
        }

        return Ok(MapToResponseDto(task));
    }

    // POST: api/tasks
    [HttpPost]
    [ProducesResponseType(typeof(TaskItemResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskItemResponseDto>> CreateTask([FromBody] TaskItemCreateDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var task = await _taskService.CreateTaskAsync(createDto);
        var response = MapToResponseDto(task);

        return CreatedAtAction(
            nameof(GetTask),
            new { id = task.Id },
            response);
    }

    // PUT: api/tasks/5
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TaskItemResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemResponseDto>> UpdateTask(int id, [FromBody] TaskItemUpdateDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var task = await _taskService.UpdateTaskAsync(id, updateDto);

        if (task == null)
        {
            return NotFound(new { message = $"Task with ID {id} was not found." });
        }

        return Ok(MapToResponseDto(task));
    }

    // DELETE: api/tasks/5
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var deleted = await _taskService.DeleteTaskAsync(id);

        if (!deleted)
        {
            return NotFound(new { message = $"Task with ID {id} was not found." });
        }

        return NoContent();
    }

    private static TaskItemResponseDto MapToResponseDto(TaskItem task)
    {
        return new TaskItemResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}
```

## HTTP Status Codes Explained

| Status Code | Meaning | When to Use |
|-------------|---------|-------------|
| 200 OK | Success | GET (retrieve), PUT (update) |
| 201 Created | Resource created | POST (create) |
| 204 No Content | Success, no body | DELETE (delete) |
| 400 Bad Request | Invalid input | Validation errors |
| 404 Not Found | Resource not found | Get/Update/Delete non-existent resource |

## REST Best Practices Applied

1. **Resource-based URLs**: `/api/tasks` represents the collection
2. **HTTP verbs**: GET, POST, PUT, DELETE indicate the operation
3. **Proper status codes**: 200, 201, 204, 400, 404
4. **JSON responses**: Consistent data format
5. **Location header**: `CreatedAtAction` sets the Location header for POST
6. **Idempotency**: PUT and DELETE are idempotent (same request = same result)

## Testing the Endpoints

### Using Swagger UI

1. Run the application: `dotnet run`
2. Navigate to the root URL (Swagger UI)
3. Test each endpoint interactively

### Using curl

```bash
# GET all tasks
curl https://localhost:5001/api/tasks

# GET task by ID
curl https://localhost:5001/api/tasks/1

# POST create task
curl -X POST https://localhost:5001/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title":"New Task","description":"Task description"}'

# PUT update task
curl -X PUT https://localhost:5001/api/tasks/1 \
  -H "Content-Type: application/json" \
  -d '{"title":"Updated Task","isCompleted":true}'

# DELETE task
curl -X DELETE https://localhost:5001/api/tasks/1
```

## What's Next?

In the next step, we'll:
- Add comprehensive input validation
- Create a consistent error response format
- Handle edge cases and exceptions

## Key Takeaways

- DTOs separate API contract from domain model
- Service layer provides separation of concerns
- Use appropriate HTTP status codes
- `CreatedAtAction` returns 201 with Location header
- `NoContent()` returns 204 for successful DELETE
- Always validate input and handle not found cases

