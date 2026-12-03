namespace Toolshop.Core;

public record class TestSettings
{
    public string BaseUrl { get; init; } = "";
    public bool Headless { get; init; } = true;
    public int ActionTimeoutMs {get;set;}
    public int ExpectTimeoutMs {get;set;}

}
