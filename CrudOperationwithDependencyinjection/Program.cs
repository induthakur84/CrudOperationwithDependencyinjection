using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using CrudOperationwithDependencyinjection;
using CrudOperationwithDependencyinjection.Entities;
using CrudOperationwithDependencyinjection.Services;
using CrudOperationwithDependencyinjection.Services.IServices;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("abc")));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddControllers();

// ==========================================
// 1. ADD AND CONFIGURE API VERSIONING SERVICES
// ==========================================
builder.Services.AddApiVersioning(options =>
{
    // Default version to use when client doesn't specify one
    options.DefaultApiVersion = new ApiVersion(1, 0);

    // If client does not specify a version, assume default (1.0) instead of throwing an exception
    options.AssumeDefaultVersionWhenUnspecified = true;

    // Reports supported and deprecated versions back to client via 'api-supported-versions'
    // and 'api-deprecated-versions' headers
    options.ReportApiVersions = true;

    // Allows reading the requested version from multiple locations:
    // - UrlSegmentApiVersionReader: Reading from URL path (e.g. /api/v1/UserController)
    // - QueryStringApiVersionReader: Reading from query string (e.g. ?api-version=1.0)
    // - HeaderApiVersionReader: Reading from HTTP Header (e.g. X-Version: 1.0)
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new QueryStringApiVersionReader("api-version"),
        new HeaderApiVersionReader("X-Version")
    );
})
.AddApiExplorer(options =>
{
    // Formats Swagger documentation groups (e.g., 'v1', 'v2')
    options.GroupNameFormat = "'v'VVV";

    // Automatically substitutes the {version:apiVersion}
    // parameter in controller routes with actual version string
    options.SubstituteApiVersionInUrl = true;
});

// Register the Swagger configuration options helper
builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        // Dynamically get the available version description provider registered by AddApiExplorer
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        // Register Swagger UI endpoints for each API version detected
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint(
                $"/swagger/{description.GroupName}/swagger.json",
                $"User API - {description.GroupName.ToUpperInvariant()}"
            );
        }
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
