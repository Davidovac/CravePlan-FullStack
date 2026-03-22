using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.Customers;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class CustomersControllerTests
{
    [Fact]
    public async Task GetAll_WithoutAuthentication_ReturnsUnauthorized()
    {
        var customerService = Substitute.For<ICustomerService>();

        await using var factory = CreateFactory(customerService);
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync("/api/customers");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_WithCustomerRole_ReturnsForbidden()
    {
        var customerService = Substitute.For<ICustomerService>();

        await using var factory = CreateFactory(customerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Customer");

        var response = await client.GetAsync("/api/customers");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Administrator_CanExecuteCustomerCrudEndpoints()
    {
        var customerService = Substitute.For<ICustomerService>();
        var customer = new CustomerDto
        {
            Id = Guid.NewGuid(),
            UserId = "user-1",
            CreatedAt = DateTime.UtcNow,
        };
        customerService.GetAllAsync().Returns([customer]);
        customerService.GetByIdAsync(customer.Id).Returns(customer);
        customerService.CreateAsync("user-1").Returns((customer, null as CreateCustomerError?));
        customerService.UpdateAsync(customer.Id, Arg.Any<UpdateCustomerDto>()).Returns(customer);
        customerService.DeleteAsync(customer.Id).Returns(true);

        await using var factory = CreateFactory(customerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "admin-user");

        var listResponse = await client.GetAsync("/api/customers");
        var getByIdResponse = await client.GetAsync($"/api/customers/{customer.Id}");
        var createResponse = await client.PostAsJsonAsync("/api/customers", new { userId = "user-1" });
        var updateResponse = await client.PutAsJsonAsync($"/api/customers/{customer.Id}", new { });
        var deleteResponse = await client.DeleteAsync($"/api/customers/{customer.Id}");

        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getByIdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task GetById_WithMissingCustomer_ReturnsNotFound()
    {
        var customerService = Substitute.For<ICustomerService>();
        customerService.GetByIdAsync(Arg.Any<Guid>()).Returns((CustomerDto?)null);

        await using var factory = CreateFactory(customerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");

        var response = await client.GetAsync($"/api/customers/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static TestWebApplicationFactory CreateFactory(ICustomerService customerService)
    {
        return new TestWebApplicationFactory(services =>
        {
            services.RemoveAll<ICustomerService>();
            services.AddSingleton(customerService);
            services.AddAuthentication(TestAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
            services.PostConfigure<AuthenticationOptions>(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                options.DefaultScheme = TestAuthHandler.SchemeName;
            });
        });
    }
}