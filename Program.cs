using System;
using System.Drawing;
using System.Windows.Forms;

class Program : Form
{
    NumericUpDown x, y, epsilon;
    RadioButton maximum;
    TextBox formula = new TextBox();
    Label result;
    PictureBox graph = new PictureBox();

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new Program());
    }

    Program()
    {
        Text = "Метод покоординатного спуска";
        ClientSize = new Size(800, 640);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.White;
        ForeColor = Color.FromArgb(25, 45, 70);

        Label title = AddLabel("f(x, y) =", 20, 12);
        formula.SetBounds(108, 13, 660, 30);
        formula.MaxLength = 200;
        formula.Font = new Font(Font.FontFamily, 12);
        Controls.Add(formula);
        AddLabel("Операции   +   −   *   /   ^   ( )      Функции   sin, cos, tan, sqrt, abs, ln, exp      Константы   pi, e", 24, 49);
        AddLabel("Что найти?", 24, 200);
        title.Font = new Font(Font.FontFamily, 15, FontStyle.Bold);
        AddLabel("Начальная точка", 24, 84);
        AddLabel("x", 24, 111);
        AddLabel("y", 142, 111);
        x = Input(44, 108, -1000, 1000, 1, 0.1m, 2);
        y = Input(162, 108, -1000, 1000, -1, 0.1m, 2);
        AddLabel("Точность ε", 24, 158);
        epsilon = Input(140, 155, 0.0001m, 0.1m, 0.001m, 0.0001m, 4);
        epsilon.Width = 108;

        var minimum = new RadioButton { Text = "Минимум", Left = 24, Top = 231, Checked = true };
        maximum = new RadioButton { Text = "Максимум", Left = 142, Top = 231, Width = 112 };
        Controls.Add(minimum);
        Controls.Add(maximum);

        var button = new Button { Text = "Найти", Left = 24, Top = 276, Width = 224,
            Height = 40, BackColor = Color.Teal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        button.Click += Calculate;
        Controls.Add(button);
        AcceptButton = button;

        result = AddLabel("", 24, 340);
        result.Font = new Font(Font.FontFamily, 11);
        AddLabel("○  Начальная точка", 24, 510);
        AddLabel("●  Найденная точка", 24, 538).ForeColor = Color.Crimson;
        graph.SetBounds(268, 76, 528, 528);
        Controls.Add(graph);
        AddLabel("Синий — низкие значения функции, жёлтый — высокие", 338, 604);
        result.AutoSize = false;
        result.Size = new Size(240, 164);
        result.Text = "Введите формулу и нажмите «Найти».";
        formula.TextChanged += ClearResult;
        maximum.CheckedChanged += ClearResult;
        x.ValueChanged += ClearResult;
        y.ValueChanged += ClearResult;
        epsilon.ValueChanged += ClearResult;
        ActiveControl = formula;
    }

    void ClearResult(object sender, EventArgs e)
    {
        result.Text = "";
        Image old = graph.Image;
        graph.Image = null;
        if (old != null) old.Dispose();
    }

    void Calculate(object sender, EventArgs e)
    {
        ClearResult(null, e);
        try
        {
            Function f = new Formula().Parse(formula.Text);
            var path = Method.Find(f, (double)x.Value, (double)y.Value,
                                   (double)epsilon.Value, maximum.Checked);
            Point p = path[path.Count - 1];
            result.Text = (maximum.Checked ? "Локальный максимум" : "Локальный минимум")
                + "\n\nx = " + p.X.ToString("F4") + "\ny = " + p.Y.ToString("F4")
                + "\nf(x, y) = " + f(p.X, p.Y).ToString("G8")
                + "\nШагов: " + (path.Count - 1);
    
            graph.Image = Graph.Draw(f, path);
        }
        catch (FormatException error) { result.Text = error.Message; }
        catch (ArithmeticException error) { result.Text = error.Message; }
    }

    Label AddLabel(string text, int left, int top)
    {
        var label = new Label { Text = text, Left = left, Top = top, AutoSize = true };
        Controls.Add(label);
        return label;
    }

    NumericUpDown Input(int left, int top, decimal min, decimal max,
                        decimal value, decimal step, int digits)
    {
        var input = new NumericUpDown { Left = left, Top = top, Width = 86,
            Minimum = min, Maximum = max, Value = value, Increment = step, DecimalPlaces = digits };
        Controls.Add(input);
        return input;
    }
}

