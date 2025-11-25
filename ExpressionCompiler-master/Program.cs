using System;
using System.Collections.Generic;
using System.Linq;

namespace ExpressionCompiler
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("🧮 Компилятор арифметических выражений");
            Console.WriteLine("======================================");
            Console.WriteLine("Поддерживаемые операции: +, -, *, /, (), унарный минус");
            Console.WriteLine("Пример: 2+(-5)*(7-8)");
            Console.WriteLine("\nВведите выражение или 'exit' для выхода:");

            while (true)
            {
                Console.Write("\n> ");
                string input = Console.ReadLine();

                if (input?.ToLower() == "exit")
                    break;

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                try
                {
                    double result = EvaluateExpression(input);
                    Console.WriteLine($"✅ Результат: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Ошибка: {ex.Message}");
                }
            }
        }

        static double EvaluateExpression(string expression)
        {
            // Удаляем пробелы
            expression = new string(expression.Where(c => !char.IsWhiteSpace(c)).ToArray());

            var tokens = Tokenize(expression);
            var rpn = ConvertToRPN(tokens);
            return EvaluateRPN(rpn);
        }

        static List<string> Tokenize(string expression)
        {
            var tokens = new List<string>();
            string current = "";

            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];

                if (char.IsDigit(c) || c == '.')
                {
                    current += c;
                }
                else
                {
                    if (!string.IsNullOrEmpty(current))
                    {
                        tokens.Add(current);
                        current = "";
                    }

                    // Обработка унарного минуса
                    if (c == '-' && (tokens.Count == 0 || tokens.Last() == "(" || IsOperator(tokens.Last())))
                    {
                        tokens.Add("0");
                        tokens.Add("-");
                    }
                    else
                    {
                        tokens.Add(c.ToString());
                    }
                }
            }

            if (!string.IsNullOrEmpty(current))
            {
                tokens.Add(current);
            }

            return tokens;
        }

        static List<string> ConvertToRPN(List<string> tokens)
        {
            var output = new List<string>();
            var operators = new Stack<string>();

            var precedence = new Dictionary<string, int>
            {
                { "+", 1 }, { "-", 1 },
                { "*", 2 }, { "/", 2 }
            };

            foreach (var token in tokens)
            {
                if (double.TryParse(token, out _))
                {
                    output.Add(token);
                }
                else if (token == "(")
                {
                    operators.Push(token);
                }
                else if (token == ")")
                {
                    while (operators.Count > 0 && operators.Peek() != "(")
                    {
                        output.Add(operators.Pop());
                    }
                    if (operators.Count == 0)
                        throw new Exception("Несбалансированные скобки");
                    operators.Pop(); // Удаляем "("
                }
                else if (precedence.ContainsKey(token))
                {
                    while (operators.Count > 0 && operators.Peek() != "("
                           && precedence.ContainsKey(operators.Peek())
                           && precedence[operators.Peek()] >= precedence[token])
                    {
                        output.Add(operators.Pop());
                    }
                    operators.Push(token);
                }
                else
                {
                    throw new Exception($"Неизвестный токен: {token}");
                }
            }

            while (operators.Count > 0)
            {
                if (operators.Peek() == "(")
                    throw new Exception("Несбалансированные скобки");
                output.Add(operators.Pop());
            }

            return output;
        }

        static double EvaluateRPN(List<string> rpn)
        {
            var stack = new Stack<double>();

            foreach (var token in rpn)
            {
                if (double.TryParse(token, out double number))
                {
                    stack.Push(number);
                }
                else
                {
                    if (stack.Count < 2)
                        throw new Exception("Недостаточно операндов");

                    double b = stack.Pop();
                    double a = stack.Pop();

                    switch (token)
                    {
                        case "+": stack.Push(a + b); break;
                        case "-": stack.Push(a - b); break;
                        case "*": stack.Push(a * b); break;
                        case "/":
                            if (b == 0) throw new Exception("Деление на ноль");
                            stack.Push(a / b);
                            break;
                        default: throw new Exception($"Неизвестный оператор: {token}");
                    }
                }
            }

            if (stack.Count != 1)
                throw new Exception("Ошибка в выражении");

            return stack.Pop();
        }

        static bool IsOperator(string token)
        {
            return token == "+" || token == "-" || token == "*" || token == "/";
        }
    }
}