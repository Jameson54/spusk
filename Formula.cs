using System;
using System.Globalization;

public delegate double Function(double x, double y);

class Formula
{
    string text;
    int pos;

    public Function Parse(string input)
    {
        text = input.ToLowerInvariant().Replace(',', '.').Replace('−', '-');
        pos = 0;
        Function f = Sum();
        if (pos != text.Length) throw Error();
        return f;
    }

    FormatException Error()
    {
        return new FormatException("Проверьте формулу около позиции " + (pos + 1) + ". Умножение пишите через *.");
    }

    bool Take(char c)
    {
        while (pos < text.Length && char.IsWhiteSpace(text[pos])) pos++;
        if (pos == text.Length || text[pos] != c) return false;
        pos++;
        return true;
    }

    Function Sum()
    {
        Function f = Product();
        while (Take('+') || Take('-'))
        {
            char op = text[pos-1];
            Function a = f, b = Product();
            f = (x,y) => op == '+' ? a(x,y) + b(x,y) : a(x,y) - b(x,y);
        }
        return f;
    }

    Function Product()
    {
        Function f = Power();
        while (Take('*') || Take('/'))
        {
            char op = text[pos-1];
            Function a = f, b = Power();
            f = (x,y) => op == '*' ? a(x,y) * b(x,y) : a(x,y) / b(x,y);
        }
        return f;
    }

    Function Power()
    {
        if (Take('+')) return Power();
        if (Take('-'))
        {
            Function value = Power();
            return (x,y) => -value(x,y);
        }
        Function a = Atom();
        if (!Take('^')) return a;
        Function b = Power();
        return (x,y) => Math.Pow(a(x,y), b(x,y));
    }

    Function Brackets()
    {
        Function f = Sum();
        if (!Take(')')) throw Error();
        return f;
    }

    Function Atom()
    {
        if (Take('(')) return Brackets();
        int start = pos;
        while (pos < text.Length && (char.IsDigit(text[pos]) || text[pos] == '.')) pos++;
        if (pos > start)
        {
            double number = double.Parse(text.Substring(start, pos-start), CultureInfo.InvariantCulture);
            return (x,y) => number;
        }

        while (pos < text.Length && char.IsLetter(text[pos])) pos++;
        string name = text.Substring(start, pos-start);
        if (name == "x") return (x,y) => x;
        if (name == "y") return (x,y) => y;
        if (name == "pi") return (x,y) => Math.PI;
        if (name == "e") return (x,y) => Math.E;
        if (!Take('(')) throw Error();
        Function arg = Brackets();
        switch (name)
        {
            case "sin": return (x,y) => Math.Sin(arg(x,y));
            case "cos": return (x,y) => Math.Cos(arg(x,y));
            case "tan": return (x,y) => Math.Tan(arg(x,y));
            case "sqrt": return (x,y) => Math.Sqrt(arg(x,y));
            case "abs": return (x,y) => Math.Abs(arg(x,y));
            case "exp": return (x,y) => Math.Exp(arg(x,y));
            case "ln": case "log": return (x,y) => Math.Log(arg(x,y));
            default: throw new FormatException("Неизвестная функция " + name);
        }
    }
}
