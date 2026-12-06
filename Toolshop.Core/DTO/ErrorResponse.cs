using System.Text.Json.Serialization;

namespace Toolshop.Core.Dto;

public record ErrorResponse
{
    [JsonPropertyName("message")]
    public required string Message { get; init; }
}