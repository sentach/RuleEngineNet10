using System.Text.Json.Nodes;

namespace RuleEngineNet10;

public static class ActionExecutor
{
    public static void Execute(string actionBlock, JsonObject context)
    {
        var statements = actionBlock
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var statement in statements)
        {
            var parts = statement.Split('=', 2, StringSplitOptions.TrimEntries);
            if (parts.Length != 2)
            {
                throw new InvalidOperationException($"Acción inválida: '{statement}'. Formato esperado: variable=valor");
            }

            var variableName = parts[0];
            var rawValue = parts[1];
            context[variableName] = ToJsonValue(rawValue, context);
        }
    }

    private static JsonNode? ToJsonValue(string rawValue, JsonObject context)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return null;
        }

        if ((rawValue.StartsWith('"') && rawValue.EndsWith('"')) || (rawValue.StartsWith('\'') && rawValue.EndsWith('\'')))
        {
            return JsonValue.Create(rawValue[1..^1]);
        }

        if (bool.TryParse(rawValue, out var boolValue))
        {
            return JsonValue.Create(boolValue);
        }

        if (decimal.TryParse(rawValue, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var numberValue))
        {
            return JsonValue.Create(numberValue);
        }

        if (rawValue.Equals("null", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        if (context.TryGetPropertyValue(rawValue, out var existingValue))
        {
            return existingValue?.DeepClone();
        }

        return JsonValue.Create(rawValue);
    }
}
