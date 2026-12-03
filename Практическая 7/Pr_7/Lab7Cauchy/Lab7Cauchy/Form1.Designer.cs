namespace Lab7Cauchy
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.cardInput = new System.Windows.Forms.Panel();
            this.lblEquation = new System.Windows.Forms.Label();
            this.lblFormula = new System.Windows.Forms.Label();
            this.lblN = new System.Windows.Forms.Label();
            this.txtN = new System.Windows.Forms.TextBox();
            this.lblX0 = new System.Windows.Forms.Label();
            this.txtX0 = new System.Windows.Forms.TextBox();
            this.lblY0 = new System.Windows.Forms.Label();
            this.txtY0 = new System.Windows.Forms.TextBox();
            this.lblXn = new System.Windows.Forms.Label();
            this.txtXn = new System.Windows.Forms.TextBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.txtCount = new System.Windows.Forms.TextBox();
            this.btnCalc = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblAnswer = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.cardGraph = new System.Windows.Forms.Panel();
            this.lblGraph = new System.Windows.Forms.Label();
            this.picGraph = new System.Windows.Forms.PictureBox();
            this.cardTables = new System.Windows.Forms.Panel();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabSummary = new System.Windows.Forms.TabPage();
            this.dgvSummary = new System.Windows.Forms.DataGridView();
            this.tabEuler = new System.Windows.Forms.TabPage();
            this.dgvEuler = new System.Windows.Forms.DataGridView();
            this.tabEuler2 = new System.Windows.Forms.TabPage();
            this.dgvEuler2 = new System.Windows.Forms.DataGridView();
            this.tabImproved = new System.Windows.Forms.TabPage();
            this.dgvImproved = new System.Windows.Forms.DataGridView();
            this.tabRunge = new System.Windows.Forms.TabPage();
            this.dgvRunge = new System.Windows.Forms.DataGridView();
            this.cardInput.SuspendLayout();
            this.cardGraph.SuspendLayout();
            this.cardTables.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tabSummary.SuspendLayout();
            this.tabEuler.SuspendLayout();
            this.tabEuler2.SuspendLayout();
            this.tabImproved.SuspendLayout();
            this.tabRunge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGraph)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEuler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEuler2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvImproved)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRunge)).BeginInit();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 19F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(47, 54, 82);
            this.lblTitle.Location = new System.Drawing.Point(26, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Решение задачи Коши";
            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(125, 133, 170);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 54);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Вариант 6. Проверьте данные и нажмите «Вычислить»";
            // cardInput
            this.cardInput.BackColor = System.Drawing.Color.White;
            this.cardInput.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblEquation, this.lblFormula, this.lblN, this.txtN,
                this.lblX0, this.txtX0, this.lblY0, this.txtY0,
                this.lblXn, this.txtXn, this.lblCount, this.txtCount,
                this.btnCalc, this.btnReset, this.lblAnswer, this.lblResult });
            this.cardInput.Location = new System.Drawing.Point(24, 90);
            this.cardInput.Name = "cardInput";
            this.cardInput.Size = new System.Drawing.Size(340, 590);
            // lblEquation
            this.lblEquation.AutoSize = true;
            this.lblEquation.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblEquation.Location = new System.Drawing.Point(18, 15);
            this.lblEquation.Name = "lblEquation";
            this.lblEquation.Text = "Уравнение";
            // lblFormula
            this.lblFormula.BackColor = System.Drawing.Color.FromArgb(240, 238, 253);
            this.lblFormula.ForeColor = System.Drawing.Color.FromArgb(94, 76, 190);
            this.lblFormula.Location = new System.Drawing.Point(20, 50);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Size = new System.Drawing.Size(300, 38);
            this.lblFormula.Text = "y′ = 10·√y + sin(x / N)";
            this.lblFormula.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // N
            this.lblN.AutoSize = true;
            this.lblN.Location = new System.Drawing.Point(20, 108);
            this.lblN.Name = "lblN";
            this.lblN.Text = "Параметр N";
            this.txtN.Location = new System.Drawing.Point(190, 105);
            this.txtN.Name = "txtN";
            this.txtN.Size = new System.Drawing.Size(130, 25);
            this.txtN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // x0
            this.lblX0.AutoSize = true;
            this.lblX0.Location = new System.Drawing.Point(20, 148);
            this.lblX0.Name = "lblX0";
            this.lblX0.Text = "Начало x₀";
            this.txtX0.Location = new System.Drawing.Point(190, 145);
            this.txtX0.Name = "txtX0";
            this.txtX0.Size = new System.Drawing.Size(130, 25);
            this.txtX0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // y0
            this.lblY0.AutoSize = true;
            this.lblY0.Location = new System.Drawing.Point(20, 188);
            this.lblY0.Name = "lblY0";
            this.lblY0.Text = "Условие y(x₀)";
            this.txtY0.Location = new System.Drawing.Point(190, 185);
            this.txtY0.Name = "txtY0";
            this.txtY0.Size = new System.Drawing.Size(130, 25);
            this.txtY0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // xn
            this.lblXn.AutoSize = true;
            this.lblXn.Location = new System.Drawing.Point(20, 228);
            this.lblXn.Name = "lblXn";
            this.lblXn.Text = "Конец xₙ";
            this.txtXn.Location = new System.Drawing.Point(190, 225);
            this.txtXn.Name = "txtXn";
            this.txtXn.Size = new System.Drawing.Size(130, 25);
            this.txtXn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // count
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(20, 268);
            this.lblCount.Name = "lblCount";
            this.lblCount.Text = "Число частей n";
            this.txtCount.Location = new System.Drawing.Point(190, 265);
            this.txtCount.Name = "txtCount";
            this.txtCount.Size = new System.Drawing.Size(130, 25);
            this.txtCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // btnCalc
            this.btnCalc.BackColor = System.Drawing.Color.FromArgb(124, 108, 231);
            this.btnCalc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalc.FlatAppearance.BorderSize = 0;
            this.btnCalc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalc.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnCalc.ForeColor = System.Drawing.Color.White;
            this.btnCalc.Location = new System.Drawing.Point(20, 315);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(300, 46);
            this.btnCalc.Text = "Вычислить";
            this.btnCalc.UseVisualStyleBackColor = false;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // btnReset
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 195, 235);
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Location = new System.Drawing.Point(20, 372);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(300, 36);
            this.btnReset.Text = "Данные по умолчанию";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // lblAnswer
            this.lblAnswer.AutoSize = true;
            this.lblAnswer.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblAnswer.Location = new System.Drawing.Point(18, 428);
            this.lblAnswer.Name = "lblAnswer";
            this.lblAnswer.Text = "Результат в точке xₙ";
            // lblResult
            this.lblResult.BackColor = System.Drawing.Color.FromArgb(248, 248, 254);
            this.lblResult.Font = new System.Drawing.Font("Consolas", 10F);
            this.lblResult.Location = new System.Drawing.Point(20, 460);
            this.lblResult.Name = "lblResult";
            this.lblResult.Padding = new System.Windows.Forms.Padding(8);
            this.lblResult.Size = new System.Drawing.Size(300, 112);
            // cardGraph
            this.cardGraph.BackColor = System.Drawing.Color.White;
            this.cardGraph.Controls.Add(this.lblGraph);
            this.cardGraph.Controls.Add(this.picGraph);
            this.cardGraph.Location = new System.Drawing.Point(380, 90);
            this.cardGraph.Name = "cardGraph";
            this.cardGraph.Size = new System.Drawing.Size(756, 300);
            // lblGraph
            this.lblGraph.AutoSize = true;
            this.lblGraph.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblGraph.Location = new System.Drawing.Point(18, 12);
            this.lblGraph.Name = "lblGraph";
            this.lblGraph.Text = "График";
            // picGraph
            this.picGraph.Location = new System.Drawing.Point(16, 44);
            this.picGraph.Name = "picGraph";
            this.picGraph.Size = new System.Drawing.Size(724, 242);
            this.picGraph.TabStop = false;
            this.picGraph.Paint += new System.Windows.Forms.PaintEventHandler(this.picGraph_Paint);
            // cardTables
            this.cardTables.BackColor = System.Drawing.Color.White;
            this.cardTables.Controls.Add(this.tabs);
            this.cardTables.Location = new System.Drawing.Point(380, 406);
            this.cardTables.Name = "cardTables";
            this.cardTables.Size = new System.Drawing.Size(756, 274);
            // tabs
            this.tabs.Controls.Add(this.tabSummary);
            this.tabs.Controls.Add(this.tabEuler);
            this.tabs.Controls.Add(this.tabEuler2);
            this.tabs.Controls.Add(this.tabImproved);
            this.tabs.Controls.Add(this.tabRunge);
            this.tabs.Location = new System.Drawing.Point(12, 12);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(732, 250);
            // вкладки
            this.tabSummary.Controls.Add(this.dgvSummary);
            this.tabSummary.Name = "tabSummary";
            this.tabSummary.Text = "Сравнение";
            this.dgvSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSummary.Name = "dgvSummary";
            this.tabEuler.Controls.Add(this.dgvEuler);
            this.tabEuler.Name = "tabEuler";
            this.tabEuler.Text = "Эйлер (n)";
            this.dgvEuler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEuler.Name = "dgvEuler";
            this.tabEuler2.Controls.Add(this.dgvEuler2);
            this.tabEuler2.Name = "tabEuler2";
            this.tabEuler2.Text = "Эйлер (2n)";
            this.dgvEuler2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEuler2.Name = "dgvEuler2";
            this.tabImproved.Controls.Add(this.dgvImproved);
            this.tabImproved.Name = "tabImproved";
            this.tabImproved.Text = "Улучшенный Эйлер";
            this.dgvImproved.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvImproved.Name = "dgvImproved";
            this.tabRunge.Controls.Add(this.dgvRunge);
            this.tabRunge.Name = "tabRunge";
            this.tabRunge.Text = "Рунге – Кутта 3";
            this.dgvRunge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRunge.Name = "dgvRunge";
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 251);
            this.ClientSize = new System.Drawing.Size(1160, 700);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.cardInput);
            this.Controls.Add(this.cardGraph);
            this.Controls.Add(this.cardTables);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(47, 54, 82);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Задача Коши";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.cardInput.ResumeLayout(false);
            this.cardInput.PerformLayout();
            this.cardGraph.ResumeLayout(false);
            this.cardGraph.PerformLayout();
            this.cardTables.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.tabSummary.ResumeLayout(false);
            this.tabEuler.ResumeLayout(false);
            this.tabEuler2.ResumeLayout(false);
            this.tabImproved.ResumeLayout(false);
            this.tabRunge.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picGraph)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEuler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEuler2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvImproved)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRunge)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel cardInput, cardGraph, cardTables;
        private System.Windows.Forms.Label lblTitle, lblSubtitle, lblEquation, lblFormula;
        private System.Windows.Forms.Label lblN, lblX0, lblY0, lblXn, lblCount;
        private System.Windows.Forms.Label lblAnswer, lblResult, lblGraph;
        private System.Windows.Forms.TextBox txtN, txtX0, txtY0, txtXn, txtCount;
        private System.Windows.Forms.Button btnCalc, btnReset;
        private System.Windows.Forms.PictureBox picGraph;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabSummary, tabEuler, tabEuler2, tabImproved, tabRunge;
        private System.Windows.Forms.DataGridView dgvSummary, dgvEuler, dgvEuler2, dgvImproved, dgvRunge;
    }
}