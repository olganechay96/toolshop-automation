using System.Text.Json.Serialization;

namespace Toolshop.Core.Dto;

public record ErrorResponse
{
    [JsonPropertyName("message")]
    public string Message { get; init; } = "";
}