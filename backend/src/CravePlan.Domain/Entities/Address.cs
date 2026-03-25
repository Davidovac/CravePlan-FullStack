namespace CravePlan.Domain.Entities;

public sealed class Address
{
    public string StreetAndNumber { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public string PostalCode { get; private set; } = string.Empty;

    public string FormattedAddress { get; private set; } = string.Empty;

    private Address()
    {
    }

    public Address(string streetAndNumber, string city, string postalCode, string formattedAddress)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(streetAndNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(city);
        ArgumentException.ThrowIfNullOrWhiteSpace(postalCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(formattedAddress);

        StreetAndNumber = streetAndNumber;
        City = city;
        PostalCode = postalCode;
        FormattedAddress = formattedAddress;
    }
}