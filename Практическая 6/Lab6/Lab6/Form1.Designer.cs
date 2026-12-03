namespace Lab6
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
            this.pnlHeader = new Lab6.RoundedPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnIter = new Lab6.RoundedButton();
            this.btnSeidel = new Lab6.RoundedButton();
            this.pnlInput = new Lab6.RoundedPanel();
            this.lblInputTitle = new System.Windows.Forms.Label();
            this.dgvA = new System.Windows.Forms.DataGridView();
            this.lblN = new System.Windows.Forms.Label();
            this.numN = new System.Windows.Forms.NumericUpDown();
            this.lblEps = new System.Windows.Forms.Label();
            this.numEps = new System.Windows.Forms.NumericUpDown();
            this.lblMaxIter = new System.Windows.Forms.Label();
            this.numMaxIter = new System.Windows.Forms.NumericUpDown();
            this.btnVariant = new Lab6.RoundedButton();
            this.btnSolve = new Lab6.RoundedButton();
            this.pnlTransform = new Lab6.RoundedPanel();
            this.lblTransformTitle = new System.Windows.Forms.Label();
            this.rtbTransform = new System.Windows.Forms.RichTextBox();
            this.dgvB = new System.Windows.Forms.DataGridView();
            this.pnlConv = new Lab6.RoundedPanel();
            this.lblConvTitle = new System.Windows.Forms.Label();
            this.rtbConv = new System.Windows.Forms.RichTextBox();
            this.pnlIter = new Lab6.RoundedPanel();
            this.lblIterTitle = new System.Windows.Forms.Label();
            this.dgvIter = new System.Windows.Forms.DataGridView();
            this.pnlAnswer = new Lab6.RoundedPanel();
            this.lblAnswerTitle = new System.Windows.Forms.Label();
            this.rtbAnswer = new System.Windows.Forms.RichTextBox();
            this.pnlHeader.SuspendLayout();
            this.pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEps)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxIter)).BeginInit();
            this.pnlTransform.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvB)).BeginInit();
            this.pnlConv.SuspendLayout();
            this.pnlIter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIter)).BeginInit();
            this.pnlAnswer.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.btnIter);
            this.pnlHeader.Controls.Add(this.btnSeidel);
            this.pnlHeader.Location = new System.Drawing.Point(20, 15);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1266, 78);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblTitle.Location = new System.Drawing.Point(24, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Лабораторная работа № 6 — Численное решение систем линейных уравнений";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.White;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new System.Drawing.Point(26, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Вариант 6 · Вычислительная математика";
            // 
            // btnIter
            // 
            this.btnIter.Location = new System.Drawing.Point(800, 18);
            this.btnIter.Name = "btnIter";
            this.btnIter.Size = new System.Drawing.Size(220, 42);
            this.btnIter.TabIndex = 1;
            this.btnIter.Text = "Метод простой итерации";
            this.btnIter.Click += new System.EventHandler(this.btnIter_Click);
            // 
            // btnSeidel
            // 
            this.btnSeidel.Location = new System.Drawing.Point(1030, 18);
            this.btnSeidel.Name = "btnSeidel";
            this.btnSeidel.Size = new System.Drawing.Size(210, 42);
            this.btnSeidel.TabIndex = 2;
            this.btnSeidel.Text = "Метод Зейделя";
            this.btnSeidel.Click += new System.EventHandler(this.btnSeidel_Click);
            // 
            // pnlInput
            // 
            this.pnlInput.Controls.Add(this.lblInputTitle);
            this.pnlInput.Controls.Add(this.dgvA);
            this.pnlInput.Controls.Add(this.lblN);
            this.pnlInput.Controls.Add(this.numN);
            this.pnlInput.Controls.Add(this.lblEps);
            this.pnlInput.Controls.Add(this.numEps);
            this.pnlInput.Controls.Add(this.lblMaxIter);
            this.pnlInput.Controls.Add(this.numMaxIter);
            this.pnlInput.Controls.Add(this.btnVariant);
            this.pnlInput.Controls.Add(this.btnSolve);
            this.pnlInput.Location = new System.Drawing.Point(20, 108);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(406, 318);
            this.pnlInput.TabIndex = 1;
            // 
            // lblInputTitle
            // 
            this.lblInputTitle.AutoSize = true;
            this.lblInputTitle.BackColor = System.Drawing.Color.White;
            this.lblInputTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblInputTitle.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblInputTitle.Location = new System.Drawing.Point(20, 14);
            this.lblInputTitle.Name = "lblInputTitle";
            this.lblInputTitle.Text = "① Исходные данные  A·x = b";
            // 
            // dgvA
            // 
            this.dgvA.AllowUserToAddRows = false;
            this.dgvA.AllowUserToDeleteRows = false;
            this.dgvA.AllowUserToResizeRows = false;
            this.dgvA.Location = new System.Drawing.Point(20, 48);
            this.dgvA.Name = "dgvA";
            this.dgvA.RowHeadersVisible = false;
            this.dgvA.Size = new System.Drawing.Size(362, 140);
            this.dgvA.TabIndex = 1;
            // 
            // lblN
            // 
            this.lblN.AutoSize = true;
            this.lblN.BackColor = System.Drawing.Color.White;
            this.lblN.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblN.Location = new System.Drawing.Point(20, 204);
            this.lblN.Name = "lblN";
            this.lblN.Text = "Порядок n:";
            // 
            // numN
            // 
            this.numN.Location = new System.Drawing.Point(100, 200);
            this.numN.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numN.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.numN.Name = "numN";
            this.numN.Size = new System.Drawing.Size(55, 25);
            this.numN.TabIndex = 2;
            this.numN.Value = new decimal(new int[] { 4, 0, 0, 0 });
            this.numN.ValueChanged += new System.EventHandler(this.numN_ValueChanged);
            // 
            // lblEps
            // 
            this.lblEps.AutoSize = true;
            this.lblEps.BackColor = System.Drawing.Color.White;
            this.lblEps.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblEps.Location = new System.Drawing.Point(200, 204);
            this.lblEps.Name = "lblEps";
            this.lblEps.Text = "Точность ε:";
            // 
            // numEps
            // 
            this.numEps.DecimalPlaces = 5;
            this.numEps.Increment = new decimal(new int[] { 1, 0, 0, 262144 });
            this.numEps.Location = new System.Drawing.Point(285, 200);
            this.numEps.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numEps.Minimum = new decimal(new int[] { 1, 0, 0, 327680 });
            this.numEps.Name = "numEps";
            this.numEps.Size = new System.Drawing.Size(97, 25);
            this.numEps.TabIndex = 3;
            this.numEps.Value = new decimal(new int[] { 1, 0, 0, 196608 });
            // 
            // lblMaxIter
            // 
            this.lblMaxIter.AutoSize = true;
            this.lblMaxIter.BackColor = System.Drawing.Color.White;
            this.lblMaxIter.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblMaxIter.Location = new System.Drawing.Point(20, 242);
            this.lblMaxIter.Name = "lblMaxIter";
            this.lblMaxIter.Text = "Макс. число итераций:";
            // 
            // numMaxIter
            // 
            this.numMaxIter.Location = new System.Drawing.Point(180, 238);
            this.numMaxIter.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numMaxIter.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMaxIter.Name = "numMaxIter";
            this.numMaxIter.Size = new System.Drawing.Size(80, 25);
            this.numMaxIter.TabIndex = 4;
            this.numMaxIter.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // btnVariant
            // 
            this.btnVariant.FillColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.btnVariant.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.btnVariant.HoverColor = System.Drawing.Color.FromArgb(191, 219, 254);
            this.btnVariant.Location = new System.Drawing.Point(20, 272);
            this.btnVariant.Name = "btnVariant";
            this.btnVariant.Size = new System.Drawing.Size(170, 36);
            this.btnVariant.TabIndex = 5;
            this.btnVariant.Text = "Вариант 6 (по умолч.)";
            this.btnVariant.Click += new System.EventHandler(this.btnVariant_Click);
            // 
            // btnSolve
            // 
            this.btnSolve.Location = new System.Drawing.Point(204, 272);
            this.btnSolve.Name = "btnSolve";
            this.btnSolve.Size = new System.Drawing.Size(178, 36);
            this.btnSolve.TabIndex = 6;
            this.btnSolve.Text = "▶  Решить";
            this.btnSolve.Click += new System.EventHandler(this.btnSolve_Click);
            // 
            // pnlTransform
            // 
            this.pnlTransform.Controls.Add(this.lblTransformTitle);
            this.pnlTransform.Controls.Add(this.rtbTransform);
            this.pnlTransform.Controls.Add(this.dgvB);
            this.pnlTransform.Location = new System.Drawing.Point(436, 108);
            this.pnlTransform.Name = "pnlTransform";
            this.pnlTransform.Size = new System.Drawing.Size(456, 318);
            this.pnlTransform.TabIndex = 2;
            // 
            // lblTransformTitle
            // 
            this.lblTransformTitle.AutoSize = true;
            this.lblTransformTitle.BackColor = System.Drawing.Color.White;
            this.lblTransformTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblTransformTitle.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblTransformTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTransformTitle.Name = "lblTransformTitle";
            this.lblTransformTitle.Text = "② Приведение к виду x = B·x + c";
            // 
            // rtbTransform
            // 
            this.rtbTransform.BackColor = System.Drawing.Color.FromArgb(244, 248, 255);
            this.rtbTransform.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbTransform.Location = new System.Drawing.Point(20, 48);
            this.rtbTransform.Name = "rtbTransform";
            this.rtbTransform.ReadOnly = true;
            this.rtbTransform.Size = new System.Drawing.Size(414, 140);
            this.rtbTransform.TabIndex = 1;
            this.rtbTransform.Text = "";
            // 
            // dgvB
            // 
            this.dgvB.AllowUserToAddRows = false;
            this.dgvB.AllowUserToDeleteRows = false;
            this.dgvB.AllowUserToResizeRows = false;
            this.dgvB.Location = new System.Drawing.Point(20, 198);
            this.dgvB.Name = "dgvB";
            this.dgvB.ReadOnly = true;
            this.dgvB.RowHeadersVisible = false;
            this.dgvB.Size = new System.Drawing.Size(414, 104);
            this.dgvB.TabIndex = 2;
            // 
            // pnlConv
            // 
            this.pnlConv.Controls.Add(this.lblConvTitle);
            this.pnlConv.Controls.Add(this.rtbConv);
            this.pnlConv.Location = new System.Drawing.Point(902, 108);
            this.pnlConv.Name = "pnlConv";
            this.pnlConv.Size = new System.Drawing.Size(384, 318);
            this.pnlConv.TabIndex = 3;
            // 
            // lblConvTitle
            // 
            this.lblConvTitle.AutoSize = true;
            this.lblConvTitle.BackColor = System.Drawing.Color.White;
            this.lblConvTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblConvTitle.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblConvTitle.Location = new System.Drawing.Point(20, 14);
            this.lblConvTitle.Name = "lblConvTitle";
            this.lblConvTitle.Text = "③ Условие сходимости";
            // 
            // rtbConv
            // 
            this.rtbConv.BackColor = System.Drawing.Color.FromArgb(244, 248, 255);
            this.rtbConv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbConv.Location = new System.Drawing.Point(20, 48);
            this.rtbConv.Name = "rtbConv";
            this.rtbConv.ReadOnly = true;
            this.rtbConv.Size = new System.Drawing.Size(344, 254);
            this.rtbConv.TabIndex = 1;
            this.rtbConv.Text = "";
            // 
            // pnlIter
            // 
            this.pnlIter.Controls.Add(this.lblIterTitle);
            this.pnlIter.Controls.Add(this.dgvIter);
            this.pnlIter.Location = new System.Drawing.Point(20, 438);
            this.pnlIter.Name = "pnlIter";
            this.pnlIter.Size = new System.Drawing.Size(872, 446);
            this.pnlIter.TabIndex = 4;
            // 
            // lblIterTitle
            // 
            this.lblIterTitle.AutoSize = true;
            this.lblIterTitle.BackColor = System.Drawing.Color.White;
            this.lblIterTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblIterTitle.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblIterTitle.Location = new System.Drawing.Point(20, 14);
            this.lblIterTitle.Name = "lblIterTitle";
            this.lblIterTitle.Text = "④ Итерационный процесс";
            // 
            // dgvIter
            // 
            this.dgvIter.AllowUserToAddRows = false;
            this.dgvIter.AllowUserToDeleteRows = false;
            this.dgvIter.AllowUserToResizeRows = false;
            this.dgvIter.Location = new System.Drawing.Point(20, 48);
            this.dgvIter.Name = "dgvIter";
            this.dgvIter.ReadOnly = true;
            this.dgvIter.RowHeadersVisible = false;
            this.dgvIter.Size = new System.Drawing.Size(830, 380);
            this.dgvIter.TabIndex = 1;
            // 
            // pnlAnswer
            // 
            this.pnlAnswer.Controls.Add(this.lblAnswerTitle);
            this.pnlAnswer.Controls.Add(this.rtbAnswer);
            this.pnlAnswer.Location = new System.Drawing.Point(902, 438);
            this.pnlAnswer.Name = "pnlAnswer";
            this.pnlAnswer.Size = new System.Drawing.Size(384, 446);
            this.pnlAnswer.TabIndex = 5;
            // 
            // lblAnswerTitle
            // 
            this.lblAnswerTitle.AutoSize = true;
            this.lblAnswerTitle.BackColor = System.Drawing.Color.White;
            this.lblAnswerTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblAnswerTitle.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblAnswerTitle.Location = new System.Drawing.Point(20, 14);
            this.lblAnswerTitle.Name = "lblAnswerTitle";
            this.lblAnswerTitle.Text = "⑤ Ответ и проверка";
            // 
            // rtbAnswer
            // 
            this.rtbAnswer.BackColor = System.Drawing.Color.FromArgb(244, 248, 255);
            this.rtbAnswer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbAnswer.Location = new System.Drawing.Point(20, 48);
            this.rtbAnswer.Name = "rtbAnswer";
            this.rtbAnswer.ReadOnly = true;
            this.rtbAnswer.Size = new System.Drawing.Size(344, 380);
            this.rtbAnswer.TabIndex = 1;
            this.rtbAnswer.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(238, 244, 255);
            this.ClientSize = new System.Drawing.Size(1306, 900);
            this.Controls.Add(this.pnlAnswer);
            this.Controls.Add(this.pnlIter);
            this.Controls.Add(this.pnlConv);
            this.Controls.Add(this.pnlTransform);
            this.Controls.Add(this.pnlInput);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа № 6 — Системы линейных уравнений";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEps)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxIter)).EndInit();
            this.pnlTransform.ResumeLayout(false);
            this.pnlTransform.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvB)).EndInit();
            this.pnlConv.ResumeLayout(false);
            this.pnlConv.PerformLayout();
            this.pnlIter.ResumeLayout(false);
            this.pnlIter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIter)).EndInit();
            this.pnlAnswer.ResumeLayout(false);
            this.pnlAnswer.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private RoundedPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private RoundedButton btnIter;
        private RoundedButton btnSeidel;
        private RoundedPanel pnlInput;
        private System.Windows.Forms.Label lblInputTitle;
        private System.Windows.Forms.DataGridView dgvA;
        private System.Windows.Forms.Label lblN;
        private System.Windows.Forms.NumericUpDown numN;
        private System.Windows.Forms.Label lblEps;
        private System.Windows.Forms.NumericUpDown numEps;
        private System.Windows.Forms.Label lblMaxIter;
        private System.Windows.Forms.NumericUpDown numMaxIter;
        private RoundedButton btnVariant;
        private RoundedButton btnSolve;
        private RoundedPanel pnlTransform;
        private System.Windows.Forms.Label lblTransformTitle;
        private System.Windows.Forms.RichTextBox rtbTransform;
        private System.Windows.Forms.DataGridView dgvB;
        private RoundedPanel pnlConv;
        private System.Windows.Forms.Label lblConvTitle;
        private System.Windows.Forms.RichTextBox rtbConv;
        private RoundedPanel pnlIter;
        private System.Windows.Forms.Label lblIterTitle;
        private System.Windows.Forms.DataGridView dgvIter;
        private RoundedPanel pnlAnswer;
        private System.Windows.Forms.Label lblAnswerTitle;
        private System.Windows.Forms.RichTextBox rtbAnswer;
    }
}