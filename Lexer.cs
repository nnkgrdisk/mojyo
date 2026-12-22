namespace Mojyo.Lexer;

public class Lexer
{
    private readonly string _src;
    private int _pos = 0;
    private int _line = 1;

    public Lexer(string src) => _src = src;

    public List<Token> Tokenize()
    {
        var tokens = new List<Token>();
        while (_pos < _src.Length)
        {
            char c = _src[_pos];

            if (char.IsWhiteSpace(c)) { if (c == '\n') _line++; _pos++; continue; }

            // 注释 // ...
            if (c == '/' && Peek(1) == '/')
            {
                while (_pos < _src.Length && _src[_pos] != '\n') _pos++;
                continue;
            }

            if (char.IsDigit(c)) { tokens.Add(Number()); continue; }
            if (char.IsLetter(c) || c == '_') { tokens.Add(Identifier()); continue; }
            if (c == '"') { tokens.Add(String()); continue; }

            switch (c)
            {
                case '+': tokens.Add(new(TokenType.Plus, "+", null, _line)); _pos++; break;
                case '-': tokens.Add(new(TokenType.Minus, "-", null, _line)); _pos++; break;
                case '*': tokens.Add(new(TokenType.Star, "*", null, _line)); _pos++; break;
                case '/': tokens.Add(new(TokenType.Slash, "/", null, _line)); _pos++; break;
                case '(': tokens.Add(new(TokenType.LParen, "(", null, _line)); _pos++; break;
                case ')': tokens.Add(new(TokenType.RParen, ")", null, _line)); _pos++; break;
                case '{': tokens.Add(new(TokenType.LBrace, "{", null, _line)); _pos++; break;
                case '}': tokens.Add(new(TokenType.RBrace, "}", null, _line)); _pos++; break;
                case ',': tokens.Add(new(TokenType.Comma, ",", null, _line)); _pos++; break;
                case ';': tokens.Add(new(TokenType.Semicolon, ";", null, _line)); _pos++; break;
                case '=':
                    if (Peek(1) == '=') { tokens.Add(new(TokenType.EqualsEquals, "==", null, _line)); _pos += 2; }
                    else { tokens.Add(new(TokenType.Equals, "=", null, _line)); _pos++; }
                    break;
                case '!':
                    if (Peek(1) == '=') { tokens.Add(new(TokenType.BangEquals, "!=", null, _line)); _pos += 2; }
                    else { tokens.Add(new(TokenType.Bang, "!", null, _line)); _pos++; }
                    break;
                case '<':
                    if (Peek(1) == '=') { tokens.Add(new(TokenType.LessEquals, "<=", null, _line)); _pos += 2; }
                    else { tokens.Add(new(TokenType.Less, "<", null, _line)); _pos++; }
                    break;
                case '>':
                    if (Peek(1) == '=') { tokens.Add(new(TokenType.GreaterEquals, ">=", null, _line)); _pos += 2; }
                    else { tokens.Add(new(TokenType.Greater, ">", null, _line)); _pos++; }
                    break;
                default:
                    throw new Exception($"第 {_line} 行：未知字符 '{c}'");
            }
        }
        tokens.Add(new Token(TokenType.EOF, "", null, _line));
        return tokens;
    }

    private char Peek(int offset) => _pos + offset < _src.Length ? _src[_pos + offset] : '\0';

    private Token Number()
    {
        int start = _pos;
        while (_pos < _src.Length && char.IsDigit(_src[_pos])) _pos++;
        if (_pos < _src.Length && _src[_pos] == '.' && char.IsDigit(Peek(1)))
        {
            _pos++;
            while (_pos < _src.Length && char.IsDigit(_src[_pos])) _pos++;
        }
        string text = _src[start.._pos];
        return new(TokenType.Number, text, double.Parse(text), _line);
    }

    private Token Identifier()
    {
        int start = _pos;
        while (_pos < _src.Length && (char.IsLetterOrDigit(_src[_pos]) || _src[_pos] == '_')) _pos++;
        string text = _src[start.._pos];
        var type = text switch
        {
            "let" => TokenType.Let, "print" => TokenType.Print,
            "if" => TokenType.If, "else" => TokenType.Else,
            "while" => TokenType.While, "fn" => TokenType.Fn,
            "return" => TokenType.Return, "true" => TokenType.True,
            "false" => TokenType.False, _ => TokenType.Identifier
        };
        return new(type, text, null, _line);
    }

    private Token String()
    {
        _pos++; // 跳过开头的 "
        int start = _pos;
        while (_pos < _src.Length && _src[_pos] != '"') _pos++;
        if (_pos >= _src.Length) throw new Exception($"第 {_line} 行：字符串未闭合");
        string text = _src[start.._pos];
        _pos++; // 跳过结尾的 "
        return new(TokenType.String, text, text, _line);
    }
}