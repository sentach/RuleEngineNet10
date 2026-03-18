using System.Globalization;
using System.Text.Json.Nodes;

namespace RuleEngineNet10;

public static class ExpressionEvaluator
{
    public static bool EvaluateCondition(string expression, JsonObject context)
    {
        var parser = new Parser(expression, context);
        var result = parser.ParseExpression();
        parser.EnsureEnd();
        return ToBoolean(result);
    }

    private static bool ToBoolean(object? value)
    {
        return value switch
        {
            null => false,
            bool b => b,
            string s when bool.TryParse(s, out var parsed) => parsed,
            string s => !string.IsNullOrWhiteSpace(s),
            decimal d => d != 0,
            int i => i != 0,
            long l => l != 0,
            double dd => Math.Abs(dd) > double.Epsilon,
            _ => throw new InvalidOperationException($"No se puede convertir a booleano el valor '{value}'.")
        };
    }

    private sealed class Parser
    {
        private readonly List<Token> _tokens;
        private readonly JsonObject _context;
        private int _position;

        public Parser(string expression, JsonObject context)
        {
            _tokens = Tokenizer.Tokenize(expression);
            _context = context;
        }

        public object? ParseExpression() => ParseOr();

        public void EnsureEnd()
        {
            if (Current.Type != TokenType.End)
            {
                throw new InvalidOperationException($"Token inesperado: '{Current.Text}'.");
            }
        }

        private object? ParseOr()
        {
            var left = ParseAnd();
            while (Match(TokenType.Or))
            {
                var right = ParseAnd();
                left = ToBoolean(left) || ToBoolean(right);
            }
            return left;
        }

        private object? ParseAnd()
        {
            var left = ParseNot();
            while (Match(TokenType.And))
            {
                var right = ParseNot();
                left = ToBoolean(left) && ToBoolean(right);
            }
            return left;
        }

        private object? ParseNot()
        {
            if (Match(TokenType.Not))
            {
                return !ToBoolean(ParseNot());
            }
            return ParseComparison();
        }

        private object? ParseComparison()
        {
            var left = ParsePrimary();

            while (Current.Type is TokenType.Equal or TokenType.NotEqual or TokenType.GreaterThan or TokenType.GreaterThanOrEqual or TokenType.LessThan or TokenType.LessThanOrEqual)
            {
                var op = Current;
                Advance();
                var right = ParsePrimary();
                left = Compare(left, right, op.Type);
            }

            return left;
        }

        private object? ParsePrimary()
        {
            if (Match(TokenType.LeftParen))
            {
                var inner = ParseExpression();
                Expect(TokenType.RightParen);
                return inner;
            }

            if (Current.Type == TokenType.Number)
            {
                var token = Current;
                Advance();
                return decimal.Parse(token.Text, NumberStyles.Any, CultureInfo.InvariantCulture);
            }

            if (Current.Type == TokenType.String)
            {
                var token = Current;
                Advance();
                return token.Text;
            }

            if (Current.Type == TokenType.Boolean)
            {
                var token = Current;
                Advance();
                return bool.Parse(token.Text);
            }

            if (Current.Type == TokenType.Identifier)
            {
                var token = Current;
                Advance();
                return ResolveIdentifier(token.Text);
            }

            throw new InvalidOperationException($"Token inesperado: '{Current.Text}'.");
        }

        private object? ResolveIdentifier(string name)
        {
            if (_context.TryGetPropertyValue(name, out var node))
            {
                return node switch
                {
                    null => null,
                    JsonValue value => ExtractJsonValue(value),
                    _ => node.ToJsonString()
                };
            }

            throw new MissingVariableException(name);
        }

        private static object? ExtractJsonValue(JsonValue value)
        {
            if (value.TryGetValue<bool>(out var boolValue)) return boolValue;
            if (value.TryGetValue<int>(out var intValue)) return intValue;
            if (value.TryGetValue<long>(out var longValue)) return longValue;
            if (value.TryGetValue<decimal>(out var decimalValue)) return decimalValue;
            if (value.TryGetValue<double>(out var doubleValue)) return doubleValue;
            if (value.TryGetValue<string>(out var stringValue)) return stringValue;
            return value.ToJsonString();
        }

        private static bool Compare(object? left, object? right, TokenType op)
        {
            if (TryConvertToDecimal(left, out var leftNumber) && TryConvertToDecimal(right, out var rightNumber))
            {
                return op switch
                {
                    TokenType.Equal => leftNumber == rightNumber,
                    TokenType.NotEqual => leftNumber != rightNumber,
                    TokenType.GreaterThan => leftNumber > rightNumber,
                    TokenType.GreaterThanOrEqual => leftNumber >= rightNumber,
                    TokenType.LessThan => leftNumber < rightNumber,
                    TokenType.LessThanOrEqual => leftNumber <= rightNumber,
                    _ => throw new InvalidOperationException("Operador numérico no soportado.")
                };
            }

            if (left is bool leftBool && right is bool rightBool)
            {
                return op switch
                {
                    TokenType.Equal => leftBool == rightBool,
                    TokenType.NotEqual => leftBool != rightBool,
                    _ => throw new InvalidOperationException("Solo se permiten == y != para booleanos.")
                };
            }

            var leftText = left?.ToString() ?? string.Empty;
            var rightText = right?.ToString() ?? string.Empty;
            var comparison = string.Compare(leftText, rightText, StringComparison.OrdinalIgnoreCase);

            return op switch
            {
                TokenType.Equal => comparison == 0,
                TokenType.NotEqual => comparison != 0,
                TokenType.GreaterThan => comparison > 0,
                TokenType.GreaterThanOrEqual => comparison >= 0,
                TokenType.LessThan => comparison < 0,
                TokenType.LessThanOrEqual => comparison <= 0,
                _ => throw new InvalidOperationException("Operador no soportado.")
            };
        }

        private static bool TryConvertToDecimal(object? value, out decimal result)
        {
            switch (value)
            {
                case decimal d:
                    result = d;
                    return true;
                case int i:
                    result = i;
                    return true;
                case long l:
                    result = l;
                    return true;
                case double db:
                    result = (decimal)db;
                    return true;
                case string s when decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed):
                    result = parsed;
                    return true;
                default:
                    result = default;
                    return false;
            }
        }

        private bool Match(TokenType type)
        {
            if (Current.Type != type)
            {
                return false;
            }

            Advance();
            return true;
        }

        private void Expect(TokenType type)
        {
            if (!Match(type))
            {
                throw new InvalidOperationException($"Se esperaba {type} pero se encontró '{Current.Text}'.");
            }
        }

        private Token Current => _tokens[_position];

        private void Advance()
        {
            if (_position < _tokens.Count - 1)
            {
                _position++;
            }
        }
    }
}
