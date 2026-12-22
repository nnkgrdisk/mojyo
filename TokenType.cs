namespace Mojyo.Lexer;

public enum TokenType
{
    // 字面量
    Number, String, Identifier,
    // 关键字
    Let, Print, If, Else, While, Fn, Return, True, False,
    // 运算符
    Plus, Minus, Star, Slash,
    Equals, EqualsEquals, Bang, BangEquals,
    Less, LessEquals, Greater, GreaterEquals,
    // 分隔符
    LParen, RParen, LBrace, RBrace, Comma, Semicolon,
    // 结束
    EOF
}