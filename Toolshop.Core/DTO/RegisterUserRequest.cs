using System.Text.Json.Serialization;

namespace Toolshop.Core.Dto;

public record RegisterUserRequest
{
    [JsonPropertyName("address")]
    public required AddressDto Address { get; init; }
    
    [JsonPropertyName("dob")]
    public DateOnly DateOfBirth { get; init; } 

    [JsonPropertyName("email")]
    public required string Email { get; init; } 

    [JsonPropertyName("first_name")]
    public required string FirstName { get; init; }

    [JsonPropertyName("last_name")]
    public required string LastName { get; init; } 

    [JsonPropertyName("password")]
    public required string Password { get; init; } 

    [JsonPropertyName("phone")]
    public required string Phone { get; init; }
}