namespace RuleEngineNet10;

public sealed record Token(TokenType Type, string Text);

public enum TokenType
{
    Identifier,
    Number,
    String,
    Boolean,
    And,
    Or,
    Not,
    Equal,
    NotEqual,
    GreaterThan,
    GreaterThanOrEqual,
    LessThan,
    LessThanOrEqual,
    LeftParen,
    RightParen,
    End
}
