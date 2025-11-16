# Step 2: Routing and Controllers

In this step, we'll explore how ASP.NET Core handles routing and how controllers process HTTP requests.

## Understanding Routing

Routing is the mechanism that maps incoming HTTP requests to controller actions. ASP.NET Core uses **convention-based routing** and **attribute routing**.

### Convention-Based Routing

This is configured in `Program.cs` using `MapControllers()`:

```csharp
app.MapControllers();
```

This enables attribute routing, which we'll use throughout this tutorial.

### Attribute Routing

Attribute routing uses attributes like `[Route]` and `[HttpGet]` to define routes directly on controllers and actions.

## Controller Basics

A controller is a class that:
- Inherits from `ControllerBase` (for APIs) or `Controller` (for MVC)
- Has the `[ApiController]` attribute
- Contains action methods that handle HTTP requests

### The [ApiController] Attribute

This attribute provides several benefits:
- **Automatic model validation** - Returns 400 Bad Request for invalid models
- **Binding source parameter inference** - Automatically infers where parameters come from
- **Problem details for errors** - Standardized error responses
- **Attribute routing requirement** - Enforces attribute routing

### Example Controller Structure

```csharp
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    // Action methods go here
}
```

**Breaking it down:**
- `[ApiController]` - Enables API-specific behaviors
- `[Route("api/[controller]")]` - Sets the base route
  - `[controller]` is a token replaced with the controller name (without "Controller")
  - So `TasksController` becomes `/api/tasks`

## HTTP Verbs and Action Methods

Each HTTP verb has a corresponding attribute:

| HTTP Verb | Attribute | Typical Use Case |
|-----------|-----------|------------------|
| GET | `[HttpGet]` | Retrieve data |
| POST | `[HttpPost]` | Create new resource |
| PUT | `[HttpPut]` | Update entire resource |
| PATCH | `[HttpPatch]` | Partial update |
| DELETE | `[HttpDelete]` | Delete resource |

### Example: GET Endpoint

```csharp
[HttpGet]
public IActionResult GetAllTasks()
{
    // Return all tasks
    return Ok(tasks);
}
```

This maps to: `GET /api/tasks`

### Example: GET with Parameter

```csharp
[HttpGet("{id}")]
public IActionResult GetTask(int id)
{
    // Return task with specific id
    return Ok(task);
}
```

This maps to: `GET /api/tasks/5` (where 5 is the id)

**Route parameters:**
- `{id}` in the route template becomes a method parameter
- ASP.NET Core automatically converts the string to `int`

### Example: POST Endpoint

```csharp
[HttpPost]
public IActionResult CreateTask([FromBody] TaskItemCreateDto dto)
{
    // Create new task
    return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
}
```

This maps to: `POST /api/tasks`

**Key points:**
- `[FromBody]` tells ASP.NET Core to deserialize the request body JSON into the DTO
- `CreatedAtAction` returns a 201 Created status with a Location header

### Example: PUT Endpoint

```csharp
[HttpPut("{id}")]
public IActionResult UpdateTask(int id, [FromBody] TaskItemUpdateDto dto)
{
    // Update task
    return Ok(updatedTask);
}
```

This maps to: `PUT /api/tasks/5`

### Example: DELETE Endpoint

```csharp
[HttpDelete("{id}")]
public IActionResult DeleteTask(int id)
{
    // Delete task
    return NoContent();
}
```

This maps to: `DELETE /api/tasks/5`

**Return types:**
- `NoContent()` returns 204 No Content (standard for successful DELETE)

## Return Types

Controllers can return various types:

| Return Type | HTTP Status | Use Case |
|-------------|-------------|----------|
| `Ok(object)` | 200 | Successful GET, PUT |
| `CreatedAtAction(...)` | 201 | Successful POST |
| `NoContent()` | 204 | Successful DELETE |
| `BadRequest(object)` | 400 | Invalid request |
| `NotFound(object)` | 404 | Resource not found |
| `IActionResult` | Various | Flexible return type |

## Model Binding

ASP.NET Core automatically binds request data to method parameters:

- **Route parameters**: `[HttpGet("{id}")]` → `int id`
- **Query string**: `?page=1&size=10` → `int page, int size`
- **Request body**: JSON → `[FromBody] Dto dto`
- **Form data**: `[FromForm]` attribute

## RESTful Design Principles

Our API follows REST (Representational State Transfer) principles:

1. **Resource-based URLs**: `/api/tasks` represents a collection of tasks
2. **HTTP verbs indicate actions**: GET retrieves, POST creates, PUT updates, DELETE removes
3. **Stateless**: Each request contains all information needed
4. **Standard status codes**: 200, 201, 204, 400, 404, etc.
5. **JSON responses**: Consistent data format

## Best Practices

1. **Use DTOs (Data Transfer Objects)**: Don't expose your domain entities directly
2. **Return appropriate status codes**: Follow HTTP semantics
3. **Use async/await**: All database operations should be asynchronous
4. **Validate input**: Use data annotations or FluentValidation
5. **Handle errors consistently**: Return standardized error responses

## What's Next?

In the next step, we'll:
- Define our domain entity (TaskItem)
- Set up Entity Framework Core
- Configure the database context
- Create and run migrations

## Key Takeaways

- Controllers handle HTTP requests and return responses
- Attribute routing provides clear, explicit route definitions
- HTTP verbs map to specific operations (GET=read, POST=create, etc.)
- `[ApiController]` enables automatic validation and error handling
- RESTful APIs use resources, verbs, and standard status codes

