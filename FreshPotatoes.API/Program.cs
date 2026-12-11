
using FreshPotatoes.API.Data;
using FreshPotatoes.API.Controllers;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.EntityFrameworkCore;
using MoviesAdministration.Data;
using MoviesAdministration.Services;

var builder = WebApplication.CreateBuilder(args);

// Register API controllers
builder.Services
    .AddControllers()
    .ConfigureApplicationPartManager(manager =>
    {
        manager.ApplicationParts.Clear();
        manager.ApplicationParts.Add(
            new AssemblyPart(typeof(MoviesController).Assembly)
        );
    });

// Register database connection
builder.Services.AddDbContext<MovieDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MovieDatabase")));

// Register services
builder.Services.AddScoped<MovieRepository>();
builder.Services.AddScoped<BlobStorageService>();

// Register OpenAPI
builder.Services.AddOpenApi();

// Configure CORS for React
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Build application
var app = builder.Build();

// Configure OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Configure middleware
app.UseCors("AllowReactApp");
app.UseHttpsRedirection();

// Map API controllers
app.MapControllers();

// Start application
app.Run();
