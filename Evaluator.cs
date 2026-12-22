using Mojyo.Lexer;
using Mojyo.Parser;

namespace Mojyo.Runtime;

public class ReturnSignal : Exception { public object? Value; public ReturnSignal(object? v) => Value = v; }

public class Evaluator
{
    private readonly Environment _global = new();

    public Evaluator()
    {
        _global.Define("print", new NativeFn(args =>
        {
            Console.WriteLine(string.Join(" ", args.Select(Format)));
            return null;
        }));
    }

    private static string Format(object? v) => v switch
    {
        null => "null",
        bool b => b ? "true" : "false",
        double d when d == Math.Floor(d) && !double.IsInfinity(d) => ((long)d).ToString(),
        _ => v.ToString() ?? "null"
    };

    public void Run(List<Stmt> stmts)
    {
        foreach (var s in stmts) Exec(s, _global);
    }

    public static void Exec(Stmt s, Environment env)
    {
        switch (s)
        {
            case LetStmt l: env.Define(l.Name, Eval(l.Init, env)); break;
            case ExprStmt e: Eval(e.Expr, env); break;
            case PrintStmt p: Console.WriteLine(Format(Eval(p.Expr, env))); break;
            case BlockStmt b:
                var child = new Environment(env);
                foreach (var st in b.Stmts) Exec(st, child);
                break;
            case IfStmt i:
                if (IsTruthy(Eval(i.Cond, env))) Exec(i.Then, env);
                else if (i.Else != null) Exec(i.Else, env);
                break;
            case WhileStmt w:
                while (IsTruthy(Eval(w.Cond, env))) Exec(w.Body, env);
                break;
            case FnStmt f:
                env.Define(f.Name, new UserFn(f.Params, f.Body, env));
                break;
            case ReturnStmt r:
                throw new ReturnSignal(r.Value != null ? Eval(r.Value, env) : null);
            default:
                throw new Exception($"未知语句 {s.GetType().Name}");
        }
    }

    public static object? Eval(Expr e, Environment env)
    {
        switch (e)
        {
            case NumberLit n: return n.Value;
            case StringLit s: return s.Value;
            case BoolLit b: return b.Value;
            case Grouping g: return Eval(g.Inner, env);
            case Variable v: return env.Get(v.Name);
            case Assign a:
                var val = Eval(a.Value, env);
                env.Assign(a.Name, val);
                return val;
            case Unary u:
                var r = Eval(u.Right, env);
                if (u.Op.Type == TokenType.Bang) return !IsTruthy(r);
                if (r is double d) return -d;
                throw new Exception($"第 {u.Op.Line} 行：一元 '-' 只能用于数字");
            case Binary b:
                return EvalBinary(b, env);
            case Call c:
                var callee = Eval(c.Callee, env);
                var args = c.Args.Select(a => Eval(a, env)).ToList();
                if (callee is ICallable fn) return fn.Call(args);
                throw new Exception("调用的对象不是函数");
            default:
                throw new Exception($"未知表达式 {e.GetType().Name}");
        }
    }

    private static object? EvalBinary(Binary b, Environment env)
    {
        var l = Eval(b.Left, env);
        var r = Eval(b.Right, env);
        switch (b.Op.Type)
        {
            case TokenType.Plus:
                if (l is double ld && r is double rd) return ld + rd;
                if (l is string || r is string) return Format(l) + Format(r);
                throw new Exception($"第 {b.Op.Line} 行：'+' 操作数类型不匹配");
            case TokenType.Minus: return Num(l, b.Op) - Num(r, b.Op);
            case TokenType.Star: return Num(l, b.Op) * Num(r, b.Op);
            case TokenType.Slash:
                var d = Num(r, b.Op);
                if (d == 0) throw new Exception($"第 {b.Op.Line} 行：除零");
                return Num(l, b.Op) / d;
            case TokenType.EqualsEquals: return Equals(l, r);
            case TokenType.BangEquals: return !Equals(l, r);
            case TokenType.Less: return Num(l, b.Op) < Num(r, b.Op);
            case TokenType.LessEquals: return Num(l, b.Op) <= Num(r, b.Op);
            case TokenType.Greater: return Num(l, b.Op) > Num(r, b.Op);
            case TokenType.GreaterEquals: return Num(l, b.Op) >= Num(r, b.Op);
            default: throw new Exception($"未知运算符 {b.Op.Lexeme}");
        }
    }

    private static double Num(object? v, Token op) =>
        v is double d ? d : throw new Exception($"第 {op.Line} 行：'{op.Lexeme}' 需要数字");

    private static bool IsTruthy(object? v) => v switch
    {
        null => false,
        bool b => b,
        double d => d != 0,
        string s => s.Length > 0,
        _ => true
    };
}

public interface ICallable { object? Call(List<object?> args); }
public record NativeFn(Func<List<object?>, object?> Fn) : ICallable
{
    public object? Call(List<object?> args) => Fn(args);
}
public record UserFn(List<string> Params, List<Stmt> Body, Environment Closure) : ICallable
{
    public object? Call(List<object?> args)
    {
        if (args.Count != Params.Count) throw new Exception($"函数需要 {Params.Count} 个参数，给了 {args.Count}");
        var env = new Environment(Closure);
        for (int i = 0; i < Params.Count; i++) env.Define(Params[i], args[i]);
        try
        {
            var ev = new Evaluator();
            foreach (var s in Body) Evaluator.Exec(s, env);
            return null;
        }
        catch (ReturnSignal r) { return r.Value; }
    }
}