# .NET REST API Tutorial

A comprehensive, step-by-step tutorial on building a REST API using C# and .NET 8. This tutorial is designed for junior to mid-level backend developers who want to understand not just what to type, but why.

## 🎯 What You'll Learn

This tutorial covers the fundamentals of building a production-ready REST API:

- Setting up an ASP.NET Core Web API project
- Understanding routing and controllers
- Working with Entity Framework Core
- Implementing CRUD operations
- Input validation and error handling
- API documentation with Swagger
- Testing your API

## 📋 Prerequisites

Before you begin, ensure you have the following installed:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- A code editor (Visual Studio, Visual Studio Code, or Rider)
- Basic familiarity with C# and the command line
- Git (for cloning the repository)

## 🚀 Quick Start

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/dotnet-rest-api-tutorial.git
cd dotnet-rest-api-tutorial
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Run the Application

```bash
cd src/TaskManager.Api
dotnet run
```

### 4. Access the API

- **Swagger UI**: Navigate to `https://localhost:5001` (or the URL shown in the console)
- **API Base URL**: `https://localhost:5001/api/tasks`

## 📚 Tutorial Structure

This tutorial is organized into progressive steps, each building on the previous one:

1. **[Creating the Project](docs/01-creating-project.md)**
   - Setting up the solution and project
   - Understanding the project structure
   - Creating your first endpoint

2. **[Routing and Controllers](docs/02-routing-and-controllers.md)**
   - How routing works in ASP.NET Core
   - Understanding controllers and action methods
   - HTTP verbs and RESTful design

3. **[Entity and DbContext](docs/03-entity-and-dbcontext.md)**
   - Defining domain entities
   - Setting up Entity Framework Core
   - Configuring the database context

4. **[CRUD Endpoints](docs/04-crud-endpoints.md)**
   - Implementing Create, Read, Update, Delete operations
   - Using DTOs (Data Transfer Objects)
   - Following REST best practices

5. **[Validation and Errors](docs/05-validation-and-errors.md)**
   - Input validation with data annotations
   - Custom validation rules
   - Consistent error response format

6. **[Swagger and Testing](docs/06-swagger-and-testing.md)**
   - Configuring Swagger/OpenAPI documentation
   - Testing with Swagger UI, Postman, and curl
   - Automated testing strategies

## 🏗️ Project Structure

```
dotnet-rest-api-tutorial/
├── src/
│   └── TaskManager.Api/          # Main Web API project
│       ├── Controllers/           # API controllers
│       ├── Dtos/                  # Data Transfer Objects
│       ├── Models/                # Domain entities
│       ├── Persistence/           # Database context
│       ├── Services/              # Business logic services
│       └── Program.cs             # Application entry point
├── docs/                          # Step-by-step tutorial documentation
│   ├── 01-creating-project.md
│   ├── 02-routing-and-controllers.md
│   ├── 03-entity-and-dbcontext.md
│   ├── 04-crud-endpoints.md
│   ├── 05-validation-and-errors.md
│   └── 06-swagger-and-testing.md
├── scripts/                       # Helper scripts (optional)
└── README.md                      # This file
```

## 🛠️ Tech Stack

- **.NET 8** - Latest LTS version of .NET
- **ASP.NET Core Web API** - Framework for building REST APIs
- **Entity Framework Core 8.0** - ORM for database operations
- **SQLite** - Lightweight database (no server required)
- **Swagger/OpenAPI** - API documentation

## 📖 Sample Project: Task Manager API

The tutorial uses a simple **Task Manager API** as a practical example. The API allows you to:

- Create new tasks
- Retrieve all tasks or a specific task
- Update existing tasks
- Delete tasks

### Task Entity

Each task has the following properties:

- `Id` - Unique identifier
- `Title` - Task title (required)
- `Description` - Task description (optional)
- `IsCompleted` - Completion status
- `DueDate` - Optional due date
- `CreatedAt` - Creation timestamp
- `UpdatedAt` - Last update timestamp

### API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tasks` | Get all tasks |
| GET | `/api/tasks/{id}` | Get a specific task |
| POST | `/api/tasks` | Create a new task |
| PUT | `/api/tasks/{id}` | Update a task |
| DELETE | `/api/tasks/{id}` | Delete a task |

## 🧪 Testing the API

### Using Swagger UI

1. Run the application: `dotnet run`
2. Navigate to the root URL (Swagger UI is enabled by default)
3. Use the interactive interface to test endpoints

### Using curl

```bash
# Get all tasks
curl https://localhost:5001/api/tasks

# Create a task
curl -X POST https://localhost:5001/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title":"New Task","description":"Task description"}'
```

### Using Postman

Import the API endpoints into Postman and test them interactively. See the [Swagger and Testing](docs/06-swagger-and-testing.md) guide for more details.

## 🗄️ Database

The project uses SQLite, which creates a `TaskManager.db` file in the project directory. The database is automatically created when you first run the application.

**Note**: For production applications, consider using SQL Server, PostgreSQL, or another production-grade database.

## 📝 Code Quality

This tutorial emphasizes:

- **Clean code** - Well-structured, readable code
- **Best practices** - Following .NET and REST API conventions
- **Comments** - Comprehensive XML documentation
- **Separation of concerns** - Controllers, services, and data access layers
- **Error handling** - Proper validation and error responses

## 🤝 Contributing

Contributions are welcome! If you find any issues or have suggestions for improvement:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🎓 Learning Path

After completing this tutorial, consider exploring:

- Authentication and Authorization (JWT, OAuth)
- API Versioning
- Caching strategies
- Rate limiting
- Pagination and filtering
- Unit and integration testing
- CI/CD pipelines
- Deployment to cloud platforms

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core Documentation](https://docs.microsoft.com/ef/core)
- [REST API Design Best Practices](https://restfulapi.net/)
- [HTTP Status Codes](https://httpstatuses.com/)

## 💡 Tips for Learning

1. **Follow along step-by-step** - Don't skip ahead
2. **Type the code yourself** - Don't just copy-paste
3. **Experiment** - Try modifying the code to see what happens
4. **Read the comments** - They explain the "why" behind the code
5. **Test thoroughly** - Use different scenarios and edge cases

## ❓ Common Issues

### Port Already in Use

If you get a port conflict error:

```bash
dotnet run --urls "http://localhost:5000"
```

### HTTPS Certificate Errors

Trust the development certificate:

```bash
dotnet dev-certs https --trust
```

### Database Not Found

The database is created automatically on first run. If you need to reset it, delete the `TaskManager.db` file and restart the application.

## 🙏 Acknowledgments

This tutorial is designed to help developers learn REST API development with .NET. Special thanks to the .NET community for excellent documentation and tools.

---

**Happy Coding! 🚀**

If you found this tutorial helpful, please give it a ⭐ on GitHub!

