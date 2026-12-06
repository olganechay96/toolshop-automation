using System.Text.Json.Serialization;

namespace Toolshop.Core.Dto;

public record AddressDto
{
    [JsonPropertyName("street")]
    public required string Street { get; init; }

    [JsonPropertyName("house_number")]
    public string? HouseNumber { get; init; } 

    [JsonPropertyName("city")]
    public required string City { get; init; } 

    [JsonPropertyName("state")]
    public required string State { get; init; }

    [JsonPropertyName("country")]
    public required string Country { get; init; } 

    [JsonPropertyName("postal_code")]
    public required string PostalCode { get; init; } 
}