using System;
using System.Collections.Generic;
using System.Globalization;

public class LambdaCalculator
{
    private class BinaryOperation
    {
        public Func<double, double, double> Execute;
        public int Priority;
        public bool RightAssociative;
    }

    private enum TokenKind
    {
        Number,
        Name,
        Operator,
        LeftParen,
        RightParen,
        End
    }

    private class Token
    {
        public TokenKind Kind;
        public double Value;
        public char Symbol;
        public string Text;
    }

    private const int UnaryPriority = 3;

    private readonly Dictionary<char, BinaryOperation> operations = new Dictionary<char, BinaryOperation>();
    private readonly Dictionary<string, Func<double, double>> functions =
        new Dictionary<string, Func<double, double>>(StringComparer.OrdinalIgnoreCase);

    private List<Token> tokens;
    private int position;

    public LambdaCalculator()
    {
        RegisterOperation('+', (a, b) => a + b, 1);
        RegisterOperation('-', (a, b) => a - b, 1);
        RegisterOperation('*', (a, b) => a * b, 2);
        RegisterOperation('/', (a, b) =>
        {
            if (b == 0)
                throw new DivideByZeroException("Деление на ноль");
            return a / b;
        }, 2);
        RegisterOperation('%', (a, b) =>
        {
            if (b == 0)
                throw new DivideByZeroException("Деление на ноль");
            return a % b;
        }, 2);
        RegisterOperation('^', (a, b) => Math.Pow(a, b), 3, true);

        RegisterFunction("sin", x => Math.Sin(x * Math.PI / 180));
        RegisterFunction("cos", x => Math.Cos(x * Math.PI / 180));
        RegisterFunction("tan", x => Math.Tan(x * Math.PI / 180));
        RegisterFunction("sqrt", x =>
        {
            if (x < 0)
                throw new ArgumentException("Корень из отрицательного числа");
            return Math.Sqrt(x);
        });
        RegisterFunction("abs", x => Math.Abs(x));
        RegisterFunction("exp", x => Math.Exp(x));
        RegisterFunction("ln", x =>
        {
            if (x <= 0)
                throw new ArgumentException("Логарифм определен только для положительных чисел");
            return Math.Log(x);
        });
        RegisterFunction("log", x =>
        {
            if (x <= 0)
                throw new ArgumentException("Логарифм определен только для положительных чисел");
            return Math.Log10(x);
        });
    }

    public void RegisterOperation(char symbol, Func<double, double, double> operation, int priority, bool rightAssociative = false)
    {
        if (operation == null)
            throw new ArgumentNullException(nameof(operation));
        if (char.IsLetterOrDigit(symbol) || char.IsWhiteSpace(symbol) || symbol == '(' || symbol == ')' || symbol == '.')
            throw new ArgumentException("Недопустимый символ операции: '" + symbol + "'");
        if (priority < 1)
            throw new ArgumentException("Приоритет должен быть не меньше 1");

        operations[symbol] = new BinaryOperation
        {
            Execute = operation,
            Priority = priority,
            RightAssociative = rightAssociative
        };
    }

    public void RegisterFunction(string name, Func<double, double> function)
    {
        if (string.IsNullOrEmpty(name) || !Array.TrueForAll(name.ToCharArray(), char.IsLetter))
            throw new ArgumentException("Имя функции должно состоять только из букв");
        if (function == null)
            throw new ArgumentNullException(nameof(function));

        functions[name] = function;
    }

    public double Calculate(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
            throw new ArgumentException("Пустое выражение");

        tokens = Tokenize(expression);
        position = 0;

        double result = ParseExpression(0);

        if (Current.Kind != TokenKind.End)
            throw new FormatException("Лишние символы в выражении");

        return result;
    }

    private Token Current
    {
        get { return tokens[position]; }
    }

    private List<Token> Tokenize(string text)
    {
        List<Token> result = new List<Token>();
        int i = 0;

        while (i < text.Length)
        {
            char c = text[i];

            if (char.IsWhiteSpace(c))
            {
                i++;
            }
            else if (char.IsDigit(c) || c == '.')
            {
                int start = i;
                while (i < text.Length && (char.IsDigit(text[i]) || text[i] == '.'))
                    i++;

                string number = text.Substring(start, i - start);
                double value;
                if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                    throw new FormatException("Некорректное число: " + number);

                result.Add(new Token { Kind = TokenKind.Number, Value = value, Text = number });
            }
            else if (char.IsLetter(c))
            {
                int start = i;
                while (i < text.Length && char.IsLetter(text[i]))
                    i++;

                result.Add(new Token { Kind = TokenKind.Name, Text = text.Substring(start, i - start) });
            }
            else if (c == '(')
            {
                result.Add(new Token { Kind = TokenKind.LeftParen, Text = "(" });
                i++;
            }
            else if (c == ')')
            {
                result.Add(new Token { Kind = TokenKind.RightParen, Text = ")" });
                i++;
            }
            else if (operations.ContainsKey(c))
            {
                result.Add(new Token { Kind = TokenKind.Operator, Symbol = c, Text = c.ToString() });
                i++;
            }
            else
            {
                throw new FormatException("Неизвестный символ: '" + c + "'");
            }
        }

        result.Add(new Token { Kind = TokenKind.End, Text = "конец выражения" });
        return result;
    }

    private double ParseExpression(int minPriority)
    {
        double left = ParseOperand();

        while (Current.Kind == TokenKind.Operator)
        {
            BinaryOperation operation = operations[Current.Symbol];
            if (operation.Priority < minPriority)
                break;

            position++;

            int nextPriority = operation.RightAssociative ? operation.Priority : operation.Priority + 1;
            double right = ParseExpression(nextPriority);
            left = operation.Execute(left, right);
        }

        return left;
    }

    private double ParseOperand()
    {
        Token token = Current;

        switch (token.Kind)
        {
            case TokenKind.Number:
                position++;
                return token.Value;

            case TokenKind.LeftParen:
                position++;
                return ParseInsideParentheses();

            case TokenKind.Operator:
                if (token.Symbol == '-')
                {
                    position++;
                    return -ParseExpression(UnaryPriority);
                }
                if (token.Symbol == '+')
                {
                    position++;
                    return ParseExpression(UnaryPriority);
                }
                throw new FormatException("Неожиданная операция '" + token.Symbol + "'");

            case TokenKind.Name:
                Func<double, double> function;
                if (!functions.TryGetValue(token.Text, out function))
                    throw new FormatException("Неизвестная функция: " + token.Text);

                position++;

                if (Current.Kind == TokenKind.LeftParen)
                {
                    position++;
                    return function(ParseInsideParentheses());
                }

                return function(ParseExpression(UnaryPriority));

            default:
                throw new FormatException("Ожидалось число или выражение, найдено: " + token.Text);
        }
    }

    private double ParseInsideParentheses()
    {
        double value = ParseExpression(0);

        if (Current.Kind != TokenKind.RightParen)
            throw new FormatException("Ожидалась закрывающая скобка");

        position++;
        return value;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        LambdaCalculator calculator = new LambdaCalculator();

        calculator.RegisterOperation('#', (a, b) => Math.Max(a, b), 2);
        calculator.RegisterFunction("cube", x => x * x * x);

        string[] expressions =
        {
            "5 + 3",
            "2 + 3 * 4",
            "(2 + 3) * 4",
            "10 / 4 - 1",
            "17 % 5",
            "2 ^ 3 ^ 2",
            "-2 ^ 2",
            "2 * -3",
            "sin 30",
            "cos 60 + sin 30",
            "sqrt 16",
            "sqrt 16 + 9",
            "sqrt(16 + 9)",
            "2 * sin(30) ^ 2",
            "3 # 8 + 1",
            "cube 3",
            "((1 + 2) * (3 + 4)) / 7",
            "5 / 0",
            "2 + * 3",
            "(2 + 3",
            "sqrt -4",
            "7 $ 2",
            "foo 5"
        };

        foreach (string expression in expressions)
        {
            try
            {
                double result = calculator.Calculate(expression);
                Console.WriteLine(expression + " = " + Math.Round(result, 10).ToString(CultureInfo.InvariantCulture));
            }
            catch (Exception ex)
            {
                Console.WriteLine(expression + " -> ошибка: " + ex.Message);
            }
        }

        Console.WriteLine();
        Console.WriteLine("Введите выражение (пустая строка - выход):");

        while (true)
        {
            string line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                break;

            try
            {
                double result = calculator.Calculate(line);
                Console.WriteLine("= " + Math.Round(result, 10).ToString(CultureInfo.InvariantCulture));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}