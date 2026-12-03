namespace Toolshop.Core;

public record class TestSettings
{
    public string BaseUrl { get; init; } = "";
    public bool Headless { get; init; } = true;
    public int ActionTimeoutMs { get; init; }
    public int ExpectTimeoutMs { get; init; }
}
