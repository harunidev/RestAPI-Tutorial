# Step 5: Validation and Errors

In this step, we'll add comprehensive input validation and create a consistent error response format for better API usability.

## Automatic Model Validation

The `[ApiController]` attribute automatically validates models using data annotations. When validation fails, it returns a 400 Bad Request with error details.

### Data Annotations

We've already added some validation attributes to our DTOs:

```csharp
[Required(ErrorMessage = "Title is required")]
[StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
public string Title { get; set; } = string.Empty;
```

### Common Validation Attributes

| Attribute | Purpose | Example |
|-----------|---------|---------|
| `[Required]` | Field must be provided | `[Required(ErrorMessage = "Title is required")]` |
| `[StringLength]` | String length constraint | `[StringLength(200)]` |
| `[Range]` | Numeric range | `[Range(1, 100)]` |
| `[EmailAddress]` | Email format | `[EmailAddress]` |
| `[RegularExpression]` | Pattern matching | `[RegularExpression(@"^\d{4}-\d{2}-\d{2}$")]` |
| `[Compare]` | Compare two properties | `[Compare("Password")]` |

## Custom Validation

### Custom Validation Attribute

For more complex validation, create custom attributes:

**Attributes/ValidDueDateAttribute.cs:**

```csharp
using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Attributes;

public class ValidDueDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateTime dueDate)
        {
            if (dueDate < DateTime.UtcNow)
            {
                return new ValidationResult("Due date cannot be in the past.");
            }
        }

        return ValidationResult.Success;
    }
}
```

**Usage:**

```csharp
[ValidDueDate]
public DateTime? DueDate { get; set; }
```

### IValidatableObject

For validation that requires multiple properties:

```csharp
public class TaskItemCreateDto : IValidatableObject
{
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsCompleted && !DueDate.HasValue)
        {
            yield return new ValidationResult(
                "Completed tasks must have a due date.",
                new[] { nameof(DueDate) });
        }
    }
}
```

## Customizing Validation Response

By default, `[ApiController]` returns validation errors in this format:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "traceId": "00-...",
  "errors": {
    "Title": ["Title is required"],
    "Description": ["Description cannot exceed 1000 characters"]
  }
}
```

### Custom Validation Response Format

To customize the response format, we can create a custom filter:

**Filters/ValidationFilter.cs:**

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TaskManager.Api.Filters;

public class ValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            context.Result = new BadRequestObjectResult(new
            {
                message = "Validation failed",
                errors = errors
            });
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        // Not needed for this filter
    }
}
```

**Register in Program.cs:**

```csharp
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});
```

## Consistent Error Response Format

Let's create a standard error response DTO:

**Dtos/ErrorResponseDto.cs:**

```csharp
namespace TaskManager.Api.Dtos;

public class ErrorResponseDto
{
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, string[]>? Errors { get; set; }
    public string? TraceId { get; set; }
}
```

## Global Exception Handling

For unhandled exceptions, create a global exception handler:

**Filters/GlobalExceptionFilter.cs:**

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace TaskManager.Api.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "An unhandled exception occurred.");

        var response = new
        {
            message = "An error occurred while processing your request.",
            traceId = context.HttpContext.TraceIdentifier
        };

        context.Result = new ObjectResult(response)
        {
            StatusCode = (int)HttpStatusCode.InternalServerError
        };

        context.ExceptionHandled = true;
    }
}
```

**Register in Program.cs:**

```csharp
builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
});
```

## Handling Specific Exceptions

For more granular error handling:

```csharp
public void OnException(ExceptionContext context)
{
    var response = context.Exception switch
    {
        ArgumentNullException => new ObjectResult(new { message = "Invalid argument provided." })
        {
            StatusCode = (int)HttpStatusCode.BadRequest
        },
        KeyNotFoundException => new NotFoundObjectResult(new { message = "Resource not found." }),
        UnauthorizedAccessException => new ObjectResult(new { message = "Unauthorized access." })
        {
            StatusCode = (int)HttpStatusCode.Unauthorized
        },
        _ => new ObjectResult(new { message = "An error occurred." })
        {
            StatusCode = (int)HttpStatusCode.InternalServerError
        }
    };

    context.Result = response;
    context.ExceptionHandled = true;
}
```

## Problem Details (RFC 7807)

ASP.NET Core supports Problem Details, a standard format for error responses. Enable it:

```csharp
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var problemDetails = new ValidationProblemDetails(context.ModelState)
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Detail = "See the errors property for details.",
                Instance = context.HttpContext.Request.Path
            };

            return new BadRequestObjectResult(problemDetails)
            {
                ContentTypes = { "application/problem+json" }
            };
        };
    });
```

## Validation in Service Layer

Sometimes you need business logic validation that can't be expressed with data annotations:

```csharp
public async Task<TaskItem> CreateTaskAsync(TaskItemCreateDto createDto)
{
    // Business rule: Cannot create task with past due date
    if (createDto.DueDate.HasValue && createDto.DueDate.Value < DateTime.UtcNow)
    {
        throw new ArgumentException("Due date cannot be in the past.");
    }

    // Continue with creation...
}
```

## Best Practices

1. **Validate early**: Use data annotations for input validation
2. **Consistent format**: Use a standard error response format
3. **Meaningful messages**: Provide clear, actionable error messages
4. **Don't expose internals**: Don't leak stack traces or internal details in production
5. **Log errors**: Always log exceptions for debugging
6. **Use appropriate status codes**: 400 for validation, 404 for not found, 500 for server errors

## Testing Validation

### Test with Invalid Data

```bash
# Missing required field
curl -X POST https://localhost:5001/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"description":"Task without title"}'

# Exceeds max length
curl -X POST https://localhost:5001/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title":"'$(printf 'A%.0s' {1..201})'"}'
```

### Expected Response

```json
{
  "message": "Validation failed",
  "errors": {
    "Title": ["Title is required"]
  }
}
```

## What's Next?

In the next step, we'll:
- Configure Swagger/OpenAPI documentation
- Add XML comments for better API documentation
- Show how to test endpoints using Swagger UI and Postman

## Key Takeaways

- `[ApiController]` enables automatic model validation
- Data annotations provide declarative validation
- Custom validation attributes handle complex rules
- Global exception filters catch unhandled exceptions
- Consistent error responses improve API usability
- Always log errors but don't expose internals in production
- Use appropriate HTTP status codes for different error types

