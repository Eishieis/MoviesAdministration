using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MoviesAdministration.Data;
using MoviesAdministration.Models;
using System;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MovieDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MovieDatabase")));

builder.Services.AddSingleton<MoviesAdministration.Services.BlobStorageService>();

builder.Services.AddAuth0WebAppAuthentication(options =>
{
    options.Domain = builder.Configuration["Auth0:Domain"]!;
    options.ClientId = builder.Configuration["Auth0:ClientId"]!;

    options.Scope = "openid profile email";

    options.OpenIdConnectEvents = new OpenIdConnectEvents
    {
        OnTokenValidated = async context =>
        {
            var user = context.Principal;

            var auth0UserId =
                user?.FindFirst("sub")?.Value ??
                user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(auth0UserId))
            {
                context.Fail("Auth0 user ID was not found.");
                return;
            }

            var name =
                user?.FindFirst("name")?.Value ??
                user?.FindFirst(ClaimTypes.Name)?.Value ??
                user?.Identity?.Name;

            var email =
                user?.FindFirst("email")?.Value ??
                user?.FindFirst(ClaimTypes.Email)?.Value;

            var dbContext = context.HttpContext.RequestServices
                .GetRequiredService<MovieDbContext>();

            var existingUser = await dbContext.UserSnapshots
                .SingleOrDefaultAsync(
                    u => u.Auth0UserId == auth0UserId,
                    context.HttpContext.RequestAborted);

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

            await dbContext.SaveChangesAsync(
                context.HttpContext.RequestAborted);
        }
    };
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

// Register API controllers.
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();