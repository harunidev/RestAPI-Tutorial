# Step 6: Swagger and Testing

In this step, we'll configure Swagger/OpenAPI documentation and explore different ways to test our API endpoints.

## What is Swagger/OpenAPI?

**Swagger** (now called OpenAPI) is a specification for describing REST APIs. It provides:
- Interactive API documentation
- Automatic endpoint discovery
- Request/response schema documentation
- Built-in testing interface

ASP.NET Core includes Swagger support out of the box.

## Configuring Swagger

Swagger is already configured in the default template, but let's enhance it:

**Program.cs:**

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Task Manager API",
        Version = "v1",
        Description = "A RESTful API for managing tasks built with ASP.NET Core Web API and Entity Framework Core.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Task Manager API Support",
            Email = "support@taskmanager.com"
        },
        License = new Microsoft.OpenApi.Models.OpenApiLicense
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });

    // Include XML comments for better documentation
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});
```

## Enabling XML Documentation

To include XML comments in Swagger, enable XML documentation generation:

**TaskManager.Api.csproj:**

```xml
<PropertyGroup>
  <TargetFramework>net8.0</TargetFramework>
  <Nullable>enable</Nullable>
  <ImplicitUsings>enable</ImplicitUsings>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
  <NoWarn>$(NoWarn);1591</NoWarn>
</PropertyGroup>
```

**What this does:**
- `GenerateDocumentationFile` - Generates XML documentation file
- `NoWarn;1591` - Suppresses warnings for missing XML comments (optional)

## Adding XML Comments to Controllers

Document your endpoints with XML comments:

```csharp
/// <summary>
/// Retrieves all task items.
/// </summary>
/// <returns>A list of all task items.</returns>
/// <response code="200">Returns the list of task items.</response>
[HttpGet]
[ProducesResponseType(typeof(IEnumerable<TaskItemResponseDto>), StatusCodes.Status200OK)]
public async Task<ActionResult<IEnumerable<TaskItemResponseDto>>> GetTasks()
{
    // Implementation
}
```

## Configuring Swagger UI

Customize the Swagger UI appearance:

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Manager API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
        c.DocumentTitle = "Task Manager API Documentation";
        c.DefaultModelsExpandDepth(-1); // Hide schema section by default
    });
}
```

## Accessing Swagger UI

1. Run the application: `dotnet run`
2. Navigate to: `https://localhost:5001` (or the configured URL)
3. You'll see the interactive Swagger UI

## Testing with Swagger UI

### Advantages:
- No additional tools needed
- Interactive interface
- See request/response schemas
- Try it out directly in the browser

### Steps:
1. Click on an endpoint to expand it
2. Click "Try it out"
3. Fill in parameters (if any)
4. Click "Execute"
5. View the response

## Testing with Postman

**Postman** is a popular API testing tool with more advanced features.

### Creating a Collection

1. Open Postman
2. Create a new Collection: "Task Manager API"
3. Add requests for each endpoint

### Example Requests

#### GET All Tasks
- Method: `GET`
- URL: `https://localhost:5001/api/tasks`
- Headers: None required

#### GET Task by ID
- Method: `GET`
- URL: `https://localhost:5001/api/tasks/1`
- Headers: None required

#### POST Create Task
- Method: `POST`
- URL: `https://localhost:5001/api/tasks`
- Headers: 
  - `Content-Type: application/json`
- Body (raw JSON):
```json
{
  "title": "Complete API tutorial",
  "description": "Finish the REST API tutorial project",
  "dueDate": "2024-12-31T23:59:59Z"
}
```

#### PUT Update Task
- Method: `PUT`
- URL: `https://localhost:5001/api/tasks/1`
- Headers:
  - `Content-Type: application/json`
- Body (raw JSON):
```json
{
  "title": "Updated task title",
  "isCompleted": true
}
```

#### DELETE Task
- Method: `DELETE`
- URL: `https://localhost:5001/api/tasks/1`
- Headers: None required

### Postman Features

- **Environments**: Switch between dev/staging/prod
- **Variables**: Use variables in URLs and headers
- **Tests**: Write automated tests for responses
- **Pre-request Scripts**: Set up data before requests
- **Collection Runner**: Run multiple requests in sequence

## Testing with curl

**curl** is a command-line tool available on most systems.

### Examples

```bash
# GET all tasks
curl -X GET https://localhost:5001/api/tasks \
  -H "Accept: application/json" \
  -k

# GET task by ID
curl -X GET https://localhost:5001/api/tasks/1 \
  -H "Accept: application/json" \
  -k

# POST create task
curl -X POST https://localhost:5001/api/tasks \
  -H "Content-Type: application/json" \
  -H "Accept: application/json" \
  -d '{
    "title": "New Task",
    "description": "Task description",
    "dueDate": "2024-12-31T23:59:59Z"
  }' \
  -k

# PUT update task
curl -X PUT https://localhost:5001/api/tasks/1 \
  -H "Content-Type: application/json" \
  -H "Accept: application/json" \
  -d '{
    "title": "Updated Task",
    "isCompleted": true
  }' \
  -k

# DELETE task
curl -X DELETE https://localhost:5001/api/tasks/1 \
  -H "Accept: application/json" \
  -k
```

**Note:** The `-k` flag skips SSL certificate verification (useful for development).

## Testing with HTTP Files (Visual Studio)

Visual Studio and VS Code support `.http` files for testing APIs.

**TaskManager.Api.http:**

```http
### Get all tasks
GET https://localhost:5001/api/tasks
Accept: application/json

### Get task by ID
GET https://localhost:5001/api/tasks/1
Accept: application/json

### Create task
POST https://localhost:5001/api/tasks
Content-Type: application/json
Accept: application/json

{
  "title": "New Task",
  "description": "Task description",
  "dueDate": "2024-12-31T23:59:59Z"
}

### Update task
PUT https://localhost:5001/api/tasks/1
Content-Type: application/json
Accept: application/json

{
  "title": "Updated Task",
  "isCompleted": true
}

### Delete task
DELETE https://localhost:5001/api/tasks/1
Accept: application/json
```

## Automated Testing

### Unit Tests

Test individual components in isolation:

```csharp
[Fact]
public async Task CreateTask_ValidDto_ReturnsCreatedTask()
{
    // Arrange
    var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(databaseName: "TestDb")
        .Options;
    
    using var context = new AppDbContext(options);
    var service = new TaskService(context);
    var dto = new TaskItemCreateDto { Title = "Test Task" };

    // Act
    var result = await service.CreateTaskAsync(dto);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("Test Task", result.Title);
}
```

### Integration Tests

Test the full API stack:

```csharp
public class TasksControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TasksControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTasks_ReturnsSuccessStatusCode()
    {
        var response = await _client.GetAsync("/api/tasks");
        response.EnsureSuccessStatusCode();
    }
}
```

## Best Practices for Testing

1. **Test happy paths**: Verify normal operation
2. **Test error cases**: Invalid input, not found, etc.
3. **Test edge cases**: Empty strings, null values, boundary conditions
4. **Use test databases**: Don't test against production data
5. **Clean up**: Reset test data between tests
6. **Test status codes**: Verify correct HTTP status codes
7. **Test response format**: Ensure responses match expected schema

## API Versioning (Advanced)

For production APIs, consider versioning:

```csharp
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});
```

## What's Next?

You've completed the tutorial! Here are some next steps:

- Add authentication and authorization
- Implement pagination for list endpoints
- Add filtering and sorting
- Set up CI/CD pipelines
- Deploy to Azure/AWS/other cloud providers
- Add caching for performance
- Implement rate limiting

## Key Takeaways

- Swagger provides interactive API documentation
- XML comments enhance Swagger documentation
- Multiple tools available for testing (Swagger UI, Postman, curl)
- Automated testing ensures API reliability
- Document your API thoroughly for better developer experience
- Test both success and error scenarios

## Resources

- [Swagger/OpenAPI Specification](https://swagger.io/specification/)
- [Postman Documentation](https://learning.postman.com/)
- [ASP.NET Core Testing](https://docs.microsoft.com/en-us/aspnet/core/test/)
- [HTTP Files in VS Code](https://marketplace.visualstudio.com/items?itemName=humao.rest-client)

