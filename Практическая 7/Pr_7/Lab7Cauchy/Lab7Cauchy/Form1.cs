using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Lab7Cauchy
{
    public partial class Form1 : Form
    {
        private double N, x0, y0, xn;
        private int n;

        // Решения для графика
        private double[] euler, euler2, improved, runge;

        public Form1()
        {
            InitializeComponent();

            foreach (TextBox box in new[] { txtN, txtX0, txtY0, txtXn, txtCount })
                box.TextChanged += (s, e) => ClearResults();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (Panel card in new[] { cardInput, cardGraph, cardTables })
            {
                card.Paint += Card_Paint;
                card.Invalidate();
            }

            SetupGrid(dgvSummary, "k", "x", "Эйлер (n)", "Эйлер (2n)",
                      "Рунге", "Улучш. Эйлер", "РК-3");
            SetupGrid(dgvEuler, "k", "x", "y", "f(x, y)", "y следующее");
            SetupGrid(dgvEuler2, "k", "x", "y", "f(x, y)", "y следующее");
            SetupGrid(dgvImproved, "k", "x", "y", "y½", "f(x½, y½)", "y следующее");
            SetupGrid(dgvRunge, "k", "x", "y", "K1", "K2", "K3", "y следующее");

            LoadDefaultData();
        }

        // Скруглённые углы карточек
        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            int size = 28;
            Rectangle r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath round = new GraphicsPath())
            {
                round.AddArc(r.Left, r.Top, size, size, 180, 90);
                round.AddArc(r.Right - size, r.Top, size, size, 270, 90);
                round.AddArc(r.Right - size, r.Bottom - size, size, size, 0, 90);
                round.AddArc(r.Left, r.Bottom - size, size, size, 90, 90);
                round.CloseFigure();

                // Закрашиваем углы цветом формы
                using (GraphicsPath corners = new GraphicsPath(FillMode.Alternate))
                using (SolidBrush brush = new SolidBrush(BackColor))
                {
                    corners.AddRectangle(new Rectangle(-1, -1, p.Width + 2, p.Height + 2));
                    corners.AddPath(round, false);
                    e.Graphics.FillPath(brush, corners);
                }

                using (Pen pen = new Pen(Color.FromArgb(222, 222, 240)))
                    e.Graphics.DrawPath(pen, round);
            }
        }

        private void SetupGrid(DataGridView grid, params string[] headers)
        {
            Color lavender = Color.FromArgb(240, 238, 253);

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = lavender;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor = lavender;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = lavender;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(94, 76, 190);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 208, 250);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.RowTemplate.Height = 28;

            for (int i = 0; i < headers.Length; i++)
            {
                grid.Columns.Add("col" + i, headers[i]);
                grid.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            grid.Columns[0].FillWeight = 40;
        }

        private void LoadDefaultData()
        {
            txtN.Text = "6";
            txtX0.Text = "0";
            txtY0.Text = "1";
            txtXn.Text = "1";
            txtCount.Text = "5";
            ClearResults();
        }

        private void ClearResults()
        {
            euler = euler2 = improved = runge = null;
            foreach (DataGridView grid in new[] { dgvSummary, dgvEuler, dgvEuler2,
                                                  dgvImproved, dgvRunge })
                grid.Rows.Clear();
            lblResult.Text = "Пока нет расчёта";
            picGraph.Invalidate();
        }

        // Правая часть уравнения
        private double Func(double x, double y)
        {
            return 10 * Math.Sqrt(y) + Math.Sin(x / N);
        }

        private string Fmt(double value)
        {
            return value.ToString("0.00000");
        }

        private bool Read(TextBox box, out double value)
        {
            string text = box.Text.Trim().Replace(',', '.');
            bool ok = double.TryParse(text, NumberStyles.Float,
                                      CultureInfo.InvariantCulture, out value)
                      && !double.IsNaN(value) && !double.IsInfinity(value);
            if (!ok)
            {
                ShowError("Введите число в выделенное поле.");
                box.Focus();
                box.SelectAll();
            }
            return ok;
        }

        // Явный метод Эйлера
        private double[] Euler(int count, DataGridView grid)
        {
            double h = (xn - x0) / count;
            double[] y = new double[count + 1];
            y[0] = y0;

            for (int i = 0; i < count; i++)
            {
                double x = x0 + i * h;
                double f = Func(x, y[i]);
                y[i + 1] = y[i] + h * f;
                grid.Rows.Add(i, Fmt(x), Fmt(y[i]), Fmt(f), Fmt(y[i + 1]));
            }
            grid.Rows.Add(count, Fmt(xn), Fmt(y[count]), "—", "—");
            return y;
        }

        // Первый улучшенный метод Эйлера
        private double[] ImprovedEuler(int count)
        {
            double h = (xn - x0) / count;
            double[] y = new double[count + 1];
            y[0] = y0;

            for (int i = 0; i < count; i++)
            {
                double x = x0 + i * h;
                double half = y[i] + h / 2 * Func(x, y[i]);
                double f = Func(x + h / 2, half);
                y[i + 1] = y[i] + h * f;
                dgvImproved.Rows.Add(i, Fmt(x), Fmt(y[i]), Fmt(half), Fmt(f), Fmt(y[i + 1]));
            }
            dgvImproved.Rows.Add(count, Fmt(xn), Fmt(y[count]), "—", "—", "—");
            return y;
        }

        // Метод Рунге - Кутты 3-го порядка (формула 7.17)
        private double[] RungeKutta3(int count)
        {
            double h = (xn - x0) / count;
            double[] y = new double[count + 1];
            y[0] = y0;

            for (int i = 0; i < count; i++)
            {
                double x = x0 + i * h;
                double k1 = h * Func(x, y[i]);
                double k2 = h * Func(x + h / 3, y[i] + k1 / 3);
                double k3 = h * Func(x + 2 * h / 3, y[i] + 2 * k2 / 3);
                y[i + 1] = y[i] + (k1 + 3 * k3) / 4;
                dgvRunge.Rows.Add(i, Fmt(x), Fmt(y[i]), Fmt(k1), Fmt(k2), Fmt(k3), Fmt(y[i + 1]));
            }
            dgvRunge.Rows.Add(count, Fmt(xn), Fmt(y[count]), "—", "—", "—", "—");
            return y;
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            ClearResults();

            double count;
            if (!Read(txtN, out N) || !Read(txtX0, out x0) || !Read(txtY0, out y0) ||
                !Read(txtXn, out xn) || !Read(txtCount, out count))
                return;

            if (N == 0) { ShowError("N не может быть равно 0."); return; }
            if (y0 < 0) { ShowError("y₀ не может быть отрицательным (есть √y)."); return; }
            if (xn <= x0) { ShowError("xₙ должно быть больше x₀."); return; }
            if (count < 1 || count > 100 || count != Math.Floor(count))
            {
                ShowError("n должно быть целым числом от 1 до 100.");
                return;
            }
            n = (int)count;

            double[] a = Euler(n, dgvEuler);
            double[] b = Euler(2 * n, dgvEuler2);
            double[] c = ImprovedEuler(n);
            double[] d = RungeKutta3(n);

            foreach (double[] values in new[] { a, b, c, d })
                foreach (double v in values)
                    if (double.IsNaN(v) || double.IsInfinity(v))
                    {
                        ClearResults();
                        ShowError("Решение выходит за область определения. Измените данные.");
                        return;
                    }

            euler = a; euler2 = b; improved = c; runge = d;

            double h = (xn - x0) / n;
            double refined = 0;

            for (int i = 0; i <= n; i++)
            {
                refined = 2 * euler2[2 * i] - euler[i];     // формула Рунге
                dgvSummary.Rows.Add(i, Fmt(x0 + i * h), Fmt(euler[i]), Fmt(euler2[2 * i]),
                                    Fmt(refined), Fmt(improved[i]), Fmt(runge[i]));
            }

            lblResult.Text =
                "Эйлер (n)    : " + Fmt(euler[n]) + "\n" +
                "Эйлер (2n)   : " + Fmt(euler2[2 * n]) + "\n" +
                "Рунге        : " + Fmt(refined) + "\n" +
                "Улучш. Эйлер : " + Fmt(improved[n]) + "\n" +
                "Рунге-Кутта 3: " + Fmt(runge[n]);

            picGraph.Invalidate();
        }

        private void picGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            if (runge == null)
            {
                g.DrawString("График появится после нажатия «Вычислить»",
                             Font, Brushes.Gray, 220, 105);
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;

            double[][] data = { euler, euler2, improved, runge };
            string[] names = { "Эйлер (n)", "Эйлер (2n)", "Улучш. Эйлер", "РК-3" };
            Color[] colors = { Color.Orange, Color.MediumSeaGreen,
                               Color.DeepPink, Color.FromArgb(124, 108, 231) };

            double min = y0, max = y0;
            foreach (double[] values in data)
                foreach (double v in values)
                {
                    min = Math.Min(min, v);
                    max = Math.Max(max, v);
                }
            if (max - min < 1e-9) max = min + 1;

            int left = 55, top = 10;
            int w = picGraph.Width - left - 20;
            int h = picGraph.Height - top - 30;

            // Сетка и подписи
            using (Pen grid = new Pen(Color.FromArgb(232, 232, 245)))
            {
                for (int i = 0; i <= 5; i++)
                {
                    float gx = left + w * i / 5f;
                    float gy = top + h - h * i / 5f;
                    g.DrawLine(grid, gx, top, gx, top + h);
                    g.DrawLine(grid, left, gy, left + w, gy);
                    g.DrawString((x0 + (xn - x0) * i / 5).ToString("0.##"),
                                 Font, Brushes.Gray, gx - 12, top + h + 5);
                    g.DrawString((min + (max - min) * i / 5).ToString("0.#"),
                                 Font, Brushes.Gray, 5, gy - 9);
                }
            }

            // Линии решений и легенда
            for (int j = 0; j < data.Length; j++)
            {
                int last = data[j].Length - 1;
                PointF[] points = new PointF[last + 1];

                for (int i = 0; i <= last; i++)
                    points[i] = new PointF(
                        left + (float)w * i / last,
                        top + h - (float)((data[j][i] - min) / (max - min) * h));

                using (Pen pen = new Pen(colors[j], 2))
                using (SolidBrush brush = new SolidBrush(colors[j]))
                {
                    g.DrawLines(pen, points);
                    foreach (PointF p in points)
                        g.FillEllipse(brush, p.X - 3, p.Y - 3, 6, 6);

                    g.FillRectangle(brush, left + 15, top + 12 + j * 20, 18, 5);
                    g.DrawString(names[j], Font, brush, left + 40, top + 5 + j * 20);
                }
            }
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