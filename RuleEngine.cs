using System.Text.Json.Nodes;

namespace RuleEngineNet10;

public sealed class RuleEngine
{
    public JsonObject Execute(RuleSet ruleSet, JsonObject input)
    {
        var workingMemory = (JsonObject)input.DeepClone();

        foreach (var rule in ruleSet.Rules)
        {
            if (string.IsNullOrWhiteSpace(rule.Condición))
            {
                continue;
            }

            try
            {
                var conditionResult = ExpressionEvaluator.EvaluateCondition(rule.Condición, workingMemory);
                var action = conditionResult ? rule.Then : rule.Else;

                if (!string.IsNullOrWhiteSpace(action))
                {
                    ActionExecutor.Execute(action!, workingMemory);
                }
            }
            catch (MissingVariableException)
            {
                continue;
            }
        }

        return workingMemory;
    }
}
