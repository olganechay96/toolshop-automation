using System.Text.Json.Serialization;

namespace Toolshop.Core.Dto;

public record LoginRequest
{
    [JsonPropertyName("email")]
    public required string Email { get; init; }

    [JsonPropertyName("password")]
    public required string Password { get; init; }
}