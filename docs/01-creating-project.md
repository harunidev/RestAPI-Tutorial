# Step 1: Creating the Project

In this step, we'll set up the foundation of our REST API project using .NET 8 and ASP.NET Core Web API.

## Prerequisites

Before you begin, ensure you have the following installed:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- A code editor (Visual Studio, Visual Studio Code, or Rider)
- Basic familiarity with C# and the command line

## Creating the Solution and Project

### 1. Create the Solution

A solution in .NET is a container for one or more projects. We'll start by creating an empty solution:

```bash
dotnet new sln -n TaskManager
```

This command creates a solution file named `TaskManager.sln` in the current directory.

### 2. Create the Web API Project

Next, we'll create the main Web API project using the ASP.NET Core Web API template:

```bash
mkdir src
cd src
dotnet new webapi -n TaskManager.Api -f net8.0 --use-controllers
```

**What's happening here?**
- `dotnet new webapi` - Creates a new ASP.NET Core Web API project
- `-n TaskManager.Api` - Sets the project name
- `-f net8.0` - Targets .NET 8 framework
- `--use-controllers` - Uses controller-based routing (not minimal APIs)

### 3. Add Project to Solution

Now we'll add the project to our solution:

```bash
cd ..
dotnet sln add src/TaskManager.Api/TaskManager.Api.csproj
```

## Understanding the Project Structure

After creating the project, you'll see the following structure:

```
TaskManager.Api/
├── Controllers/          # API controllers (we'll add our TasksController here)
├── Program.cs            # Application entry point and configuration
├── appsettings.json      # Application configuration
├── appsettings.Development.json  # Development-specific settings
└── TaskManager.Api.csproj  # Project file with dependencies
```

## Key Files Explained

### Program.cs

This is the entry point of your application. It's where you:
- Configure services (dependency injection)
- Set up middleware pipeline
- Configure the HTTP request pipeline

The default template includes:
- Controllers registration
- Swagger/OpenAPI setup
- HTTPS redirection
- Authorization middleware

### appsettings.json

Contains configuration settings like:
- Connection strings
- Logging levels
- Environment-specific settings

## Your First Endpoint

Let's create a simple health check endpoint to verify everything is working. We'll add this to a new controller:

**Controllers/HealthController.cs:**

```csharp
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { status = "healthy", message = "API is running" });
    }
}
```

## Testing Your Setup

1. **Run the application:**
   ```bash
   cd src/TaskManager.Api
   dotnet run
   ```

2. **Test the health endpoint:**
   - Open your browser and navigate to: `https://localhost:5001/api/health`
   - Or use Swagger UI at: `https://localhost:5001` (if Swagger is enabled)

3. **Verify Swagger:**
   - The default template includes Swagger UI
   - Navigate to the root URL to see the interactive API documentation

## What's Next?

In the next step, we'll dive deeper into:
- Understanding routing and controllers
- How HTTP verbs map to controller actions
- RESTful API design principles

## Key Takeaways

- A solution can contain multiple projects
- `Program.cs` is where application configuration happens
- Controllers handle HTTP requests and responses
- Swagger provides automatic API documentation
- The `[ApiController]` attribute enables API-specific behaviors

## Common Issues

**Port already in use:**
- Change the port in `Properties/launchSettings.json` or use `dotnet run --urls "http://localhost:5000"`

**HTTPS certificate errors:**
- In development, you can trust the dev certificate: `dotnet dev-certs https --trust`

