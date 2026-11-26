// ASP.NET Core entry point for the Employee Management API.
// Configures dependency injection and maps controller endpoints.

using EmployeeManagement.Business.Services;

var builder = WebApplication.CreateBuilder(args);

//Add services to the container.
builder.Services.AddControllers();
builder.Services.AddScoped<EmployeeService>();


var app = builder.Build();


app.MapControllers();

app.Run();

