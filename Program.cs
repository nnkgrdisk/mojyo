using Mojyo.Lexer;
using Mojyo.Parser;
using Mojyo.Runtime;

string? path = args.Length > 0 ? args[0] : null;
Evaluator? evaluator = evaluator = new Evaluator(); // 统一在这里创建

if (path != null)
{
    string src = File.ReadAllText(path);
    try { Run(src); }
    catch (Exception ex) { Console.WriteLine($"错误：{ex.Message}"); }
}
else
{
    // REPL
    while (true)
    {
        Console.Write("> ");
        string? line = Console.ReadLine();
        if (line == null) break;
        if (string.IsNullOrWhiteSpace(line)) continue;
        if (line.Trim() is "exit" or "quit") break;
        try { Run(line); }
        catch (Exception ex) { Console.WriteLine($"错误：{ex.Message}"); }
    }
}

void Run(string src)
{
    var tokens = new Lexer(src).Tokenize();
    var stmts = new Parser(tokens).Parse();
    evaluator?.Run(stmts);
}