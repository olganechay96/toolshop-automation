using System.Text.Json.Serialization;

namespace Toolshop.Core.Api;

public record ErrorResponse
{
    [JsonPropertyName("message")]
    public string Message { get; init; } = "";
}