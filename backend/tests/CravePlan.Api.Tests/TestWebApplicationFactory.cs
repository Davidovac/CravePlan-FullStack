using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CravePlan.Api.Tests;

public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly Action<IServiceCollection>? _configureServices;

    public TestWebApplicationFactory(Action<IServiceCollection>? configureServices = null)
    {
        _configureServices = configureServices;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:PostgreSQL"] = "Host=localhost;Port=5432;Database=test;Username=test;Password=test",
                ["Jwt:SecretKey"] = "testing-secret-key-12345678901234567890",
                ["Jwt:Issuer"] = "craveplan-tests",
                ["Jwt:Audience"] = "craveplan-tests",
                ["Jwt:ExpirationMinutes"] = "60",
                ["Seeding:AdminPassword"] = "Admin@CravePlan1!",
            });
        });

        builder.ConfigureServices(services =>
        {
            var hostedServices = services
                .Where(descriptor => descriptor.ServiceType == typeof(IHostedService))
                .ToArray();

            foreach (var hostedService in hostedServices)
            {
                services.Remove(hostedService);
            }

            _configureServices?.Invoke(services);
        });
    }

    public HttpClient CreateHttpsClient()
    {
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost"),
        });
    }
}