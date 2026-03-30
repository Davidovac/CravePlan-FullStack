using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.Auth;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class AuthControllerTests
{
    [Fact]
    public async Task Register_WithValidPayload_ReturnsOkAndSetsCookie()
    {
        var authService = Substitute.For<IAuthService>();
        authService.RegisterAsync(Arg.Any<RegisterRequestDto>()).Returns(new AuthResultDto
        {
            Success = true,
            UserId = "user-1",
            Email = "jane@example.com",
            Roles = ["Customer"],
            Token = "jwt-token",
        });

        await using var factory = CreateFactory(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton(authService);
        });
        using var client = factory.CreateHttpsClient();

        var response = await client.PostAsJsonAsync("/api/auth/register", new
        {
            firstName = "Jane",
            lastName = "Doe",
            phoneNumber = "+38160123456",
            email = "jane@example.com",
            password = "SecurePass1!",
            confirmPassword = "SecurePass1!",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), value => value.Contains("accessToken=jwt-token", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Register_WithPasswordMismatch_ReturnsBadRequest()
    {
        var authService = Substitute.For<IAuthService>();
        authService.RegisterAsync(Arg.Is<RegisterRequestDto>(dto => dto.Password != dto.ConfirmPassword)).Returns(new AuthResultDto
        {
            Success = false,
            Errors = ["Passwords do not match."],
        });

        await using var factory = CreateFactory(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton(authService);
        });
        using var client = factory.CreateHttpsClient();

        var response = await client.PostAsJsonAsync("/api/auth/register", new
        {
            firstName = "Jane",
            lastName = "Doe",
            email = "jane@example.com",
            password = "SecurePass1!",
            confirmPassword = "OtherPass1!",
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithEmptyFields_ReturnsUnprocessableEntity()
    {
        var authService = Substitute.For<IAuthService>();

        await using var factory = CreateFactory(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton(authService);
        });
        using var client = factory.CreateHttpsClient();

        var response = await client.PostAsJsonAsync("/api/auth/register", new
        {
            firstName = "",
            lastName = "",
            phoneNumber = "",
            email = "",
            password = "",
            confirmPassword = "",
        });

        Assert.Equal((HttpStatusCode)422, response.StatusCode);
        await authService.DidNotReceiveWithAnyArgs().RegisterAsync(default!);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsOkAndSetsCookie()
    {
        var authService = Substitute.For<IAuthService>();
        authService.LoginAsync(Arg.Any<LoginRequestDto>()).Returns(new AuthResultDto
        {
            Success = true,
            UserId = "user-1",
            Email = "jane@example.com",
            Roles = ["Customer"],
            Token = "jwt-token",
        });

        await using var factory = CreateFactory(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton(authService);
        });
        using var client = factory.CreateHttpsClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "jane@example.com",
            password = "SecurePass1!",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), value => value.Contains("accessToken=jwt-token", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        var authService = Substitute.For<IAuthService>();
        authService.LoginAsync(Arg.Any<LoginRequestDto>()).Returns(new AuthResultDto
        {
            Success = false,
            Errors = ["Invalid email or password."],
        });

        await using var factory = CreateFactory(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton(authService);
        });
        using var client = factory.CreateHttpsClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "jane@example.com",
            password = "bad-password",
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_ClearsCookie()
    {
        var authService = Substitute.For<IAuthService>();

        await using var factory = CreateFactory(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton(authService);
        });
        using var client = factory.CreateHttpsClient();

        var response = await client.PostAsync("/api/auth/logout", content: null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), value => value.Contains("accessToken=", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetCurrentUser_WithAuthenticatedRequest_ReturnsOk()
    {
        var authService = Substitute.For<IAuthService>();

        await using var factory = CreateFactory(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton(authService);
            services.AddAuthentication(TestAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
            services.PostConfigure<AuthenticationOptions>(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                options.DefaultScheme = TestAuthHandler.SchemeName;
            });
        });
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Customer");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "user-1");

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<CurrentUserResponse>();
        Assert.NotNull(payload);
        Assert.Equal("user-1", payload!.UserId);
        Assert.Equal("user-1@example.com", payload.Email);
        Assert.Equal(["Customer"], payload.Roles);
    }

    [Fact]
    public async Task GetCurrentUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        var authService = Substitute.For<IAuthService>();

        await using var factory = CreateFactory(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton(authService);
            services.AddAuthentication(TestAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
            services.PostConfigure<AuthenticationOptions>(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                options.DefaultScheme = TestAuthHandler.SchemeName;
            });
        });
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static TestWebApplicationFactory CreateFactory(Action<IServiceCollection> configureServices)
    {
        return new TestWebApplicationFactory(configureServices);
    }

    private sealed class CurrentUserResponse
    {
        public string UserId { get; init; } = string.Empty;

        public string Email { get; init; } = string.Empty;

        public IReadOnlyList<string>? Roles { get; init; } = [];
    }
}