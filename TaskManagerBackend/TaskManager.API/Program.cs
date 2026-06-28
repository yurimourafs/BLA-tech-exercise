using Microsoft.EntityFrameworkCore;
using TaskManager.API.Endpoints;
using TaskManager.API.Extensions;
using TaskManager.API.Middleware;
using TaskManager.Application;
using TaskManager.Infrastructure;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Identity.Configurations;

var builder = WebApplication.CreateBuilder(args);

// Registers the native IHttpContextAccessor first. This is explicitly required 
// to resolve dependencies for the custom scoped service 'ICurrentUserService' 
builder.Services.AddHttpContextAccessor();

// Add services to the container
builder.Services.AddApplicationServices();

builder.Services.AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddAuthorization();

// CORS SECURITY BOUNDARY CONFIGURATION:
// policy targeting the local Angular development client (port 4200). 
// 'AllowAnyHeader' is required to support the transport of JWT Authorization tokens.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

builder.Services.AddSwaggerDocumentation();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerDocumentation();
}

// Uses HTTPS only on production environments. This is a security best practice to ensure that sensitive data, such as JWT tokens, are transmitted securely over HTTPS.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AngularClient");

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapTaskEndpoints();
app.MapUserEndpoints();

// Ensure that any pending migrations are applied automatically on application startup. This is particularly useful in containerized environments where the database schema may need to be updated before the application can function correctly.
app.ApplyPendingMigrations();

app.Run();