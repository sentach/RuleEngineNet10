using System.Text.Json.Serialization;

namespace RuleEngineNet10;

public sealed class RuleSet
{
    [JsonPropertyName("reglas")]
    public List<RuleDefinition> Rules { get; init; } = [];
}

public sealed class RuleDefinition
{
    [JsonPropertyName("Nombre")]
    public string Nombre { get; init; } = string.Empty;

    [JsonPropertyName("Condición")]
    public string Condición { get; init; } = string.Empty;

    [JsonPropertyName("Then")]
    public string Then { get; init; } = string.Empty;

    [JsonPropertyName("Else")]
    public string? Else { get; init; }
}
