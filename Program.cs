using System.Text.Json;
using System.Text.Json.Nodes;
using RuleEngineNet10;

if (args.Length < 2)
{
    Console.WriteLine("Uso:");
    Console.WriteLine("  dotnet run -- rules.json input.json");
    return;
}

var rulesPath = args[0];
var inputPath = args[1];

var rulesJson = await File.ReadAllTextAsync(rulesPath);
var inputJson = await File.ReadAllTextAsync(inputPath);

var ruleSet = JsonSerializer.Deserialize<RuleSet>(rulesJson, JsonOptions.Default)
              ?? throw new InvalidOperationException("No se pudo deserializar el archivo de reglas.");

var inputNode = JsonNode.Parse(inputJson)
               ?? throw new InvalidOperationException("No se pudo parsear el JSON de entrada.");

if (inputNode is not JsonObject inputObject)
{
    throw new InvalidOperationException("El JSON de entrada debe ser un objeto JSON.");
}

var engine = new RuleEngine();
var result = engine.Execute(ruleSet, inputObject);

var output = result.ToJsonString(JsonOptions.Indented);
Console.WriteLine(output);
