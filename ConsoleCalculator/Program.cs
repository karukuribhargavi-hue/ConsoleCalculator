using System;

namespace ConsoleCalculator
{
    class Program
    {
        static double memory = 0;
        static double lastResult = 0;

        static void Main(string[] args)
        {
            Console.Title = "Calculator - Console App";
            PrintHeader();

            while (true)
            {
                Console.WriteLine("\n" + new string('─', 40));
                Console.WriteLine("  Enter expression (e.g. 5 + 3) or command:");
                Console.WriteLine("  Commands: sqrt, sq, inv, mem, mc, mr, ms, history, cls, exit");
                Console.Write("\n  > ");

                string input = Console.ReadLine()?.Trim().ToLower();

                if (string.IsNullOrEmpty(input)) continue;

                if (input == "exit") break;
                if (input == "cls") { Console.Clear(); PrintHeader(); continue; }

                HandleInput(input);
            }

            Console.WriteLine("\n  Goodbye! Press any key to exit...");
            Console.ReadKey();
        }

        static void PrintHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║        .NET CONSOLE CALCULATOR        ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.ResetColor();
        }

        static void HandleInput(string input)
        {
            try
            {
                // Special commands
                switch (input)
                {
                    case "mem":
                    case "mr":
                        PrintResult($"Memory Recall: {memory}");
                        return;
                    case "mc":
                        memory = 0;
                        PrintInfo("Memory cleared.");
                        return;
                    case "ms":
                        memory = lastResult;
                        PrintInfo($"Memory stored: {memory}");
                        return;
                }

                // Functions: sqrt, sq, inv
                if (input.StartsWith("sqrt"))
                {
                    double val = ParseValueAfterKeyword(input, "sqrt");
                    if (val < 0) { PrintError("Cannot take square root of negative number."); return; }
                    double res = Math.Sqrt(val);
                    PrintResult($"√{val} = {FormatNumber(res)}");
                    lastResult = res;
                    return;
                }

                if (input.StartsWith("sq"))
                {
                    double val = ParseValueAfterKeyword(input, "sq");
                    double res = val * val;
                    PrintResult($"{val}² = {FormatNumber(res)}");
                    lastResult = res;
                    return;
                }

                if (input.StartsWith("inv"))
                {
                    double val = ParseValueAfterKeyword(input, "inv");
                    if (val == 0) { PrintError("Cannot divide by zero."); return; }
                    double res = 1.0 / val;
                    PrintResult($"1/{val} = {FormatNumber(res)}");
                    lastResult = res;
                    return;
                }

                // Standard arithmetic: number operator number
                double result = EvaluateExpression(input, out string expression);
                PrintResult($"{expression} = {FormatNumber(result)}");
                lastResult = result;
            }
            catch (DivideByZeroException)
            {
                PrintError("Error: Division by zero!");
            }
            catch (Exception ex)
            {
                PrintError($"Invalid input: {ex.Message}");
            }
        }

        static double EvaluateExpression(string input, out string expression)
        {
            // Support: +, -, *, /, %, ^
            string[] operators = { "+", "-", "*", "/", "%", "^" };
            string foundOp = null;
            int opIndex = -1;

            // Find operator (search from right for +/- to respect order)
            for (int i = input.Length - 1; i >= 0; i--)
            {
                char c = input[i];
                if ((c == '+' || c == '-') && i > 0)
                {
                    foundOp = c.ToString();
                    opIndex = i;
                    break;
                }
            }

            if (foundOp == null)
            {
                foreach (string op in new[] { "*", "/", "%", "^" })
                {
                    int idx = input.IndexOf(op);
                    if (idx > 0) { foundOp = op; opIndex = idx; break; }
                }
            }

            if (foundOp == null || opIndex < 1)
                throw new Exception("Could not parse expression. Use format: number operator number (e.g. 5 + 3)");

            string leftStr = input.Substring(0, opIndex).Trim();
            string rightStr = input.Substring(opIndex + 1).Trim();

            if (!double.TryParse(leftStr, out double left))
                throw new Exception($"Invalid number: {leftStr}");
            if (!double.TryParse(rightStr, out double right))
                throw new Exception($"Invalid number: {rightStr}");

            string opSymbol = foundOp == "*" ? "×" : foundOp == "/" ? "÷" : foundOp;
            expression = $"{left} {opSymbol} {right}";

            return foundOp switch
            {
                "+" => left + right,
                "-" => left - right,
                "*" => left * right,
                "/" => right == 0 ? throw new DivideByZeroException() : left / right,
                "%" => left % right,
                "^" => Math.Pow(left, right),
                _ => throw new Exception("Unknown operator")
            };
        }

        static double ParseValueAfterKeyword(string input, string keyword)
        {
            string numStr = input.Replace(keyword, "").Trim();
            if (string.IsNullOrEmpty(numStr))
                return lastResult;
            if (!double.TryParse(numStr, out double val))
                throw new Exception($"Invalid number: {numStr}");
            return val;
        }

        static string FormatNumber(double value)
        {
            if (double.IsNaN(value)) return "NaN";
            if (double.IsInfinity(value)) return "Infinity";
            return value == Math.Floor(value) ? value.ToString("N0") : Math.Round(value, 10).ToString("G");
        }

        static void PrintResult(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  ✔  {msg}");
            Console.ResetColor();
        }

        static void PrintError(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  ✘  {msg}");
            Console.ResetColor();
        }

        static void PrintInfo(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n  ℹ  {msg}");
            Console.ResetColor();
        }
    }
}
