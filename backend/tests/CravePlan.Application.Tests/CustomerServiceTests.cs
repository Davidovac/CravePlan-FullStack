using CravePlan.Application.DTOs.Customers;
using CravePlan.Application.Interfaces;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class CustomerServiceTests
{
    private readonly ICustomerRepository _customerRepository = Substitute.For<ICustomerRepository>();
    private readonly IUserService _userService = Substitute.For<IUserService>();

    [Fact]
    public async Task GetAllAsync_ReturnsMappedCustomers()
    {
        var customer = new Customer("user-1");
        var service = CreateService();
        _customerRepository.GetAllAsync().Returns([customer]);

        var result = await service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal(customer.Id, result[0].Id);
        Assert.Equal("user-1", result[0].UserId);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCustomerExists_ReturnsMappedDto()
    {
        var customer = new Customer("user-1");
        var service = CreateService();
        _customerRepository.GetByIdAsync(customer.Id).Returns(customer);

        var result = await service.GetByIdAsync(customer.Id);

        Assert.NotNull(result);
        Assert.Equal(customer.Id, result!.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCustomerDoesNotExist_ReturnsNull()
    {
        var service = CreateService();

        var result = await service.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_WhenUserDoesNotExist_ReturnsUserNotFoundError()
    {
        var service = CreateService();
        _userService.UserExistsAsync("missing-user").Returns(false);

        var result = await service.CreateAsync("missing-user");

        Assert.Null(result.Customer);
        Assert.Equal(CreateCustomerError.UserNotFound, result.Error);
    }

    [Fact]
    public async Task UpdateAsync_WhenCustomerExists_CallsRepositoryAndReturnsCustomer()
    {
        var customer = new Customer("user-1");
        var service = CreateService();
        _customerRepository.GetByIdAsync(customer.Id).Returns(customer);

        var result = await service.UpdateAsync(customer.Id, new UpdateCustomerDto());

        Assert.NotNull(result);
        await _customerRepository.Received(1).UpdateAsync(customer);
    }

    [Fact]
    public async Task DeleteAsync_WhenCustomerExists_DeletesAndReturnsTrue()
    {
        var customer = new Customer("user-1");
        var service = CreateService();
        _customerRepository.GetByIdAsync(customer.Id).Returns(customer);

        var result = await service.DeleteAsync(customer.Id);

        Assert.True(result);
        await _customerRepository.Received(1).DeleteAsync(customer.Id);
    }

    private CustomerService CreateService()
    {
        return new CustomerService(_customerRepository, _userService);
    }
}