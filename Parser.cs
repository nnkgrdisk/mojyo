using Mojyo.Lexer;

namespace Mojyo.Parser;

public class Parser
{
    private readonly List<Token> _tokens;
    private int _pos = 0;

    public Parser(List<Token> tokens) => _tokens = tokens;

    private Token Cur => _tokens[_pos];
    private Token Prev => _tokens[_pos - 1];
    private bool Check(TokenType t) => Cur.Type == t;
    private bool Match(params TokenType[] types)
    {
        foreach (var t in types) if (Check(t)) { _pos++; return true; }
        return false;
    }
    private Token Consume(TokenType t, string msg)
    {
        if (Check(t)) { _pos++; return Prev; }
        throw new Exception($"第 {Cur.Line} 行：{msg}，实际是 '{Cur.Lexeme}'");
    }

    public List<Stmt> Parse()
    {
        var stmts = new List<Stmt>();
        while (!Check(TokenType.EOF)) stmts.Add(Declaration());
        return stmts;
    }

    private Stmt Declaration()
    {
        if (Match(TokenType.Let)) return LetStmt();
        if (Match(TokenType.Fn)) return FnStmt();
        return Statement();
    }

    private Stmt LetStmt()
    {
        var name = Consume(TokenType.Identifier, "期望变量名").Lexeme;
        Consume(TokenType.Equals, "期望 '='");
        var init = Expression();
        Consume(TokenType.Semicolon, "期望 ';'");
        return new LetStmt(name, init);
    }

    private Stmt FnStmt()
    {
        var name = Consume(TokenType.Identifier, "期望函数名").Lexeme;
        Consume(TokenType.LParen, "期望 '('");
        var ps = new List<string>();
        if (!Check(TokenType.RParen))
        {
            do { ps.Add(Consume(TokenType.Identifier, "期望参数名").Lexeme); }
            while (Match(TokenType.Comma));
        }
        Consume(TokenType.RParen, "期望 ')'");
        var body = Block();
        return new FnStmt(name, ps, body);
    }

    private Stmt Statement()
    {
        if (Match(TokenType.Print)) return PrintStmt();
        if (Match(TokenType.If)) return IfStmt();
        if (Match(TokenType.While)) return WhileStmt();
        if (Match(TokenType.Return)) return ReturnStmt();
        if (Check(TokenType.LBrace)) return new BlockStmt(Block());
        return ExprStmt();
    }

        private Stmt PrintStmt()
    {
        var expr = Expression();
        Consume(TokenType.Semicolon, "期望 ';'");
        return new PrintStmt(expr);
    }

    private Stmt ExprStmt()
    {
        var expr = Expression();
        Consume(TokenType.Semicolon, "期望 ';'");
        return new ExprStmt(expr);
    }

    private Stmt IfStmt()
    {
        Consume(TokenType.LParen, "期望 '('");
        var cond = Expression();
        Consume(TokenType.RParen, "期望 ')'");
        var then = Statement();
        Stmt? elseBranch = null;
        if (Match(TokenType.Else)) elseBranch = Statement();
        return new IfStmt(cond, then, elseBranch);
    }

    private Stmt WhileStmt()
    {
        Consume(TokenType.LParen, "期望 '('");
        var cond = Expression();
        Consume(TokenType.RParen, "期望 ')'");
        var body = Statement();
        return new WhileStmt(cond, body);
    }

    private Stmt ReturnStmt()
    {
        Expr? value = null;
        if (!Check(TokenType.Semicolon)) value = Expression();
        Consume(TokenType.Semicolon, "期望 ';'");
        return new ReturnStmt(value);
    }

    // ... PrintStmt/IfStmt/WhileStmt/ReturnStmt/Block 结构类似

    private List<Stmt> Block()
    {
        Consume(TokenType.LBrace, "期望 '{'");
        var list = new List<Stmt>();
        while (!Check(TokenType.RBrace) && !Check(TokenType.EOF)) list.Add(Declaration());
        Consume(TokenType.RBrace, "期望 '}'");
        return list;
    }

    // 表达式优先级：赋值 < 逻辑或 < 相等 < 比较 < 加减 < 乘除 < 一元 < 调用 < 基本
    private Expr Expression() => Assignment();

    private Expr Assignment()
    {
        var expr = Equality();
        if (Match(TokenType.Equals))
        {
            var value = Assignment();
            if (expr is Variable v) return new Assign(v.Name, value);
            throw new Exception($"第 {Prev.Line} 行：无效赋值目标");
        }
        return expr;
    }

    private Expr Equality()
    {
        var expr = Comparison();
        while (Match(TokenType.EqualsEquals, TokenType.BangEquals))
        {
            var op = Prev;
            expr = new Binary(expr, op, Comparison());
        }
        return expr;
    }

    private Expr Comparison()
    {
        var expr = Term();
        while (Match(TokenType.Less, TokenType.LessEquals, TokenType.Greater, TokenType.GreaterEquals))
        {
            var op = Prev;
            expr = new Binary(expr, op, Term());
        }
        return expr;
    }

    private Expr Term()
    {
        var expr = Factor();
        while (Match(TokenType.Plus, TokenType.Minus))
        {
            var op = Prev;
            expr = new Binary(expr, op, Factor());
        }
        return expr;
    }

    private Expr Factor()
    {
        var expr = Unary();
        while (Match(TokenType.Star, TokenType.Slash))
        {
            var op = Prev;
            expr = new Binary(expr, op, Unary());
        }
        return expr;
    }

    private Expr Unary()
    {
        if (Match(TokenType.Bang, TokenType.Minus))
        {
            var op = Prev;
            return new Unary(op, Unary());
        }
        return Call();
    }

    private Expr Call()
    {
        var expr = Primary();
        while (Match(TokenType.LParen))
        {
            var args = new List<Expr>();
            if (!Check(TokenType.RParen))
            {
                do { args.Add(Expression()); } while (Match(TokenType.Comma));
            }
            Consume(TokenType.RParen, "期望 ')'");
            expr = new Call(expr, args);
        }
        return expr;
    }

    private Expr Primary()
    {
        if (Match(TokenType.Number)) return new NumberLit((double)Prev.Literal!);
        if (Match(TokenType.String)) return new StringLit((string)Prev.Literal!);
        if (Match(TokenType.True)) return new BoolLit(true);
        if (Match(TokenType.False)) return new BoolLit(false);
        if (Match(TokenType.Identifier)) return new Variable(Prev.Lexeme);
        if (Match(TokenType.LParen))
        {
            var e = Expression();
            Consume(TokenType.RParen, "期望 ')'");
            return new Grouping(e);
        }
        throw new Exception($"第 {Cur.Line} 行：期望表达式，实际是 '{Cur.Lexeme}'");
    }
}