// ASP.NET Core entry point for the Employee Management API.
// Configures dependency injection and maps controller endpoints.

using EmployeeManagement.Business.Interfaces;
using EmployeeManagement.Business.Services;
using EmployeeManagement.Data.Repositories;
using EmployeeManagement.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Data.Context;
using EmployeeManagement.API.Middleware;


var builder = WebApplication.CreateBuilder(args);

//Add services to the container.
builder.Services.AddControllers();
//builder.Services.AddScoped<EmployeeService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<EmployeeDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("EmployeeDb")));

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionMiddleware>();
app.MapControllers();

app.Run();