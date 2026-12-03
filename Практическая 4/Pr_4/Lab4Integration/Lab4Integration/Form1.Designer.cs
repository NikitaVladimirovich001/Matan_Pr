namespace Lab4Integration
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.panelInput = new System.Windows.Forms.Panel();
            this.lblData = new System.Windows.Forms.Label();
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.colX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCalc = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.cardLeft = new System.Windows.Forms.Panel();
            this.capLeft = new System.Windows.Forms.Label();
            this.valLeft = new System.Windows.Forms.Label();
            this.cardRight = new System.Windows.Forms.Panel();
            this.capRight = new System.Windows.Forms.Label();
            this.valRight = new System.Windows.Forms.Label();
            this.cardTrap = new System.Windows.Forms.Panel();
            this.capTrap = new System.Windows.Forms.Label();
            this.valTrap = new System.Windows.Forms.Label();
            this.cardSimpson = new System.Windows.Forms.Panel();
            this.capSimpson = new System.Windows.Forms.Label();
            this.valSimpson = new System.Windows.Forms.Label();
            this.cardCotes = new System.Windows.Forms.Panel();
            this.capCotes = new System.Windows.Forms.Label();
            this.valCotes = new System.Windows.Forms.Label();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabTable = new System.Windows.Forms.TabPage();
            this.dgvSteps = new System.Windows.Forms.DataGridView();
            this.tabSolution = new System.Windows.Forms.TabPage();
            this.rtbSolution = new System.Windows.Forms.RichTextBox();
            this.panelTop.SuspendLayout();
            this.panelInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.cardLeft.SuspendLayout();
            this.cardRight.SuspendLayout();
            this.cardTrap.SuspendLayout();
            this.cardSimpson.SuspendLayout();
            this.cardCotes.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tabTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSteps)).BeginInit();
            this.tabSolution.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(74, 124, 214);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblSubtitle);
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 80);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Численное интегрирование функций";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 234, 255);
            this.lblSubtitle.Location = new System.Drawing.Point(23, 48);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Лабораторная работа № 4  •  Вариант 6";
            // 
            // panelInput
            // 
            this.panelInput.BackColor = System.Drawing.Color.White;
            this.panelInput.Controls.Add(this.lblData);
            this.panelInput.Controls.Add(this.dgvData);
            this.panelInput.Controls.Add(this.btnCalc);
            this.panelInput.Controls.Add(this.btnReset);
            this.panelInput.Controls.Add(this.lblInfo);
            this.panelInput.Location = new System.Drawing.Point(20, 100);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(280, 520);
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblData.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.lblData.Location = new System.Drawing.Point(12, 12);
            this.lblData.Name = "lblData";
            this.lblData.Text = "Исходные данные";
            // 
            // dgvData
            // 
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AllowUserToDeleteRows = false;
            this.dgvData.AllowUserToResizeRows = false;
            this.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvData.ColumnHeadersHeight = 32;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colX,
                this.colY});
            this.dgvData.Location = new System.Drawing.Point(15, 45);
            this.dgvData.Name = "dgvData";
            this.dgvData.RowHeadersVisible = false;
            this.dgvData.RowTemplate.Height = 28;
            this.dgvData.Size = new System.Drawing.Size(250, 175);
            this.dgvData.TabIndex = 0;
            // 
            // colX
            // 
            this.colX.HeaderText = "x";
            this.colX.Name = "colX";
            this.colX.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colY
            // 
            this.colY.HeaderText = "y = f(x)";
            this.colY.Name = "colY";
            this.colY.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnCalc
            // 
            this.btnCalc.BackColor = System.Drawing.Color.FromArgb(74, 124, 214);
            this.btnCalc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalc.FlatAppearance.BorderSize = 0;
            this.btnCalc.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(55, 104, 192);
            this.btnCalc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalc.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnCalc.ForeColor = System.Drawing.Color.White;
            this.btnCalc.Location = new System.Drawing.Point(15, 238);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(250, 44);
            this.btnCalc.TabIndex = 1;
            this.btnCalc.Text = "Рассчитать";
            this.btnCalc.UseVisualStyleBackColor = false;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.White;
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(74, 124, 214);
            this.btnReset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.btnReset.Location = new System.Drawing.Point(15, 292);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(250, 38);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "Данные по умолчанию";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.BackColor = System.Drawing.Color.AliceBlue;
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.lblInfo.Location = new System.Drawing.Point(15, 348);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Padding = new System.Windows.Forms.Padding(10);
            this.lblInfo.Size = new System.Drawing.Size(250, 120);
            // 
            // cardLeft
            // 
            this.cardLeft.BackColor = System.Drawing.Color.White;
            this.cardLeft.Controls.Add(this.capLeft);
            this.cardLeft.Controls.Add(this.valLeft);
            this.cardLeft.Location = new System.Drawing.Point(320, 100);
            this.cardLeft.Name = "cardLeft";
            this.cardLeft.Size = new System.Drawing.Size(124, 85);
            // 
            // capLeft
            // 
            this.capLeft.Location = new System.Drawing.Point(0, 8);
            this.capLeft.Name = "capLeft";
            this.capLeft.Size = new System.Drawing.Size(124, 24);
            this.capLeft.Text = "Левые пр.";
            this.capLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // valLeft
            // 
            this.valLeft.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.valLeft.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.valLeft.Location = new System.Drawing.Point(0, 40);
            this.valLeft.Name = "valLeft";
            this.valLeft.Size = new System.Drawing.Size(124, 30);
            this.valLeft.Text = "—";
            this.valLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardRight
            // 
            this.cardRight.BackColor = System.Drawing.Color.White;
            this.cardRight.Controls.Add(this.capRight);
            this.cardRight.Controls.Add(this.valRight);
            this.cardRight.Location = new System.Drawing.Point(454, 100);
            this.cardRight.Name = "cardRight";
            this.cardRight.Size = new System.Drawing.Size(124, 85);
            // 
            // capRight
            // 
            this.capRight.Location = new System.Drawing.Point(0, 8);
            this.capRight.Name = "capRight";
            this.capRight.Size = new System.Drawing.Size(124, 24);
            this.capRight.Text = "Правые пр.";
            this.capRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // valRight
            // 
            this.valRight.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.valRight.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.valRight.Location = new System.Drawing.Point(0, 40);
            this.valRight.Name = "valRight";
            this.valRight.Size = new System.Drawing.Size(124, 30);
            this.valRight.Text = "—";
            this.valRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardTrap
            // 
            this.cardTrap.BackColor = System.Drawing.Color.White;
            this.cardTrap.Controls.Add(this.capTrap);
            this.cardTrap.Controls.Add(this.valTrap);
            this.cardTrap.Location = new System.Drawing.Point(588, 100);
            this.cardTrap.Name = "cardTrap";
            this.cardTrap.Size = new System.Drawing.Size(124, 85);
            // 
            // capTrap
            // 
            this.capTrap.Location = new System.Drawing.Point(0, 8);
            this.capTrap.Name = "capTrap";
            this.capTrap.Size = new System.Drawing.Size(124, 24);
            this.capTrap.Text = "Трапеции";
            this.capTrap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // valTrap
            // 
            this.valTrap.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.valTrap.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.valTrap.Location = new System.Drawing.Point(0, 40);
            this.valTrap.Name = "valTrap";
            this.valTrap.Size = new System.Drawing.Size(124, 30);
            this.valTrap.Text = "—";
            this.valTrap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardSimpson
            // 
            this.cardSimpson.BackColor = System.Drawing.Color.White;
            this.cardSimpson.Controls.Add(this.capSimpson);
            this.cardSimpson.Controls.Add(this.valSimpson);
            this.cardSimpson.Location = new System.Drawing.Point(722, 100);
            this.cardSimpson.Name = "cardSimpson";
            this.cardSimpson.Size = new System.Drawing.Size(124, 85);
            // 
            // capSimpson
            // 
            this.capSimpson.Location = new System.Drawing.Point(0, 8);
            this.capSimpson.Name = "capSimpson";
            this.capSimpson.Size = new System.Drawing.Size(124, 24);
            this.capSimpson.Text = "Симпсон";
            this.capSimpson.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // valSimpson
            // 
            this.valSimpson.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.valSimpson.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.valSimpson.Location = new System.Drawing.Point(0, 40);
            this.valSimpson.Name = "valSimpson";
            this.valSimpson.Size = new System.Drawing.Size(124, 30);
            this.valSimpson.Text = "—";
            this.valSimpson.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardCotes
            // 
            this.cardCotes.BackColor = System.Drawing.Color.White;
            this.cardCotes.Controls.Add(this.capCotes);
            this.cardCotes.Controls.Add(this.valCotes);
            this.cardCotes.Location = new System.Drawing.Point(856, 100);
            this.cardCotes.Name = "cardCotes";
            this.cardCotes.Size = new System.Drawing.Size(124, 85);
            // 
            // capCotes
            // 
            this.capCotes.Location = new System.Drawing.Point(0, 8);
            this.capCotes.Name = "capCotes";
            this.capCotes.Size = new System.Drawing.Size(124, 24);
            this.capCotes.Text = "Ньютон–Котес";
            this.capCotes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // valCotes
            // 
            this.valCotes.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.valCotes.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.valCotes.Location = new System.Drawing.Point(0, 40);
            this.valCotes.Name = "valCotes";
            this.valCotes.Size = new System.Drawing.Size(124, 30);
            this.valCotes.Text = "—";
            this.valCotes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabTable);
            this.tabs.Controls.Add(this.tabSolution);
            this.tabs.Location = new System.Drawing.Point(320, 200);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(660, 420);
            this.tabs.TabIndex = 3;
            // 
            // tabTable
            // 
            this.tabTable.BackColor = System.Drawing.Color.White;
            this.tabTable.Controls.Add(this.dgvSteps);
            this.tabTable.Name = "tabTable";
            this.tabTable.Padding = new System.Windows.Forms.Padding(8);
            this.tabTable.Text = "Таблица расчётов";
            // 
            // dgvSteps
            // 
            this.dgvSteps.AllowUserToAddRows = false;
            this.dgvSteps.AllowUserToDeleteRows = false;
            this.dgvSteps.AllowUserToResizeRows = false;
            this.dgvSteps.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSteps.ColumnHeadersHeight = 50;
            this.dgvSteps.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSteps.Name = "dgvSteps";
            this.dgvSteps.ReadOnly = true;
            this.dgvSteps.RowHeadersVisible = false;
            this.dgvSteps.RowTemplate.Height = 32;
            // 
            // tabSolution
            // 
            this.tabSolution.BackColor = System.Drawing.Color.White;
            this.tabSolution.Controls.Add(this.rtbSolution);
            this.tabSolution.Name = "tabSolution";
            this.tabSolution.Padding = new System.Windows.Forms.Padding(8);
            this.tabSolution.Text = "Ход решения";
            // 
            // rtbSolution
            // 
            this.rtbSolution.BackColor = System.Drawing.Color.White;
            this.rtbSolution.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbSolution.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbSolution.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.rtbSolution.Name = "rtbSolution";
            this.rtbSolution.ReadOnly = true;
            this.rtbSolution.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.cardLeft);
            this.Controls.Add(this.cardRight);
            this.Controls.Add(this.cardTrap);
            this.Controls.Add(this.cardSimpson);
            this.Controls.Add(this.cardCotes);
            this.Controls.Add(this.tabs);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа № 4";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.cardLeft.ResumeLayout(false);
            this.cardRight.ResumeLayout(false);
            this.cardTrap.ResumeLayout(false);
            this.cardSimpson.ResumeLayout(false);
            this.cardCotes.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.tabTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSteps)).EndInit();
            this.tabSolution.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.DataGridViewTextBoxColumn colX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colY;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Panel cardLeft;
        private System.Windows.Forms.Label capLeft;
        private System.Windows.Forms.Label valLeft;
        private System.Windows.Forms.Panel cardRight;
        private System.Windows.Forms.Label capRight;
        private System.Windows.Forms.Label valRight;
        private System.Windows.Forms.Panel cardTrap;
        private System.Windows.Forms.Label capTrap;
        private System.Windows.Forms.Label valTrap;
        private System.Windows.Forms.Panel cardSimpson;
        private System.Windows.Forms.Label capSimpson;
        private System.Windows.Forms.Label valSimpson;
        private System.Windows.Forms.Panel cardCotes;
        private System.Windows.Forms.Label capCotes;
        private System.Windows.Forms.Label valCotes;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabTable;
        private System.Windows.Forms.DataGridView dgvSteps;
        private System.Windows.Forms.TabPage tabSolution;
        private System.Windows.Forms.RichTextBox rtbSolution;
    }
}