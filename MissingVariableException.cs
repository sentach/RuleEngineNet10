namespace RuleEngineNet10;

public sealed class MissingVariableException : InvalidOperationException
{
    public string VariableName { get; }

    public MissingVariableException(string variableName)
        : base($"La variable '{variableName}' no existe en el contexto.")
    {
        VariableName = variableName;
    }
}
