namespace RuleEngineNet10;

public static class Tokenizer
{
    public static List<Token> Tokenize(string input)
    {
        var tokens = new List<Token>();
        var i = 0;

        while (i < input.Length)
        {
            var c = input[i];

            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            if (c == '(')
            {
                tokens.Add(new Token(TokenType.LeftParen, "("));
                i++;
                continue;
            }

            if (c == ')')
            {
                tokens.Add(new Token(TokenType.RightParen, ")"));
                i++;
                continue;
            }

            if (c == '>' || c == '<' || c == '=' || c == '!')
            {
                var next = i + 1 < input.Length ? input[i + 1] : '\0';
                var text = (next == '=') ? $"{c}{next}" : c.ToString();
                tokens.Add(text switch
                {
                    ">" => new Token(TokenType.GreaterThan, text),
                    ">=" => new Token(TokenType.GreaterThanOrEqual, text),
                    "<" => new Token(TokenType.LessThan, text),
                    "<=" => new Token(TokenType.LessThanOrEqual, text),
                    "==" => new Token(TokenType.Equal, text),
                    "!=" => new Token(TokenType.NotEqual, text),
                    _ => throw new InvalidOperationException($"Operador inválido: '{c}'. Usa == para igualdad.")
                });
                i += text.Length;
                continue;
            }

            if (char.IsDigit(c) || (c == '-' && i + 1 < input.Length && char.IsDigit(input[i + 1])))
            {
                var start = i;
                i++;
                while (i < input.Length && (char.IsDigit(input[i]) || input[i] == '.'))
                {
                    i++;
                }
                tokens.Add(new Token(TokenType.Number, input[start..i]));
                continue;
            }

            if (c == '"' || c == '\'')
            {
                var quote = c;
                var start = ++i;
                while (i < input.Length && input[i] != quote)
                {
                    i++;
                }
                if (i >= input.Length)
                {
                    throw new InvalidOperationException("Literal string sin cerrar.");
                }
                tokens.Add(new Token(TokenType.String, input[start..i]));
                i++;
                continue;
            }

            if (char.IsLetter(c) || c == '_')
            {
                var start = i;
                i++;
                while (i < input.Length && (char.IsLetterOrDigit(input[i]) || input[i] == '_'))
                {
                    i++;
                }
                var text = input[start..i];
                var lower = text.ToLowerInvariant();
                tokens.Add(lower switch
                {
                    "and" => new Token(TokenType.And, text),
                    "or" => new Token(TokenType.Or, text),
                    "not" => new Token(TokenType.Not, text),
                    "true" or "false" => new Token(TokenType.Boolean, lower),
                    _ => new Token(TokenType.Identifier, text)
                });
                continue;
            }

            throw new InvalidOperationException($"Carácter no soportado en expresión: '{c}'.");
        }

        tokens.Add(new Token(TokenType.End, string.Empty));
        return tokens;
    }
}
