// ASP.NET Core entry point for the Employee Management API.
// Configures dependency injection and maps controller endpoints.

using EmployeeManagement.Business.Interfaces;
using EmployeeManagement.Business.Services;
using EmployeeManagement.Data.Repositories;
using EmployeeManagement.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Data.Context;
using EmployeeManagement.API.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using EmployeeManagement.API.Mapping;
using Serilog;

 

// Create the web application builder.
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(
    (context, services, configuration) => configuration.ReadFrom.Configuration(builder.Configuration)
); // Use Serilog for logging

//Add services to the container.
builder.Services.AddControllers();
//builder.Services.AddScoped<EmployeeService>();

builder.Services.AddAutoMapper(typeof(EmployeeProfile).Assembly);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<EmployeeDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("EmployeeDb")));

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            context.HandleResponse();

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";

            var response = new
            {
                StatusCode = 401,
                Message = "Authentication required. Please provide a valid Bearer token."
            };

            await context.Response.WriteAsJsonAsync(response);
        },

        OnForbidden = async context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";

            var response = new
            {
                StatusCode = 403,
                Message = "You do not have permission to access this resource."
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSerilogRequestLogging(); // Enable Serilog request logging

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

// Enable authentication and authorization middleware
app.UseMiddleware<ExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();