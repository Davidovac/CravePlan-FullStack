using System;
using AutoMapper;
using CravePlan.Application.DTOs.Customers;
using CravePlan.Application.Interfaces;
using CravePlan.Application.Mapping;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class CustomerServiceTests
{
    private readonly IMapper _mapper = CreateMapper();
    private readonly ICustomerRepository _customerRepository = Substitute.For<ICustomerRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IUserService _userService = Substitute.For<IUserService>();

    public CustomerServiceTests()
    {
        _unitOfWork.Customers.Returns(_customerRepository);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedCustomers()
    {
        var customer = new Customer("user-1");
        var service = CreateService();
        _unitOfWork.Customers.GetAllAsync().Returns([customer]);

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
        _unitOfWork.Customers.GetByIdAsync(customer.Id).Returns(customer);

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
    public async Task CreateAsync_WhenUserDoesNotExist_ThrowsNotFoundException()
    {
        var service = CreateService();
        _userService.UserExistsAsync("missing-user").Returns(false);

        var action = () => service.CreateAsync("missing-user");

        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task CreateAsync_WhenCustomerIsCreated_CommitsOnce()
    {
        var service = CreateService();
        var customer = new Customer("user-1");
        _userService.UserExistsAsync("user-1").Returns(true);
        _unitOfWork.Customers.GetByUserIdAsync("user-1").Returns((Customer?)null);
        _unitOfWork.Customers.AddAsync(Arg.Any<Customer>()).Returns(customer);

        var result = await service.CreateAsync("user-1");

        Assert.NotNull(result);
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task UpdateAsync_WhenCustomerExists_CallsRepositoryAndReturnsCustomer()
    {
        var customer = new Customer("user-1");
        var service = CreateService();
        _unitOfWork.Customers.GetByIdAsync(customer.Id).Returns(customer);

        var result = await service.UpdateAsync(customer.Id, new UpdateCustomerDto());

        Assert.NotNull(result);
        await _unitOfWork.Customers.Received(1).UpdateAsync(customer);
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task DeleteAsync_WhenCustomerExists_DeletesAndReturnsTrue()
    {
        var customer = new Customer("user-1");
        var service = CreateService();
        _unitOfWork.Customers.GetByIdAsync(customer.Id).Returns(customer);

        var result = await service.DeleteAsync(customer.Id);

        Assert.True(result);
        await _unitOfWork.Customers.Received(1).DeleteAsync(customer.Id);
        await _unitOfWork.Received(1).CommitAsync();
    }

    private CustomerService CreateService()
    {
        return new CustomerService(_unitOfWork, _userService, _mapper);
    }

    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(CustomerMappingProfile).Assembly);
            // or: cfg.AddProfile<CustomerMappingProfile>();
        }, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        return config.CreateMapper();
    }
}