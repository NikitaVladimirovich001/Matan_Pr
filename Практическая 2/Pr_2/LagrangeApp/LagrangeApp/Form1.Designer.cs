namespace LagrangeApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblSubtitle = new Label();
            cardInput = new CardPanel();
            lblNodes = new Label();
            dgvNodes = new DataGridView();
            colIndex = new DataGridViewTextBoxColumn();
            colX = new DataGridViewTextBoxColumn();
            colY = new DataGridViewTextBoxColumn();
            btnAddRow = new Button();
            btnRemoveRow = new Button();
            lblFunc = new Label();
            chkUseFunc = new CheckBox();
            lblExp = new Label();
            nudA = new NumericUpDown();
            lblSlash = new Label();
            nudB = new NumericUpDown();
            btnFill = new Button();
            lblP = new Label();
            txtP = new TextBox();
            btnCalc = new Button();
            cardPlot = new CardPanel();
            lblPlotTitle = new Label();
            plot = new PlotPanel();
            cardResult = new CardPanel();
            lblResultTitle = new Label();
            rtbResult = new RichTextBox();
            cardInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNodes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudB).BeginInit();
            cardPlot.SuspendLayout();
            cardResult.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(52, 58, 82);
            lblTitle.Location = new Point(26, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(528, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Интерполяционный полином Лагранжа";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(130, 138, 165);
            lblSubtitle.Location = new Point(30, 56);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(307, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Введите узлы, точку p и нажмите «Вычислить»";
            // 
            // cardInput
            // 
            cardInput.BackColor = Color.White;
            cardInput.Controls.Add(lblNodes);
            cardInput.Controls.Add(dgvNodes);
            cardInput.Controls.Add(btnAddRow);
            cardInput.Controls.Add(btnRemoveRow);
            cardInput.Controls.Add(lblFunc);
            cardInput.Controls.Add(chkUseFunc);
            cardInput.Controls.Add(lblExp);
            cardInput.Controls.Add(nudA);
            cardInput.Controls.Add(lblSlash);
            cardInput.Controls.Add(nudB);
            cardInput.Controls.Add(btnFill);
            cardInput.Controls.Add(lblP);
            cardInput.Controls.Add(txtP);
            cardInput.Controls.Add(btnCalc);
            cardInput.Location = new Point(24, 92);
            cardInput.Name = "cardInput";
            cardInput.Size = new Size(380, 612);
            cardInput.TabIndex = 2;
            // 
            // lblNodes
            // 
            lblNodes.AutoSize = true;
            lblNodes.BackColor = Color.White;
            lblNodes.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblNodes.ForeColor = Color.FromArgb(52, 58, 82);
            lblNodes.Location = new Point(20, 16);
            lblNodes.Name = "lblNodes";
            lblNodes.Size = new Size(163, 21);
            lblNodes.TabIndex = 0;
            lblNodes.Text = "Узлы интерполяции";
            // 
            // dgvNodes
            // 
            dgvNodes.AllowUserToAddRows = false;
            dgvNodes.AllowUserToDeleteRows = false;
            dgvNodes.AllowUserToResizeColumns = false;
            dgvNodes.AllowUserToResizeRows = false;
            dgvNodes.BackgroundColor = Color.White;
            dgvNodes.BorderStyle = BorderStyle.None;
            dgvNodes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNodes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 238, 253);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(94, 80, 200);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(240, 238, 253);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(94, 80, 200);
            dgvNodes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvNodes.ColumnHeadersHeight = 34;
            dgvNodes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNodes.Columns.AddRange(new DataGridViewColumn[] { colIndex, colX, colY });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 58, 82);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(232, 228, 252);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 58, 82);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvNodes.DefaultCellStyle = dataGridViewCellStyle2;
            dgvNodes.EnableHeadersVisualStyles = false;
            dgvNodes.GridColor = Color.FromArgb(236, 239, 247);
            dgvNodes.Location = new Point(20, 50);
            dgvNodes.MultiSelect = false;
            dgvNodes.Name = "dgvNodes";
            dgvNodes.RowHeadersVisible = false;
            dgvNodes.RowTemplate.Height = 32;
            dgvNodes.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvNodes.Size = new Size(340, 180);
            dgvNodes.TabIndex = 1;
            // 
            // colIndex
            // 
            colIndex.HeaderText = "i";
            colIndex.Name = "colIndex";
            colIndex.ReadOnly = true;
            colIndex.SortMode = DataGridViewColumnSortMode.NotSortable;
            colIndex.Width = 50;
            // 
            // colX
            // 
            colX.HeaderText = "xᵢ";
            colX.Name = "colX";
            colX.SortMode = DataGridViewColumnSortMode.NotSortable;
            colX.Width = 145;
            // 
            // colY
            // 
            colY.HeaderText = "yᵢ = f(xᵢ)";
            colY.Name = "colY";
            colY.SortMode = DataGridViewColumnSortMode.NotSortable;
            colY.Width = 145;
            // 
            // btnAddRow
            // 
            btnAddRow.Location = new Point(20, 240);
            btnAddRow.Name = "btnAddRow";
            btnAddRow.Size = new Size(165, 34);
            btnAddRow.TabIndex = 2;
            btnAddRow.Text = "+ Добавить узел";
            btnAddRow.Click += btnAddRow_Click;
            // 
            // btnRemoveRow
            // 
            btnRemoveRow.Location = new Point(195, 240);
            btnRemoveRow.Name = "btnRemoveRow";
            btnRemoveRow.Size = new Size(165, 34);
            btnRemoveRow.TabIndex = 3;
            btnRemoveRow.Text = "− Удалить узел";
            btnRemoveRow.Click += btnRemoveRow_Click;
            // 
            // lblFunc
            // 
            lblFunc.AutoSize = true;
            lblFunc.BackColor = Color.White;
            lblFunc.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblFunc.ForeColor = Color.FromArgb(52, 58, 82);
            lblFunc.Location = new Point(20, 296);
            lblFunc.Name = "lblFunc";
            lblFunc.Size = new Size(104, 21);
            lblFunc.TabIndex = 4;
            lblFunc.Text = "Функция f(x)";
            // 
            // chkUseFunc
            // 
            chkUseFunc.AutoSize = true;
            chkUseFunc.BackColor = Color.White;
            chkUseFunc.Checked = true;
            chkUseFunc.CheckState = CheckState.Checked;
            chkUseFunc.ForeColor = Color.FromArgb(52, 58, 82);
            chkUseFunc.Location = new Point(22, 328);
            chkUseFunc.Name = "chkUseFunc";
            chkUseFunc.Size = new Size(327, 21);
            chkUseFunc.TabIndex = 5;
            chkUseFunc.Text = "f(x) задана формулой (иначе y вводятся вручную)";
            chkUseFunc.UseVisualStyleBackColor = false;
            chkUseFunc.CheckedChanged += chkUseFunc_CheckedChanged;
            // 
            // lblExp
            // 
            lblExp.AutoSize = true;
            lblExp.BackColor = Color.White;
            lblExp.ForeColor = Color.FromArgb(52, 58, 82);
            lblExp.Location = new Point(20, 368);
            lblExp.Name = "lblExp";
            lblExp.Size = new Size(159, 17);
            lblExp.TabIndex = 6;
            lblExp.Text = "f(x) = (ln x) ^ (a / b),   a =";
            // 
            // nudA
            // 
            nudA.Location = new Point(200, 364);
            nudA.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudA.Name = "nudA";
            nudA.Size = new Size(56, 25);
            nudA.TabIndex = 7;
            nudA.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSlash
            // 
            lblSlash.AutoSize = true;
            lblSlash.BackColor = Color.White;
            lblSlash.ForeColor = Color.FromArgb(52, 58, 82);
            lblSlash.Location = new Point(262, 368);
            lblSlash.Name = "lblSlash";
            lblSlash.Size = new Size(29, 17);
            lblSlash.TabIndex = 8;
            lblSlash.Text = "b =";
            // 
            // nudB
            // 
            nudB.Location = new Point(294, 364);
            nudB.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudB.Name = "nudB";
            nudB.Size = new Size(56, 25);
            nudB.TabIndex = 9;
            nudB.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnFill
            // 
            btnFill.Location = new Point(20, 406);
            btnFill.Name = "btnFill";
            btnFill.Size = new Size(340, 36);
            btnFill.TabIndex = 10;
            btnFill.Text = "Заполнить yᵢ по формуле";
            btnFill.Click += btnFill_Click;
            // 
            // lblP
            // 
            lblP.AutoSize = true;
            lblP.BackColor = Color.White;
            lblP.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblP.ForeColor = Color.FromArgb(52, 58, 82);
            lblP.Location = new Point(20, 468);
            lblP.Name = "lblP";
            lblP.Size = new Size(220, 21);
            lblP.TabIndex = 11;
            lblP.Text = "Точка p, где ищем значение";
            // 
            // txtP
            // 
            txtP.BackColor = Color.FromArgb(247, 248, 253);
            txtP.BorderStyle = BorderStyle.FixedSingle;
            txtP.Font = new Font("Segoe UI", 12F);
            txtP.ForeColor = Color.FromArgb(52, 58, 82);
            txtP.Location = new Point(20, 500);
            txtP.Name = "txtP";
            txtP.Size = new Size(340, 29);
            txtP.TabIndex = 12;
            txtP.Text = "2,9";
            txtP.TextAlign = HorizontalAlignment.Center;
            txtP.TextChanged += txtP_TextChanged;
            // 
            // btnCalc
            // 
            btnCalc.BackColor = Color.FromArgb(124, 108, 230);
            btnCalc.Cursor = Cursors.Hand;
            btnCalc.FlatAppearance.BorderSize = 0;
            btnCalc.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 88, 215);
            btnCalc.FlatStyle = FlatStyle.Flat;
            btnCalc.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCalc.ForeColor = Color.White;
            btnCalc.Location = new Point(20, 548);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(340, 46);
            btnCalc.TabIndex = 13;
            btnCalc.Text = "Вычислить";
            btnCalc.UseVisualStyleBackColor = false;
            btnCalc.Click += btnCalc_Click;
            // 
            // cardPlot
            // 
            cardPlot.BackColor = Color.White;
            cardPlot.Controls.Add(lblPlotTitle);
            cardPlot.Controls.Add(plot);
            cardPlot.Location = new Point(420, 92);
            cardPlot.Name = "cardPlot";
            cardPlot.Size = new Size(756, 340);
            cardPlot.TabIndex = 3;
            // 
            // lblPlotTitle
            // 
            lblPlotTitle.AutoSize = true;
            lblPlotTitle.BackColor = Color.White;
            lblPlotTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblPlotTitle.ForeColor = Color.FromArgb(52, 58, 82);
            lblPlotTitle.Location = new Point(20, 14);
            lblPlotTitle.Name = "lblPlotTitle";
            lblPlotTitle.Size = new Size(65, 21);
            lblPlotTitle.TabIndex = 0;
            lblPlotTitle.Text = "График";
            // 
            // plot
            // 
            plot.BackColor = Color.White;
            plot.Location = new Point(14, 46);
            plot.Name = "plot";
            plot.Size = new Size(728, 282);
            plot.TabIndex = 1;
            // 
            // cardResult
            // 
            cardResult.BackColor = Color.White;
            cardResult.Controls.Add(lblResultTitle);
            cardResult.Controls.Add(rtbResult);
            cardResult.Location = new Point(420, 448);
            cardResult.Name = "cardResult";
            cardResult.Size = new Size(756, 256);
            cardResult.TabIndex = 4;
            // 
            // lblResultTitle
            // 
            lblResultTitle.AutoSize = true;
            lblResultTitle.BackColor = Color.White;
            lblResultTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblResultTitle.ForeColor = Color.FromArgb(52, 58, 82);
            lblResultTitle.Location = new Point(20, 14);
            lblResultTitle.Name = "lblResultTitle";
            lblResultTitle.Size = new Size(171, 21);
            lblResultTitle.TabIndex = 0;
            lblResultTitle.Text = "Формулы и результат";
            // 
            // rtbResult
            // 
            rtbResult.BackColor = Color.White;
            rtbResult.BorderStyle = BorderStyle.None;
            rtbResult.Location = new Point(20, 46);
            rtbResult.Name = "rtbResult";
            rtbResult.ReadOnly = true;
            rtbResult.Size = new Size(716, 196);
            rtbResult.TabIndex = 1;
            rtbResult.TabStop = false;
            rtbResult.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 251);
            ClientSize = new Size(1200, 722);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(cardInput);
            Controls.Add(cardPlot);
            Controls.Add(cardResult);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Аппроксимация полиномом Лагранжа";
            Load += Form1_Load;
            cardInput.ResumeLayout(false);
            cardInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNodes).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudA).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudB).EndInit();
            cardPlot.ResumeLayout(false);
            cardPlot.PerformLayout();
            cardResult.ResumeLayout(false);
            cardResult.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private static void StyleSoftButton(System.Windows.Forms.Button b)
        {
            b.BackColor = System.Drawing.Color.FromArgb(238, 236, 252);
            b.Cursor = System.Windows.Forms.Cursors.Hand;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 220, 248);
            b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            b.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            b.ForeColor = System.Drawing.Color.FromArgb(94, 80, 200);
            b.UseVisualStyleBackColor = false;
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private CardPanel cardInput;
        private System.Windows.Forms.Label lblNodes;
        private System.Windows.Forms.DataGridView dgvNodes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn colX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colY;
        private System.Windows.Forms.Button btnAddRow;
        private System.Windows.Forms.Button btnRemoveRow;
        private System.Windows.Forms.Label lblFunc;
        private System.Windows.Forms.CheckBox chkUseFunc;
        private System.Windows.Forms.Label lblExp;
        private System.Windows.Forms.NumericUpDown nudA;
        private System.Windows.Forms.Label lblSlash;
        private System.Windows.Forms.NumericUpDown nudB;
        private System.Windows.Forms.Button btnFill;
        private System.Windows.Forms.Label lblP;
        private System.Windows.Forms.TextBox txtP;
        private System.Windows.Forms.Button btnCalc;
        private CardPanel cardPlot;
        private System.Windows.Forms.Label lblPlotTitle;
        private PlotPanel plot;
        private CardPanel cardResult;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.RichTextBox rtbResult;
    }
}
