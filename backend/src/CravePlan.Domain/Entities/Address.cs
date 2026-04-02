namespace CravePlan.Domain.Entities;

public sealed class Address
{
    public string StreetAndNumber { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public string PostalCode { get; private set; } = string.Empty;

    public string FormattedAddress
    {
        get
        {
            var cityPostal = $"{City} {PostalCode}".Trim();
            return string.Join(", ", new[] { StreetAndNumber, cityPostal }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }
    }

    private Address()
    {
    }

    public Address(string streetAndNumber, string city, string postalCode)
    {
        StreetAndNumber = streetAndNumber.Trim();
        City = city.Trim();
        PostalCode = postalCode.Trim();
    }
}