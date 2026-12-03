using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Lab6
{
    public partial class Form1 : Form
    {
        // ---------- константы и данные варианта 6 ----------
        static readonly CultureInfo Ru = new CultureInfo("ru-RU");
        static readonly Color Ink = Color.FromArgb(30, 58, 95);
        static readonly Color Muted = Color.FromArgb(100, 116, 139);
        static readonly Color Accent = Color.FromArgb(37, 99, 235);
        static readonly Color Good = Color.FromArgb(22, 163, 74);
        static readonly Color Bad = Color.FromArgb(220, 38, 38);
        static readonly Font FReg = new Font("Segoe UI", 9.5f);
        static readonly Font FBold = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        const string Subs = "₀₁₂₃₄₅₆₇₈₉";

        // п. 6.1.1, вариант 6 — метод простой итерации (последний столбец — b)
        static readonly double[,] Variant6Iter =
        {
            {  0.83, -0.25,  0.32, -0.06,  0.15 },
            {  0.00,  0.59,  0.20, -0.08, -0.51 },
            {  0.13,  0.00,  1.09, -0.65,  0.76 },
            { -0.07, -0.08, -0.36,  0.77, -2.11 }
        };

        // п. 6.1.2, вариант 6 — метод Зейделя
        static readonly double[,] Variant6Seidel =
        {
            { 1.8, 2.2, -3.9,  4.8 },
            { 2.9, 3.7,  5.6, -4.1 },
            { 1.4, 7.1, -2.6,  5.8 }
        };

        private bool seidel;
        private bool building;

        public Form1()
        {
            InitializeComponent();
            StyleGrid(dgvA);
            StyleGrid(dgvB);
            StyleGrid(dgvIter);
            foreach (var r in new[] { rtbTransform, rtbConv, rtbAnswer })
                r.Font = FReg;
            SetMode(false);
        }

        // ---------- оформление ----------
        static string Sub(int i) { return i < 10 ? Subs[i].ToString() : i.ToString(); }

        static void StyleGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(226, 236, 252);
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 30;
            g.RowTemplate.Height = 28;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.ForeColor = Ink;
            g.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            g.DefaultCellStyle.SelectionForeColor = Ink;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 248, 255);
        }

        static void Add(RichTextBox r, string text, bool bold = false, Color? color = null)
        {
            r.SelectionStart = r.TextLength;
            r.SelectionLength = 0;
            r.SelectionFont = bold ? FBold : FReg;
            r.SelectionColor = color ?? Ink;
            r.AppendText(text + "\n");
        }

        static void SetTab(RoundedButton b, bool active)
        {
            if (active)
            {
                b.FillColor = Accent; b.HoverColor = Color.FromArgb(29, 78, 216); b.ForeColor = Color.White;
            }
            else
            {
                b.FillColor = Color.FromArgb(219, 234, 254); b.HoverColor = Color.FromArgb(191, 219, 254); b.ForeColor = Ink;
            }
            b.Invalidate();
        }

        // ---------- режим / исходные данные ----------
        private void btnIter_Click(object sender, EventArgs e) { SetMode(false); }
        private void btnSeidel_Click(object sender, EventArgs e) { SetMode(true); }
        private void btnVariant_Click(object sender, EventArgs e) { LoadVariant(); }

        private void SetMode(bool useSeidel)
        {
            seidel = useSeidel;
            SetTab(btnIter, !seidel);
            SetTab(btnSeidel, seidel);
            lblSubtitle.Text = "Вариант 6 · " + (seidel ? "п. 6.1.2 — метод Зейделя" : "п. 6.1.1 — метод простой итерации") + " · ε = 0,001";
            LoadVariant();
        }

        private void LoadVariant()
        {
            double[,] v = seidel ? Variant6Seidel : Variant6Iter;
            int n = v.GetLength(0);
            building = true;
            numN.Value = n;
            building = false;
            BuildGrid(n);
            for (int i = 0; i < n; i++)
                for (int j = 0; j <= n; j++)
                    dgvA[j, i].Value = v[i, j].ToString("0.####", Ru);
            numEps.Value = 0.001m;
            numMaxIter.Value = 500;
            ClearOutputs();
        }

        private void BuildGrid(int n)
        {
            dgvA.Columns.Clear();
            for (int j = 0; j < n; j++)
                dgvA.Columns.Add("a" + j, "x" + Sub(j + 1));
            dgvA.Columns.Add("b", "b");
            dgvA.Rows.Add(n);
            foreach (DataGridViewColumn c in dgvA.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            for (int i = 0; i < n; i++)
                for (int j = 0; j <= n; j++)
                    dgvA[j, i].Value = "0";
        }

        private void numN_ValueChanged(object sender, EventArgs e)
        {
            if (building) return;
            BuildGrid((int)numN.Value);
            ClearOutputs();
        }

        private void ClearOutputs()
        {
            rtbTransform.Clear(); rtbConv.Clear(); rtbAnswer.Clear();
            dgvB.Columns.Clear(); dgvIter.Columns.Clear();
        }

        private bool ReadSystem(int n, out double[,] A, out double[] b)
        {
            A = new double[n, n]; b = new double[n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j <= n; j++)
                {
                    string s = Convert.ToString(dgvA[j, i].Value).Trim().Replace('.', ',');
                    double v;
                    if (!double.TryParse(s, NumberStyles.Float, Ru, out v))
                    {
                        MessageBox.Show("Некорректное число в строке " + (i + 1) + ", столбце " + (j + 1) + ".",
                            "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (j < n) A[i, j] = v; else b[i] = v;
                }
            return true;
        }

        // ---------- подготовка системы ----------
        /// <summary>Диагональное преобладание (перестановкой строк) либо переход к AᵀA·x = Aᵀb.</summary>
        static string Prepare(double[,] A, double[] b, int n, out double[,] M, out double[] g)
        {
            int[] pos = new int[n];
            for (int i = 0; i < n; i++) pos[i] = -1;
            bool ok = true;
            for (int r = 0; r < n && ok; r++)
            {
                int found = -1;
                for (int i = 0; i < n; i++)
                {
                    double s = 0;
                    for (int j = 0; j < n; j++) if (j != i) s += Math.Abs(A[r, j]);
                    if (Math.Abs(A[r, i]) > s) { found = i; break; }
                }
                if (found < 0 || pos[found] != -1) ok = false; else pos[found] = r;
            }

            M = new double[n, n]; g = new double[n];
            if (ok)
            {
                bool same = true;
                for (int i = 0; i < n; i++)
                {
                    int r = pos[i];
                    if (r != i) same = false;
                    for (int j = 0; j < n; j++) M[i, j] = A[r, j];
                    g[i] = b[r];
                }
                return same
                    ? "Диагональное преобладание есть: |aii| > Σ|aij|, j≠i.\nСистема уже удобна для итераций, порядок строк не меняем."
                    : "Строки переставлены так, чтобы |aii| > Σ|aij|, j≠i (диагональное преобладание).";
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    double s = 0;
                    for (int k = 0; k < n; k++) s += A[k, i] * A[k, j];
                    M[i, j] = s;
                }
                double t = 0;
                for (int k = 0; k < n; k++) t += A[k, i] * b[k];
                g[i] = t;
            }
            return "Диагонального преобладания нет даже после перестановок.\nУмножаем систему на Aᵀ слева: AᵀA·x = Aᵀb.\nМатрица AᵀA симметрична и положительно определена → итерации Зейделя сходятся.";
        }

        static double[] Gauss(double[,] A, double[] b, int n)
        {
            var m = new double[n, n + 1];
            for (int i = 0; i < n; i++) { for (int j = 0; j < n; j++) m[i, j] = A[i, j]; m[i, n] = b[i]; }
            for (int c = 0; c < n; c++)
            {
                int p = c;
                for (int r = c + 1; r < n; r++) if (Math.Abs(m[r, c]) > Math.Abs(m[p, c])) p = r;
                if (Math.Abs(m[p, c]) < 1e-14) return null;
                if (p != c) for (int j = 0; j <= n; j++) { double t = m[c, j]; m[c, j] = m[p, j]; m[p, j] = t; }
                for (int r = c + 1; r < n; r++)
                {
                    double f = m[r, c] / m[c, c];
                    for (int j = c; j <= n; j++) m[r, j] -= f * m[c, j];
                }
            }
            var x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double s = m[i, n];
                for (int j = i + 1; j < n; j++) s -= m[i, j] * x[j];
                x[i] = s / m[i, i];
            }
            return x;
        }

        // ---------- решение ----------
        private void btnSolve_Click(object sender, EventArgs e)
        {
            ClearOutputs();
            int n = dgvA.RowCount;
            double[,] A; double[] b;
            if (!ReadSystem(n, out A, out b)) return;
            double eps = (double)numEps.Value;
            int maxIt = (int)numMaxIter.Value;
            int dec = Math.Max(3, (int)Math.Ceiling(-Math.Log10(eps)) + 1);
            string F = "F" + dec;

            // --- ② приведение к виду x = Bx + c ---
            double[,] M; double[] g;
            string note = Prepare(A, b, n, out M, out g);
            for (int i = 0; i < n; i++)
                if (Math.Abs(M[i, i]) < 1e-12)
                {
                    MessageBox.Show("На диагонали нулевой элемент — преобразование невозможно.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            var B = new double[n, n]; var c = new double[n]; var rowSum = new double[n];
            double q = 0;
            for (int i = 0; i < n; i++)
            {
                c[i] = g[i] / M[i, i];
                for (int j = 0; j < n; j++)
                {
                    B[i, j] = i == j ? 0 : -M[i, j] / M[i, i];
                    rowSum[i] += Math.Abs(B[i, j]);
                }
                q = Math.Max(q, rowSum[i]);
            }

            Add(rtbTransform, "Шаг 2. Выразим xi из i-го уравнения:", true, Accent);
            Add(rtbTransform, "xi = ( bi − Σ aij·xj ) / aii,  j ≠ i");
            Add(rtbTransform, "bij = −aij / aii,   ci = bi / aii", false, Muted);
            Add(rtbTransform, note, false, Muted);
            Add(rtbTransform, "Получаем:", true);
            for (int i = 0; i < n; i++)
            {
                string line = "x" + Sub(i + 1) + " = " + c[i].ToString("0.0000", Ru);
                for (int j = 0; j < n; j++)
                {
                    if (i == j || B[i, j] == 0) continue;
                    line += (B[i, j] >= 0 ? " + " : " − ") + Math.Abs(B[i, j]).ToString("0.0000", Ru) + "·x" + Sub(j + 1);
                }
                Add(rtbTransform, line);
            }

            for (int j = 0; j < n; j++) dgvB.Columns.Add("B" + j, "x" + Sub(j + 1));
            dgvB.Columns.Add("c", "c");
            dgvB.Rows.Add(n);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) dgvB[j, i].Value = B[i, j].ToString("0.0000", Ru);
                dgvB[n, i].Value = c[i].ToString("0.0000", Ru);
            }
            foreach (DataGridViewColumn col in dgvB.Columns) col.SortMode = DataGridViewColumnSortMode.NotSortable;

            // --- ③ условие сходимости ---
            Add(rtbConv, "Шаг 3. Коэффициент сжатия", true, Accent);
            Add(rtbConv, "q = ‖B‖∞ = max Σ|bij|  (норма Минковского)");
            for (int i = 0; i < n; i++)
                Add(rtbConv, "Σ|b" + Sub(i + 1) + "ⱼ| = " + rowSum[i].ToString("0.0000", Ru), false, Muted);
            bool conv = q < 1;
            Add(rtbConv, "q = " + q.ToString("0.0000", Ru) + (conv ? "  <  1  ✔ условие сходимости выполнено" : "  ≥  1  ✘ достаточное условие не выполнено"),
                true, conv ? Good : Bad);
            Add(rtbConv, "");
            Add(rtbConv, "Расчётные формулы:", true);
            if (!seidel)
            {
                Add(rtbConv, "x(0) = c");
                Add(rtbConv, "x(k+1) = B·x(k) + c");
            }
            else
            {
                Add(rtbConv, "x(0) = c");
                Add(rtbConv, "xi(k+1) = Σ(j<i) bij·xj(k+1) + Σ(j>i) bij·xj(k) + ci");
                Add(rtbConv, "(новые значения используются сразу)", false, Muted);
            }
            Add(rtbConv, "");
            Add(rtbConv, "Критерий останова:", true);
            if (conv)
            {
                Add(rtbConv, "q/(1−q)·‖x(k) − x(k−1)‖ ≤ ε");
                Add(rtbConv, "q/(1−q) = " + (q / (1 - q)).ToString("0.0000", Ru), false, Muted);
            }
            else
            {
                Add(rtbConv, "‖x(k) − x(k−1)‖ ≤ ε");
                Add(rtbConv, "Сходимость не гарантируется — следите за числом итераций.", false, Bad);
            }
            Add(rtbConv, "ε = " + eps.ToString("0.#####", Ru), false, Muted);

            // --- ④ итерации ---
            dgvIter.Columns.Add("k", "k");
            for (int j = 0; j < n; j++) dgvIter.Columns.Add("x" + j, "x" + Sub(j + 1) + "(k)");
            dgvIter.Columns.Add("d", "‖x(k)−x(k−1)‖");
            dgvIter.Columns.Add("est", conv ? "q/(1−q)·‖Δ‖" : "‖Δ‖");
            dgvIter.Columns[0].FillWeight = 40;
            foreach (DataGridViewColumn col in dgvIter.Columns) col.SortMode = DataGridViewColumnSortMode.NotSortable;

            double[] x = (double[])c.Clone();
            AddIterRow(0, x, null, null, n, F);
            int iters = 0; bool done = false, diverged = false;
            double lastEst = double.NaN;
            for (int k = 1; k <= maxIt; k++)
            {
                double[] xn = (double[])x.Clone();
                for (int i = 0; i < n; i++)
                {
                    double s = c[i];
                    for (int j = 0; j < n; j++)
                        if (j != i) s += B[i, j] * (seidel ? xn[j] : x[j]);
                    xn[i] = s;
                }
                double d = 0;
                for (int i = 0; i < n; i++) d = Math.Max(d, Math.Abs(xn[i] - x[i]));
                double est = conv ? q / (1 - q) * d : d;
                AddIterRow(k, xn, d, est, n, F);
                x = xn; iters = k; lastEst = est;
                if (double.IsNaN(d) || double.IsInfinity(d) || d > 1e12) { diverged = true; break; }
                if (est <= eps) { done = true; break; }
            }
            if (dgvIter.RowCount > 0)
                dgvIter.FirstDisplayedScrollingRowIndex = dgvIter.RowCount - 1;

            // --- ⑤ ответ ---
            Add(rtbAnswer, "Шаг 5. Результат", true, Accent);
            if (diverged)
            {
                Add(rtbAnswer, "Процесс расходится. Проверьте условие q < 1.", true, Bad);
                return;
            }
            if (!done)
                Add(rtbAnswer, "Достигнут предел " + maxIt + " итераций, точность ε не получена.", true, Bad);
            for (int i = 0; i < n; i++)
                Add(rtbAnswer, "x" + Sub(i + 1) + " = " + x[i].ToString(F, Ru), true);
            Add(rtbAnswer, "");
            Add(rtbAnswer, "Число итераций: " + iters);
            Add(rtbAnswer, "Оценка погрешности: " + lastEst.ToString("0.######", Ru) + (done ? "  ≤  ε" : "  >  ε"),
                false, done ? Good : Bad);

            double res = 0;
            for (int i = 0; i < n; i++)
            {
                double s = -b[i];
                for (int j = 0; j < n; j++) s += A[i, j] * x[j];
                res = Math.Max(res, Math.Abs(s));
            }
            Add(rtbAnswer, "");
            Add(rtbAnswer, "Проверка подстановкой в исходную систему:", true);
            Add(rtbAnswer, "max|A·x − b| = " + res.ToString("0.######", Ru));

            double[] ex = Gauss(A, b, n);
            if (ex != null)
            {
                Add(rtbAnswer, "");
                Add(rtbAnswer, "Контроль (метод Гаусса):", true);
                double dm = 0;
                for (int i = 0; i < n; i++)
                {
                    Add(rtbAnswer, "x" + Sub(i + 1) + " = " + ex[i].ToString(F, Ru), false, Muted);
                    dm = Math.Max(dm, Math.Abs(ex[i] - x[i]));
                }
                Add(rtbAnswer, "max|xитер − xточн| = " + dm.ToString("0.######", Ru), false, dm <= eps ? Good : Bad);
            }
        }

        private void AddIterRow(int k, double[] x, double? d, double? est, int n, string F)
        {
            var row = new object[n + 3];
            row[0] = k.ToString();
            for (int j = 0; j < n; j++) row[j + 1] = x[j].ToString(F, Ru);
            row[n + 1] = d.HasValue ? d.Value.ToString("0.######", Ru) : "—";
            row[n + 2] = est.HasValue ? est.Value.ToString("0.######", Ru) : "—";
            dgvIter.Rows.Add(row);
        }
    }
}