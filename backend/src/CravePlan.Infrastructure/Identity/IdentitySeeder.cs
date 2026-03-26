using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CravePlan.Infrastructure.Identity;

public sealed class IdentitySeeder : IHostedService
{
    private readonly ILogger<IdentitySeeder> _logger;
    private readonly IConfiguration _configuration;
    private readonly IServiceProvider _serviceProvider;

    public IdentitySeeder(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        ILogger<IdentitySeeder> logger)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var roleName in new[] { "Customer", "Owner", "Administrator" })
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var createRoleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!createRoleResult.Succeeded)
            {
                _logger.LogWarning("Failed to create role {Role}: {Errors}", roleName, string.Join("; ", createRoleResult.Errors.Select(error => error.Description)));
            }
        }

        var adminPassword = _configuration["Seeding:AdminPassword"];
        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            _logger.LogWarning("Skipping administrator account seeding because Seeding:AdminPassword is not configured.");
            return;
        }

        const string adminEmail = "admin@craveplan.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Administrator",
            };

            var createAdminResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (!createAdminResult.Succeeded)
            {
                _logger.LogWarning("Failed to create administrator user: {Errors}", string.Join("; ", createAdminResult.Errors.Select(error => error.Description)));
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, "Administrator"))
        {
            var addRoleResult = await userManager.AddToRoleAsync(adminUser, "Administrator");
            if (!addRoleResult.Succeeded)
            {
                _logger.LogWarning("Failed to assign Administrator role: {Errors}", string.Join("; ", addRoleResult.Errors.Select(error => error.Description)));
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}