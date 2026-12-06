using System.Text.Json.Serialization;

namespace Toolshop.Core.Dto;

public record ProductDto
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; } 
    
    [JsonPropertyName("price")]
    public decimal Price { get; init; }
}