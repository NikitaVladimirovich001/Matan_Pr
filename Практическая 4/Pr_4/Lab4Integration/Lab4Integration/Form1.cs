using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Lab4Integration
{
    public partial class Form1 : Form
    {
        private readonly Color blue = Color.FromArgb(74, 124, 214);
        private readonly Color lightBlue = Color.FromArgb(214, 230, 253);
        private readonly Color darkBlue = Color.FromArgb(40, 72, 135);

        public Form1()
        {
            InitializeComponent();

            // Если данные изменили, старые результаты убираем
            dgvData.CellValueChanged += (s, e) => ClearResults();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StyleGrid(dgvData);
            StyleGrid(dgvSteps);
            CreateStepColumns();

            // Синяя полоска сверху на каждой карточке
            Panel[] cards = { cardLeft, cardRight, cardTrap, cardSimpson, cardCotes };
            foreach (Panel card in cards)
            {
                card.Paint += Card_Paint;
                card.Invalidate();
            }

            LoadDefaultData();
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Panel card = (Panel)sender;
            using (SolidBrush brush = new SolidBrush(blue))
            {
                e.Graphics.FillRectangle(brush, 0, 0, card.Width, 5);
            }
        }

        // Оформление таблиц
        private void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = lightBlue;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersDefaultCellStyle.BackColor = lightBlue;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = darkBlue;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = lightBlue;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 208, 250);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 255);
        }

        // Столбцы таблицы промежуточных расчётов
        private void CreateStepColumns()
        {
            string[] headers = { "i", "x", "y", "k трап.", "k·y трап.",
                                 "k Симп.", "k·y Симп.", "k Котеса", "k·y Котеса" };

            dgvSteps.Columns.Clear();
            for (int i = 0; i < headers.Length; i++)
            {
                dgvSteps.Columns.Add("step" + i, headers[i]);
                dgvSteps.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            dgvSteps.Columns[0].FillWeight = 40;
        }

        // Данные варианта 6
        private void LoadDefaultData()
        {
            dgvData.Rows.Clear();
            dgvData.Rows.Add("0,348", "0,34195");
            dgvData.Rows.Add("0,349", "0,34289");
            dgvData.Rows.Add("0,350", "0,34383");
            dgvData.Rows.Add("0,351", "0,34479");
            dgvData.Rows.Add("0,352", "0,344128");
            dgvData.ClearSelection();
            ClearResults();
        }

        private void ClearResults()
        {
            valLeft.Text = "—";
            valRight.Text = "—";
            valTrap.Text = "—";
            valSimpson.Text = "—";
            valCotes.Text = "—";
            dgvSteps.Rows.Clear();
            rtbSolution.Clear();
            lblInfo.Text = "Нажмите «Рассчитать».";
        }

        private bool ReadNumber(int row, int col, out double value)
        {
            string text = Convert.ToString(dgvData.Rows[row].Cells[col].Value);
            text = text.Trim().Replace(',', '.');
            return double.TryParse(text, NumberStyles.Float,
                                   CultureInfo.InvariantCulture, out value);
        }

        // Короткая запись числа
        private string F(double value)
        {
            return value.ToString("0.#########");
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            dgvData.EndEdit();
            ClearResults();

            double[] x = new double[5];
            double[] y = new double[5];

            for (int i = 0; i < 5; i++)
            {
                if (!ReadNumber(i, 0, out x[i]) || !ReadNumber(i, 1, out y[i]))
                {
                    ShowError("Ошибка в строке " + (i + 1) + ". Введите числа.");
                    return;
                }
            }

            double h = x[1] - x[0];

            if (h <= 0)
            {
                ShowError("Значения x должны возрастать.");
                return;
            }

            for (int i = 1; i < 4; i++)
            {
                if (Math.Abs((x[i + 1] - x[i]) - h) > 1e-9)
                {
                    ShowError("Узлы x должны быть равноотстоящими.");
                    return;
                }
            }

            double a = x[0];
            double b = x[4];

            // Коэффициенты методов
            int[] kTrap = { 1, 2, 2, 2, 1 };
            int[] kSimp = { 1, 4, 2, 4, 1 };
            int[] kCotes = { 7, 32, 12, 32, 7 };

            double sumY = 0, sumTrap = 0, sumSimp = 0, sumCotes = 0;

            // Заполняем таблицу промежуточных значений
            for (int i = 0; i < 5; i++)
            {
                sumY += y[i];
                sumTrap += kTrap[i] * y[i];
                sumSimp += kSimp[i] * y[i];
                sumCotes += kCotes[i] * y[i];

                dgvSteps.Rows.Add(i, F(x[i]), F(y[i]),
                                  kTrap[i], F(kTrap[i] * y[i]),
                                  kSimp[i], F(kSimp[i] * y[i]),
                                  kCotes[i], F(kCotes[i] * y[i]));
            }

            int row = dgvSteps.Rows.Add("Σ", "", F(sumY), "", F(sumTrap),
                                        "", F(sumSimp), "", F(sumCotes));
            dgvSteps.Rows[row].DefaultCellStyle.BackColor = lightBlue;
            dgvSteps.Rows[row].DefaultCellStyle.Font = new Font(Font, FontStyle.Bold);
            dgvSteps.ClearSelection();

            // Суммы для прямоугольников
            double sumLeft = sumY - y[4];
            double sumRight = sumY - y[0];

            // Результаты
            double left = h * sumLeft;
            double right = h * sumRight;
            double trap = h / 2 * sumTrap;
            double simpson = h / 3 * sumSimp;
            double cotes = (b - a) / 90 * sumCotes;

            valLeft.Text = left.ToString("F9");
            valRight.Text = right.ToString("F9");
            valTrap.Text = trap.ToString("F9");
            valSimpson.Text = simpson.ToString("F9");
            valCotes.Text = cotes.ToString("F9");

            lblInfo.Text = "a = " + F(a) + "\nb = " + F(b) +
                           "\nh = " + F(h) + "\nОтрезков: 4";

            // Подробный ход решения
            StringBuilder s = new StringBuilder();

            s.AppendLine("Шаг: h = x1 - x0 = " + F(x[1]) + " - " + F(x[0]) + " = " + F(h));
            s.AppendLine();

            s.AppendLine("1) Левые прямоугольники");
            s.AppendLine("   Σ = y0 + y1 + y2 + y3 =");
            s.AppendLine("     = " + F(y[0]) + " + " + F(y[1]) + " + " + F(y[2]) + " + " + F(y[3]));
            s.AppendLine("     = " + F(sumLeft));
            s.AppendLine("   I = h · Σ = " + F(h) + " · " + F(sumLeft) + " = " + left.ToString("F9"));
            s.AppendLine();

            s.AppendLine("2) Правые прямоугольники");
            s.AppendLine("   Σ = y1 + y2 + y3 + y4 =");
            s.AppendLine("     = " + F(y[1]) + " + " + F(y[2]) + " + " + F(y[3]) + " + " + F(y[4]));
            s.AppendLine("     = " + F(sumRight));
            s.AppendLine("   I = h · Σ = " + F(h) + " · " + F(sumRight) + " = " + right.ToString("F9"));
            s.AppendLine();

            s.AppendLine("3) Метод трапеций");
            s.AppendLine("   Σ = y0 + 2·(y1 + y2 + y3) + y4 = " + F(sumTrap));
            s.AppendLine("   I = h/2 · Σ = " + F(h) + "/2 · " + F(sumTrap) + " = " + trap.ToString("F9"));
            s.AppendLine();

            s.AppendLine("4) Метод Симпсона");
            s.AppendLine("   Σ = y0 + 4·(y1 + y3) + 2·y2 + y4 = " + F(sumSimp));
            s.AppendLine("   I = h/3 · Σ = " + F(h) + "/3 · " + F(sumSimp) + " = " + simpson.ToString("F9"));
            s.AppendLine();

            s.AppendLine("5) Формула Ньютона - Котеса (n = 4)");
            s.AppendLine("   Σ = 7·y0 + 32·y1 + 12·y2 + 32·y3 + 7·y4 = " + F(sumCotes));
            s.AppendLine("   I = (b - a)/90 · Σ = " + F(b - a) + "/90 · " + F(sumCotes) +
                         " = " + cotes.ToString("F9"));

            rtbSolution.Text = s.ToString();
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