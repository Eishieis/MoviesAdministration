using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MoviesAdministration.Data;
using MoviesAdministration.Models;
using System;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Register MVC
builder.Services.AddControllersWithViews();

// Connect to the database
builder.Services.AddDbContext<MovieDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MovieDatabase")));

// Register blob storage
builder.Services.AddSingleton<MoviesAdministration.Services.BlobStorageService>();

// Configure Auth0 login
builder.Services.AddAuth0WebAppAuthentication(options =>
{
    options.Domain = builder.Configuration["Auth0:Domain"]!;
    options.ClientId = builder.Configuration["Auth0:ClientId"]!;

    options.Scope = "openid profile email";

    // Handle user login
    options.OpenIdConnectEvents = new OpenIdConnectEvents
    {
        OnTokenValidated = async context =>
        {
            var user = context.Principal;

            // Get Auth0 user ID
            var auth0UserId =
                user?.FindFirst("sub")?.Value ??
                user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(auth0UserId))
            {
                context.Fail("Auth0 user ID was not found.");
                return;
            }

            // Get user information
            var name =
                user?.FindFirst("name")?.Value ??
                user?.FindFirst(ClaimTypes.Name)?.Value ??
                user?.Identity?.Name;

            var email =
                user?.FindFirst("email")?.Value ??
                user?.FindFirst(ClaimTypes.Email)?.Value;

            // Get database context
            var dbContext = context.HttpContext.RequestServices
                .GetRequiredService<MovieDbContext>();

            // Find existing user
            var existingUser = await dbContext.UserSnapshots
                .SingleOrDefaultAsync(
                    u => u.Auth0UserId == auth0UserId,
                    context.HttpContext.RequestAborted);

            // Add new user or update existing user
            if (existingUser == null)
            {
                var newUser = new UserSnapshot
                {
                    Auth0UserId = auth0UserId,
                    Name = name,
                    Email = email,
                    LastLoginAtUtc = DateTime.UtcNow
                };

                dbContext.UserSnapshots.Add(newUser);
            }
            else
            {
                existingUser.Name = name;
                existingUser.Email = email;
                existingUser.LastLoginAtUtc = DateTime.UtcNow;
            }

            // Save user information
            await dbContext.SaveChangesAsync(
                context.HttpContext.RequestAborted);
        }
    };
});

// Build the application
var app = builder.Build();

// Configure error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Configure middleware
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Register API controllers
app.MapControllers();

// Register MVC routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Start the application
app.Run();