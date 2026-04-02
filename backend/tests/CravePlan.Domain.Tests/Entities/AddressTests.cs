using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Tests.Entities;

public sealed class AddressTests
{
    [Fact]
    public void FormattedAddress_WithAllFieldsPresent_ComposesStreetCityAndPostalCode()
    {
        var address = new Address("Street 1", "Belgrade", "11000");

        Assert.Equal("Street 1, Belgrade 11000", address.FormattedAddress);
    }

    [Fact]
    public void FormattedAddress_WithEmptyPostalCode_OmitsTrailingWhitespace()
    {
        var address = new Address("Street 1", "Belgrade", "");

        Assert.Equal("Street 1, Belgrade", address.FormattedAddress);
    }

    [Fact]
    public void FormattedAddress_WithEmptyStreet_OmitsLeadingComma()
    {
        var address = new Address("", "Belgrade", "11000");

        Assert.Equal("Belgrade 11000", address.FormattedAddress);
    }

    [Fact]
    public void FormattedAddress_WithAllFieldsEmpty_ReturnsEmptyString()
    {
        var address = new Address("", "", "");

        Assert.Equal(string.Empty, address.FormattedAddress);
    }
}