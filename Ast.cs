namespace Mojyo.Parser;

public abstract record Expr;
public abstract record Stmt;

public record NumberLit(double Value) : Expr;
public record StringLit(string Value) : Expr;
public record BoolLit(bool Value) : Expr;
public record Variable(string Name) : Expr;
public record Assign(string Name, Expr Value) : Expr;
public record Binary(Expr Left, Lexer.Token Op, Expr Right) : Expr;
public record Unary(Lexer.Token Op, Expr Right) : Expr;
public record Call(Expr Callee, List<Expr> Args) : Expr;
public record Grouping(Expr Inner) : Expr;

public record LetStmt(string Name, Expr Init) : Stmt;
public record ExprStmt(Expr Expr) : Stmt;
public record PrintStmt(Expr Expr) : Stmt;
public record IfStmt(Expr Cond, Stmt Then, Stmt? Else) : Stmt;
public record WhileStmt(Expr Cond, Stmt Body) : Stmt;
public record BlockStmt(List<Stmt> Stmts) : Stmt;
public record FnStmt(string Name, List<string> Params, List<Stmt> Body) : Stmt;
public record ReturnStmt(Expr? Value) : Stmt;