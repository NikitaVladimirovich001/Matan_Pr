using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Lab5Equations
{
    public partial class Form1 : Form
    {
        // Коэффициенты уравнения f(x) = b*sin(x) + a*x^2 + d*x + c (вводит пользователь)
        private double a, d, b, c;

        // Фиксированные параметры (по заданию)
        private const double XFrom = -5;     // левая граница поиска корней
        private const double XTo = 5;        // правая граница поиска корней
        private const double Step = 0.5;     // шаг отделения корней
        private const double Eps1 = 0.01;    // точность дихотомии, 10^-2
        private const double Eps2 = 0.001;   // точность хорд и Ньютона, 10^-3

        private List<double[]> intervals = new List<double[]>();
        private bool ready = false;                    // есть ли расчёт

        public Form1()
        {
            InitializeComponent();

            // При изменении данных старые результаты убираются
            TextBox[] boxes = { txtB, txtA, txtD, txtC };
            foreach (TextBox box in boxes)
                box.TextChanged += (s, e) => { ClearResults(); UpdateEquation(); };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetupGrid(dgvRoots, "№", "Левый конец", "Правый конец", "f(лев)", "f(прав)");
            SetupGrid(dgvDih, "n", "a", "b", "c", "f(c)", "b − a");
            SetupGrid(dgvChord, "n", "a", "b", "x", "f(x)", "|Δx|");
            SetupGrid(dgvNewton, "n", "x", "f(x)", "f'(x)", "x новое", "|Δx|");

            foreach (Panel card in new[] { cardDih, cardChord, cardNewton })
            {
                card.Paint += (s, pe) =>
                {
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(74, 124, 214)))
                        pe.Graphics.FillRectangle(brush, 0, 0, ((Panel)s).Width, 5);
                };
                card.Invalidate();
            }

            lblFixed.Text =
                "Отрезок: [" + XFrom + "; " + XTo + "]\n" +
                "Шаг отделения: " + Step.ToString("0.###") + "\n" +
                "ε дихотомии: 10⁻² (" + Eps1.ToString("0.####") + ")\n" +
                "ε хорд и Ньютона: 10⁻³ (" + Eps2.ToString("0.####") + ")";

            LoadDefaultData();
        }

        private void SetupGrid(DataGridView grid, params string[] headers)
        {
            Color light = Color.FromArgb(214, 230, 253);

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = light;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 35;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor = light;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = light;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 208, 250);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 255);

            for (int i = 0; i < headers.Length; i++)
            {
                grid.Columns.Add("col" + i, headers[i]);
                grid.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            grid.Columns[0].FillWeight = 40;
        }

        // Значения по умолчанию: вариант 6, sin x + x^2 - 2 = 0
        private void LoadDefaultData()
        {
            txtA.Text = "1";
            txtD.Text = "0";
            txtB.Text = "1";
            txtC.Text = "-2";
            ClearResults();
            UpdateEquation();
        }


        // Показывает уравнение в том виде, как оно записано в задании
        private void UpdateEquation()
        {
            double eb, ea, ed, ec;
            if (!TryNum(txtB, out eb) || !TryNum(txtA, out ea) ||
                !TryNum(txtD, out ed) || !TryNum(txtC, out ec))
            {
                lblEquation.Text = "введите числа во все поля";
                return;
            }

            string text = "";
            text = AddTerm(text, eb, "sin x");
            text = AddTerm(text, ea, "x²");
            text = AddTerm(text, ed, "x");
            text = AddConst(text, ec);
            if (text == "") text = "0";
            lblEquation.Text = text + " = 0";
        }

        private bool TryNum(TextBox box, out double value)
        {
            return double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.Float,
                                   CultureInfo.InvariantCulture, out value);
        }

        private string Num(double value)
        {
            return Math.Abs(value).ToString("0.###", CultureInfo.InvariantCulture).Replace('.', ',');
        }

        private string AddTerm(string text, double coef, string name)
        {
            if (coef == 0) return text;
            string num = Math.Abs(coef) == 1 ? "" : Num(coef);
            string body = (num != "" && name == "sin x") ? num + " " + name : num + name;
            if (text == "") return (coef < 0 ? "−" : "") + body;
            return text + (coef < 0 ? " − " : " + ") + body;
        }

        private string AddConst(string text, double value)
        {
            if (value == 0) return text;
            if (text == "") return (value < 0 ? "−" : "") + Num(value);
            return text + (value < 0 ? " − " : " + ") + Num(value);
        }

        private void ClearResults()
        {
            ready = false;
            intervals.Clear();
            cmbRoot.Items.Clear();
            dgvRoots.Rows.Clear();
            ClearMethods();
        }

        private void ClearMethods()
        {
            valDih.Text = "—";
            valChord.Text = "—";
            valNewton.Text = "—";
            dgvDih.Rows.Clear();
            dgvChord.Rows.Clear();
            dgvNewton.Rows.Clear();
            picGraph.Invalidate();
        }

        // Функция и её производные
        private double Func(double x)
        {
            return b * Math.Sin(x) + a * x * x + d * x + c;
        }

        private double Deriv(double x)
        {
            return b * Math.Cos(x) + 2 * a * x + d;
        }

        private double Deriv2(double x)
        {
            return 2 * a - b * Math.Sin(x);
        }

        private string Fmt(double value)
        {
            return value.ToString("0.000000");
        }

        private bool Read(TextBox box, out double value)
        {
            string text = box.Text.Trim().Replace(',', '.');
            bool ok = double.TryParse(text, NumberStyles.Float,
                                      CultureInfo.InvariantCulture, out value);
            ok = ok && !double.IsNaN(value) && !double.IsInfinity(value);
            if (!ok)
            {
                ShowError("Введите число в выделенное поле.");
                box.Focus();
                box.SelectAll();
            }
            return ok;
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            ClearResults();

            if (!Read(txtB, out b) || !Read(txtA, out a) || !Read(txtD, out d) || !Read(txtC, out c))
                return;

            ready = true;
            FindIntervals();

            if (intervals.Count == 0)
            {
                picGraph.Invalidate();
                ShowError("На отрезке [" + XFrom + "; " + XTo + "] корни не найдены.");
                return;
            }

            cmbRoot.SelectedIndex = 0;   // запускает расчёт методов
        }

        // Этап 1: отделение корней по смене знака
        private void FindIntervals()
        {
            int n = (int)Math.Ceiling((XTo - XFrom) / Step - 1e-9);

            for (int i = 0; i < n; i++)
            {
                double left = XFrom + i * Step;
                double right = Math.Min(left + Step, XTo);
                double fl = Func(left);
                double fr = Func(right);

                if (fl == 0 || fl * fr < 0 || (i == n - 1 && fr == 0))
                {
                    intervals.Add(new double[] { left, right });
                    int number = intervals.Count;
                    dgvRoots.Rows.Add(number, Fmt(left), Fmt(right), Fmt(fl), Fmt(fr));
                    cmbRoot.Items.Add("Корень " + number + ":  [" +
                                      left.ToString("0.###") + "; " +
                                      right.ToString("0.###") + "]");
                }
            }
        }

        // Этап 2: уточнение выбранного корня
        private void cmbRoot_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = cmbRoot.SelectedIndex;
            if (!ready || index < 0) return;

            ClearMethods();
            double left = intervals[index][0];
            double right = intervals[index][1];

            Dichotomy(left, right);
            Chords(left, right);
            Newton(left, right);
        }

        private void Dichotomy(double left, double right)
        {
            int n = 0;
            while (right - left > Eps1 && n < 100)
            {
                n++;
                double mid = (left + right) / 2;
                dgvDih.Rows.Add(n, Fmt(left), Fmt(right), Fmt(mid),
                                Fmt(Func(mid)), Fmt(right - left));

                if (Func(left) * Func(mid) <= 0)
                    right = mid;
                else
                    left = mid;
            }
            valDih.Text = Fmt((left + right) / 2);
        }

        private void Chords(double left, double right)
        {
            double previous = double.NaN;

            for (int n = 1; n <= 1000; n++)
            {
                double fl = Func(left);
                double fr = Func(right);
                double x = left - fl * (right - left) / (fr - fl);
                double fx = Func(x);
                double delta = Math.Abs(x - previous);

                dgvChord.Rows.Add(n, Fmt(left), Fmt(right), Fmt(x), Fmt(fx),
                                  n == 1 ? "—" : Fmt(delta));

                if (fx == 0 || delta <= Eps2)
                {
                    valChord.Text = Fmt(x);
                    return;
                }

                if (fl * fx <= 0)
                    right = x;
                else
                    left = x;

                previous = x;
            }
            valChord.Text = "нет сходимости";
        }

        private void Newton(double left, double right)
        {
            // Начальная точка: там, где f(x)·f''(x) > 0
            double x;
            if (Func(left) == 0) x = left;
            else if (Func(left) * Deriv2(left) > 0) x = left;
            else if (Func(right) * Deriv2(right) > 0) x = right;
            else x = (left + right) / 2;

            for (int n = 1; n <= 100; n++)
            {
                double fx = Func(x);
                double df = Deriv(x);

                if (Math.Abs(df) < 1e-12) break;

                double next = x - fx / df;
                double delta = Math.Abs(next - x);
                dgvNewton.Rows.Add(n, Fmt(x), Fmt(fx), Fmt(df), Fmt(next), Fmt(delta));
                x = next;

                if (delta <= Eps2)
                {
                    if (x >= left - Eps2 && x <= right + Eps2)
                    {
                        valNewton.Text = Fmt(x);
                        return;
                    }
                    break;
                }
            }
            valNewton.Text = "нет сходимости";
        }

        // Построение графика
        private void picGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            if (!ready)
            {
                g.DrawString("Нажмите «Рассчитать»", Font, Brushes.Gray, 20, 20);
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;

            int m = 45;                                  // отступ
            int w = picGraph.ClientSize.Width - 2 * m;
            int h = picGraph.ClientSize.Height - 2 * m;
            int count = 500;

            double[] ys = new double[count + 1];
            double min = 0, max = 0;

            for (int i = 0; i <= count; i++)
            {
                ys[i] = Func(XFrom + (XTo - XFrom) * i / count);
                min = Math.Min(min, ys[i]);
                max = Math.Max(max, ys[i]);
            }
            if (max - min < 1e-9) max = min + 1;

            System.Func<double, float> px = x => (float)(m + (x - XFrom) / (XTo - XFrom) * w);
            System.Func<double, float> py = y => (float)(m + (max - y) / (max - min) * h);

            // Сетка и подписи
            using (Pen grid = new Pen(Color.FromArgb(220, 232, 250)))
            {
                for (int i = 0; i <= 10; i++)
                {
                    double x = XFrom + (XTo - XFrom) * i / 10;
                    double y = min + (max - min) * i / 10;
                    g.DrawLine(grid, px(x), m, px(x), m + h);
                    g.DrawLine(grid, m, py(y), m + w, py(y));
                    g.DrawString(x.ToString("0.##"), Font, Brushes.DimGray, px(x) - 12, m + h + 5);
                    g.DrawString(y.ToString("0.#"), Font, Brushes.DimGray, 3, py(y) - 9);
                }
            }

            // Оси
            g.DrawLine(Pens.Black, m, py(0), m + w, py(0));
            if (XFrom <= 0 && XTo >= 0)
                g.DrawLine(Pens.Black, px(0), m, px(0), m + h);

            // Кривая
            PointF[] points = new PointF[count + 1];
            for (int i = 0; i <= count; i++)
                points[i] = new PointF(px(XFrom + (XTo - XFrom) * i / count), py(ys[i]));

            using (Pen curve = new Pen(Color.FromArgb(74, 124, 214), 2.5f))
                g.DrawLines(curve, points);

            // Корни: выбранный красный, остальные синие
            for (int i = 0; i < intervals.Count; i++)
            {
                double left = intervals[i][0];
                double right = intervals[i][1];
                for (int j = 0; j < 40; j++)
                {
                    double mid = (left + right) / 2;
                    if (Func(left) * Func(mid) <= 0) right = mid;
                    else left = mid;
                }

                Brush brush = i == cmbRoot.SelectedIndex ? Brushes.Red : Brushes.Navy;
                g.FillEllipse(brush, px(left) - 5, py(0) - 5, 10, 10);
                g.DrawString(left.ToString("0.###"), Font, brush, px(left) - 20, py(0) - 25);
            }

            g.DrawString("y = f(x)", Font, Brushes.Navy, m, 10);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            LoadDefaultData();
        }
    }
}