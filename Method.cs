using System;
using System.Collections.Generic;

public static class Method
{
    static bool Better(double next, double current, bool maximum)
    {
        if (maximum) return next > current;
        return next < current;
    }

    public static List<Point> Find(Function F, double x, double y, double epsilon, bool maximum)
    {
        if (double.IsNaN(F(x,y)) || double.IsInfinity(F(x,y)))
            throw new ArithmeticException("В начальной точке функция не определена.");
        var path = new List<Point>();
        path.Add(new Point(x, y));
        double h = 1;

        while (h >= epsilon)
        {
            if (path.Count > 10000 || double.IsInfinity(F(x,y)))
                throw new ArithmeticException("Поиск не сошёлся. Проверьте функцию и выбранный режим.");
            double oldX = x, oldY = y;

            if (Better(F(x + h, y), F(x, y), maximum))
                x += h;
            else if (Better(F(x - h, y), F(x, y), maximum))
                x -= h;

            if (x != oldX) path.Add(new Point(x, y));

            if (Better(F(x, y + h), F(x, y), maximum))
                y += h;
            else if (Better(F(x, y - h), F(x, y), maximum))
                y -= h;

            if (y != oldY) path.Add(new Point(x, y));

            if (x == oldX && y == oldY) h /= 2;
        }
        return path;
    }
}

public class Point
{
    public double X, Y;

    public Point(double x, double y)
    {
        X = x;
        Y = y;
    }
}

