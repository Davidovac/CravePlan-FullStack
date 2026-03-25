namespace CravePlan.Application.DTOs.Restaurants;

public sealed class AddressDto
{
    public string StreetAndNumber { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public string PostalCode { get; init; } = string.Empty;

    public string FormattedAddress { get; init; } = string.Empty;
}