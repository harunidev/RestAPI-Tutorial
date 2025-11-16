using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Persistence;
using TaskManager.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Register controllers
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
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

// Register Entity Framework Core with SQLite
// The connection string is stored in appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application services
// Using Scoped lifetime means one instance per HTTP request
builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Enable Swagger in all environments for this tutorial
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Manager API v1");
    c.RoutePrefix = "swagger"; // Swagger UI will be available at /swagger
    c.DocumentTitle = "Task Manager API Documentation";
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Ensure the database is created when the application starts
// In production, you would use migrations instead
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

app.Run();
