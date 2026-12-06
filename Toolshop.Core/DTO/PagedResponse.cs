using System.Text.Json.Serialization;

namespace Toolshop.Core.Dto;

public record PagedResponse<T>
{
    [JsonPropertyName("data")]
    public List<T> Data { get; init; } = new();

    [JsonPropertyName("current_page")]
    public int CurrentPage { get; init; }
    
    [JsonPropertyName("total")]
    public int Total { get; init; }
}