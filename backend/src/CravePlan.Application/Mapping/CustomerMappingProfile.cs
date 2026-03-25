using AutoMapper;
using CravePlan.Application.DTOs.Customers;
using CravePlan.Domain.Entities;

namespace CravePlan.Application.Mapping;

public sealed class CustomerMappingProfile : Profile
{
    public CustomerMappingProfile()
    {
        CreateMap<Customer, CustomerDto>();
    }
}