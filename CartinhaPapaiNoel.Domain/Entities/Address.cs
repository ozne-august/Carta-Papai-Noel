namespace CartinhaPapaiNoel.Domain.Entities;

public class Address
{
    public string Street { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;

    public Address() { }

    public Address(string street, string number, string neighborhood, string city, string state, string zipCode)
    {
        Street = street;
        Number = number;
        Neighborhood = neighborhood;
        City = city;
        State = state;
        ZipCode = zipCode;
        
        ValidateAddress();
    }

    private void ValidateAddress()
    {
        if (string.IsNullOrWhiteSpace(Street))
            throw new ArgumentException("Street is required", nameof(Street));

        if (string.IsNullOrWhiteSpace(Number))
            throw new ArgumentException("Number is required", nameof(Number));

        if (string.IsNullOrWhiteSpace(Neighborhood))
            throw new ArgumentException("Neighborhood is required", nameof(Neighborhood));

        if (string.IsNullOrWhiteSpace(City))
            throw new ArgumentException("City is required", nameof(City));

        if (string.IsNullOrWhiteSpace(State))
            throw new ArgumentException("State is required", nameof(State));

        if (string.IsNullOrWhiteSpace(ZipCode))
            throw new ArgumentException("ZipCode is required", nameof(ZipCode));
    }

    public string GetFullAddress()
    {
        return $"{Street}, {Number}, {Neighborhood}, {City}, {State}, {ZipCode}";
    }
}