using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

using System;

static class Graph
{
    static double scale;
    static int X(double x) { return (int)System.Math.Round(264 + scale * x); }
    static int Y(double y) { return (int)System.Math.Round(264 - scale * y); }

    public static Bitmap Draw(Function F, List<Point> path)
    {
        Bitmap image = new Bitmap(528, 528);

        int step = 1;
        foreach (Point p in path)
            step = Math.Max(step, (int)Math.Ceiling(Math.Max(Math.Abs(p.X), Math.Abs(p.Y)) / 5));
        scale = 40.0 / step;

        double[,] values = new double[505,505];
        double min = double.MaxValue, max = double.MinValue;
        for (int i = 24; i <= 504; i++)
        for (int j = 24; j <= 504; j++)
        {
            double f = F((i - 264) / scale, (264 - j) / scale);
            values[i,j] = f;
            if (double.IsNaN(f) || double.IsInfinity(f)) continue;
            min = Math.Min(min, f);
            max = Math.Max(max, f);
        }

        for (int i = 24; i <= 504; i++)
        for (int j = 24; j <= 504; j++)
        {
            double f = values[i,j];
            if (double.IsNaN(f) || double.IsInfinity(f))
            {
                image.SetPixel(i, j, Color.LightGray);
                continue;
            }
            double ratio = max == min ? 0.5 : (f - min) / (max - min);
            if (double.IsInfinity(max - min))
                ratio = (f/2 - min/2) / (max/2 - min/2);
            int k = (int)(ratio * 20);
            image.SetPixel(i, j, Color.FromArgb(55 + 10*k, 130 + 5*k, 210 - 5*k));
        }
        using (Graphics g = Graphics.FromImage(image))
        using (Pen grid = new Pen(Color.FromArgb(75, Color.White)))
        using (Pen route = new Pen(Color.MidnightBlue, 3))
        using (Pen border = new Pen(Color.White, 2))
        {
            for (int i = -6; i <= 6; i++)
            {
                Pen line = i == 0 ? Pens.DarkSlateGray : grid;
                g.DrawLine(line, X(i*step), 24, X(i*step), 504);
                g.DrawLine(line, 24, Y(i*step), 504, Y(i*step));
                g.DrawString((i*step).ToString(), SystemFonts.DefaultFont, Brushes.Black, X(i*step)-12, 508);
                g.DrawString((i*step).ToString(), SystemFonts.DefaultFont, Brushes.Black, step > 16 ? 25 : 0, Y(i*step)-7);
            }
            g.DrawString("x", SystemFonts.DefaultFont, Brushes.Black, 510, 257);
            g.DrawString("y", SystemFonts.DefaultFont, Brushes.Black, 260, 3);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 1; i < path.Count; i++)
            {
                Point a = path[i-1], b = path[i];
                g.DrawLine(route, X(a.X), Y(a.Y), X(b.X), Y(b.Y));
            }
            Point start = path[0], end = path[path.Count-1];
            g.FillEllipse(Brushes.White, X(start.X)-6, Y(start.Y)-6, 12, 12);
            g.DrawEllipse(route, X(start.X)-6, Y(start.Y)-6, 12, 12);
            g.FillEllipse(Brushes.Crimson, X(end.X)-7, Y(end.Y)-7, 14, 14);
            g.DrawEllipse(border, X(end.X)-7, Y(end.Y)-7, 14, 14);
        }
        return image;
    }
}

