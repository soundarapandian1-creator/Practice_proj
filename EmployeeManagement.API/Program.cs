using EmployeeManagement.Business.Services; // Imports the business services namespace so EmployeeService is available for dependency injection.

var builder = WebApplication.CreateBuilder(args); // Creates the ASP.NET Core application builder and loads command-line configuration and default services.

builder.Services.AddControllers(); // Registers MVC controller support and API-controller conventions with the application's dependency injection container.

// Registers EmployeeService with a scoped lifetime, creating one instance per HTTP request and sharing it within that request.
builder.Services.AddScoped<EmployeeService>();

var app = builder.Build(); // Builds the WebApplication instance from the configured services and middleware setup.

app.MapControllers(); // Discovers controller routes and maps their action methods to HTTP endpoints.

app.Run(); // Starts the web server and begins listening for and processing incoming HTTP requests.

