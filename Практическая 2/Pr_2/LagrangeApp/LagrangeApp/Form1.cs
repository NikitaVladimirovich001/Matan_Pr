using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LagrangeApp
{
    public partial class Form1 : Form
    {
        private static readonly CultureInfo Ru = new CultureInfo("ru-RU");
        private readonly Font _fNorm = new Font("Segoe UI", 10.5f);
        private readonly Font _fBold = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold);
        private readonly Font _fMono = new Font("Consolas", 10.5f);

        private static readonly Color Dark = Color.FromArgb(52, 58, 82);
        private static readonly Color Accent = Color.FromArgb(94, 80, 200);
        private static readonly Color Green = Color.FromArgb(40, 150, 130);
        private static readonly Color Gray = Color.FromArgb(130, 138, 165);

        public Form1()
        {
            InitializeComponent();
        }

        // ---------- вспомогательные ----------

        private static string Fmt(double v, string f = "0.######")
        {
            return v.ToString(f, Ru);
        }

        private static bool TryParse(object o, out double v)
        {
            v = 0;
            if (o == null) return false;
            string s = o.ToString().Trim().Replace(',', '.');
            if (s.Length == 0) return false;
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
        }

        /// <summary>Исходная функция f(x) = (ln x)^(a/b).</summary>
        private double F(double x)
        {
            double p = (double)nudA.Value / (double)nudB.Value;
            return Math.Pow(Math.Log(x), p);
        }

        private static string Factor(double xj)
        {
            return xj >= 0 ? "(x − " + Fmt(xj) + ")" : "(x + " + Fmt(-xj) + ")";
        }

        private static string Diff(double a, double b)
        {
            return "(" + Fmt(a) + " − " + Fmt(b) + ")";
        }

        private void Add(string text, Font font = null, Color? color = null)
        {
            rtbResult.SelectionStart = rtbResult.TextLength;
            rtbResult.SelectionLength = 0;
            rtbResult.SelectionFont = font ?? _fNorm;
            rtbResult.SelectionColor = color ?? Dark;
            rtbResult.AppendText(text);
        }

        private void Error(string msg)
        {
            MessageBox.Show(msg, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- события ----------

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] xs = { "2,1", "2,6", "3,5" };
            foreach (var x in xs)
                dgvNodes.Rows.Add("", x, "");
            RenumberRows();
            UpdateFuncControls();
            FillFromFunction();
            Calculate();
        }

        private void RenumberRows()
        {
            for (int i = 0; i < dgvNodes.Rows.Count; i++)
                dgvNodes.Rows[i].Cells[0].Value = i.ToString();
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            dgvNodes.Rows.Add("", "", "");
            RenumberRows();
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgvNodes.Rows.Count <= 2)
            {
                Error("Нужно минимум два узла.");
                return;
            }
            int idx = dgvNodes.CurrentCell != null ? dgvNodes.CurrentCell.RowIndex : dgvNodes.Rows.Count - 1;
            dgvNodes.Rows.RemoveAt(idx);
            RenumberRows();
        }

        private void chkUseFunc_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFuncControls();
        }

        private void UpdateFuncControls()
        {
            bool on = chkUseFunc.Checked;
            nudA.Enabled = on;
            nudB.Enabled = on;
            btnFill.Enabled = on;
        }

        private void btnFill_Click(object sender, EventArgs e)
        {
            FillFromFunction();
        }

        private void FillFromFunction()
        {
            foreach (DataGridViewRow row in dgvNodes.Rows)
            {
                double x;
                if (TryParse(row.Cells[1].Value, out x))
                {
                    double y = F(x);
                    row.Cells[2].Value = double.IsNaN(y) || double.IsInfinity(y) ? "" : Fmt(y);
                }
            }
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            if (chkUseFunc.Checked) FillFromFunction();
            Calculate();
        }

        // ---------- расчёт ----------

        private void Calculate()
        {
            // 1. читаем узлы
            var pairs = new List<KeyValuePair<double, double>>();
            foreach (DataGridViewRow row in dgvNodes.Rows)
            {
                double x, y;
                if (!TryParse(row.Cells[1].Value, out x) || !TryParse(row.Cells[2].Value, out y))
                {
                    Error("Заполните x и y во всех строках таблицы числами (в y можно нажать «Заполнить yᵢ по формуле»).");
                    return;
                }
                pairs.Add(new KeyValuePair<double, double>(x, y));
            }
            if (pairs.Count < 2) { Error("Нужно минимум два узла."); return; }
            if (pairs.Select(q => q.Key).Distinct().Count() != pairs.Count)
            {
                Error("Узлы xᵢ должны быть различны.");
                return;
            }
            pairs = pairs.OrderBy(q => q.Key).ToList();

            double p;
            if (!TryParse(txtP.Text, out p)) { Error("Введите число в поле «Точка p»."); return; }

            double[] xs = pairs.Select(q => q.Key).ToArray();
            double[] ys = pairs.Select(q => q.Value).ToArray();
            int n = xs.Length - 1;

            // 2. базисные полиномы: значения в p и коэффициенты
            double[] L = new double[n + 1];
            double[] denoms = new double[n + 1];
            double[] coef = new double[n + 1]; // coef[k] при x^k
            for (int i = 0; i <= n; i++)
            {
                double num = 1, den = 1;
                double[] poly = new double[n + 1];
                poly[0] = 1;
                int deg = 0;
                for (int j = 0; j <= n; j++)
                {
                    if (j == i) continue;
                    num *= (p - xs[j]);
                    den *= (xs[i] - xs[j]);
                    // poly *= (x - xs[j])
                    double[] np = new double[n + 1];
                    for (int k = 0; k <= deg; k++)
                    {
                        np[k + 1] += poly[k];
                        np[k] -= xs[j] * poly[k];
                    }
                    poly = np;
                    deg++;
                }
                L[i] = num / den;
                denoms[i] = den;
                for (int k = 0; k <= n; k++)
                    coef[k] += ys[i] / den * poly[k];
            }

            double Pp = 0;
            for (int i = 0; i <= n; i++) Pp += ys[i] * L[i];

            Func<double, double> polyFunc = x =>
            {
                double r = 0;
                for (int k = n; k >= 0; k--) r = r * x + coef[k];
                return r;
            };

            // 3. вывод
            rtbResult.Clear();

            Add("Базисные полиномы\n", _fBold, Accent);
            for (int i = 0; i <= n; i++)
            {
                var num = new StringBuilder();
                var den = new StringBuilder();
                for (int j = 0; j <= n; j++)
                {
                    if (j == i) continue;
                    num.Append(Factor(xs[j]));
                    den.Append(Diff(xs[i], xs[j]));
                }
                Add("L" + i + "(x) = " + num + " / [" + den + "] = " + num + " / " + Fmt(denoms[i]) + "\n", _fMono);
            }

            Add("\nЗначения в точке p = " + Fmt(p) + "\n", _fBold, Accent);
            var sb = new StringBuilder();
            double sum = 0;
            for (int i = 0; i <= n; i++)
            {
                sb.Append("L" + i + "(p) = " + Fmt(L[i]) + "    ");
                sum += L[i];
            }
            Add(sb.ToString().TrimEnd() + "\n", _fMono);
            Add("Проверка: ΣLᵢ(p) = " + Fmt(sum) + (Math.Abs(sum - 1) < 1e-9 ? "  ✓" : "  ✗") + "\n", _fMono, Gray);

            Add("\nПолином Лагранжа\n", _fBold, Accent);
            Add("P(x) = " + string.Join(" + ", Enumerable.Range(0, n + 1)
                    .Select(i => "y" + i + "·L" + i + "(x)").ToArray()) + "\n", _fMono);
            Add("P(x) = " + PolyToString(coef) + "\n", _fMono);

            Add("\nРезультат\n", _fBold, Accent);
            Add("P(" + Fmt(p) + ") = " + string.Join(" + ", Enumerable.Range(0, n + 1)
                    .Select(i => Fmt(ys[i]) + "·" + Fmt(L[i])).ToArray()) + "\n", _fMono);
            Add("P(" + Fmt(p) + ") ≈ " + Fmt(Pp) + "\n", _fBold, Green);

            if (p < xs[0] || p > xs[n])
                Add("Точка p вне отрезка узлов: это экстраполяция, погрешность может быть большой.\n", _fNorm, Color.FromArgb(200, 120, 60));

            Func<double, double> exact = null;
            if (chkUseFunc.Checked)
            {
                exact = F;
                double fp = F(p);
                Add("\nПогрешность\n", _fBold, Accent);
                if (double.IsNaN(fp) || double.IsInfinity(fp))
                {
                    Add("f(p) не определена в этой точке.\n", _fNorm, Gray);
                }
                else
                {
                    double err = Math.Abs(fp - Pp);
                    Add("f(" + Fmt(p) + ") = " + Fmt(fp) + "  (точное значение)\n", _fMono);
                    Add("Δ = |f(p) − P(p)| = " + Fmt(err, "0.########") + "\n", _fBold, Green);

                    double m = MaxDerivative(xs[0], xs[n], n + 1);
                    double omega = 1;
                    for (int i = 0; i <= n; i++) omega *= (p - xs[i]);
                    if (!double.IsNaN(m))
                    {
                        double fact = 1;
                        for (int k = 2; k <= n + 1; k++) fact *= k;
                        double bound = m / fact * Math.Abs(omega);
                        Add("M(n+1) = max|f^(" + (n + 1) + ")(x)| ≈ " + Fmt(m, "0.########") + "   |ω(p)| = " + Fmt(Math.Abs(omega), "0.########") + "\n", _fMono);
                        Add("Оценка: |R(p)| ≤ M/(n+1)! · |ω(p)| ≈ " + Fmt(bound, "0.########") + "\n", _fMono);
                        Add(err <= bound * 1.0001 + 1e-12 ? "Δ не превышает оценку  ✓\n" : "Δ больше оценки: проверьте данные (p вне отрезка?)\n", _fMono, Gray);
                    }
                }
            }

            rtbResult.SelectionStart = 0;
            rtbResult.ScrollToCaret();

            // 4. график
            plot.SetData(xs, ys, p, polyFunc, exact);
        }

        private static string PolyToString(double[] coef)
        {
            var sb = new StringBuilder();
            for (int k = coef.Length - 1; k >= 0; k--)
            {
                double c = coef[k];
                if (Math.Abs(c) < 1e-12) continue;
                string term = Fmt(Math.Abs(c));
                if (k == 1) term += "·x";
                else if (k == 2) term += "·x²";
                else if (k == 3) term += "·x³";
                else if (k > 3) term += "·x^" + k;
                if (sb.Length == 0) sb.Append(c < 0 ? "−" : "").Append(term);
                else sb.Append(c < 0 ? " − " : " + ").Append(term);
            }
            return sb.Length == 0 ? "0" : sb.ToString();
        }

        /// <summary>Приближённый максимум |f^(m)(x)| на [a, b] через конечные разности.</summary>
        private double MaxDerivative(double a, double b, int m)
        {
            const int S = 200;
            double h = (b - a) / (S * 1.0);
            double inner = (b - a) - m * h;
            if (inner <= 0) return double.NaN;

            double[] binom = new double[m + 1];
            binom[0] = 1;
            for (int k = 1; k <= m; k++) binom[k] = binom[k - 1] * (m - k + 1) / k;

            double max = 0;
            for (int t = 0; t <= S; t++)
            {
                double x = a + m * h / 2 + inner * t / S;
                double d = 0;
                for (int k = 0; k <= m; k++)
                {
                    double fx = F(x + (m / 2.0 - k) * h);
                    if (double.IsNaN(fx) || double.IsInfinity(fx)) return double.NaN;
                    d += (k % 2 == 0 ? 1 : -1) * binom[k] * fx;
                }
                d = Math.Abs(d / Math.Pow(h, m));
                if (d > max) max = d;
            }
            return max;
        }

        private void txtP_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
