using System.Text.Json;

namespace RuleEngineNet10;

public static class JsonOptions
{
    public static readonly JsonSerializerOptions Default = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static readonly JsonSerializerOptions Indented = new()
    {
        WriteIndented = true
    };
}
