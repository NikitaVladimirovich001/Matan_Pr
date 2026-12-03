namespace Lab5Equations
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelInput = new System.Windows.Forms.Panel();
            this.lblData = new System.Windows.Forms.Label();
            this.lblFormula = new System.Windows.Forms.Label();
            this.lblA = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.lblD = new System.Windows.Forms.Label();
            this.txtD = new System.Windows.Forms.TextBox();
            this.lblB = new System.Windows.Forms.Label();
            this.txtB = new System.Windows.Forms.TextBox();
            this.lblC = new System.Windows.Forms.Label();
            this.txtC = new System.Windows.Forms.TextBox();
            this.lblEqTitle = new System.Windows.Forms.Label();
            this.lblEquation = new System.Windows.Forms.Label();
            this.lblLegend = new System.Windows.Forms.Label();
            this.lblFixedTitle = new System.Windows.Forms.Label();
            this.lblFixed = new System.Windows.Forms.Label();
            this.lblRoot = new System.Windows.Forms.Label();
            this.cmbRoot = new System.Windows.Forms.ComboBox();
            this.btnCalc = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.cardDih = new System.Windows.Forms.Panel();
            this.capDih = new System.Windows.Forms.Label();
            this.valDih = new System.Windows.Forms.Label();
            this.cardChord = new System.Windows.Forms.Panel();
            this.capChord = new System.Windows.Forms.Label();
            this.valChord = new System.Windows.Forms.Label();
            this.cardNewton = new System.Windows.Forms.Panel();
            this.capNewton = new System.Windows.Forms.Label();
            this.valNewton = new System.Windows.Forms.Label();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabRoots = new System.Windows.Forms.TabPage();
            this.dgvRoots = new System.Windows.Forms.DataGridView();
            this.tabDih = new System.Windows.Forms.TabPage();
            this.dgvDih = new System.Windows.Forms.DataGridView();
            this.tabChord = new System.Windows.Forms.TabPage();
            this.dgvChord = new System.Windows.Forms.DataGridView();
            this.tabNewton = new System.Windows.Forms.TabPage();
            this.dgvNewton = new System.Windows.Forms.DataGridView();
            this.tabGraph = new System.Windows.Forms.TabPage();
            this.picGraph = new System.Windows.Forms.PictureBox();
            this.panelTop.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.cardDih.SuspendLayout();
            this.cardChord.SuspendLayout();
            this.cardNewton.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tabRoots.SuspendLayout();
            this.tabDih.SuspendLayout();
            this.tabChord.SuspendLayout();
            this.tabNewton.SuspendLayout();
            this.tabGraph.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoots)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDih)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChord)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNewton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGraph)).BeginInit();
            this.SuspendLayout();
            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(74, 124, 214);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 80);
            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Решение нелинейных уравнений  •  Вариант 6";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // panelInput
            this.panelInput.BackColor = System.Drawing.Color.White;
            this.panelInput.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblData, this.lblFormula,
                this.lblA, this.txtA, this.lblD, this.txtD,
                this.lblB, this.txtB,
                this.lblC, this.txtC,
                this.lblEqTitle, this.lblEquation, this.lblLegend,
                this.lblFixedTitle, this.lblFixed,
                this.lblRoot, this.cmbRoot, this.btnCalc, this.btnReset });
            this.panelInput.Location = new System.Drawing.Point(20, 100);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(280, 570);
            // lblData
            this.lblData.AutoSize = true;
            this.lblData.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblData.Location = new System.Drawing.Point(12, 10);
            this.lblData.Name = "lblData";
            this.lblData.Text = "Коэффициенты уравнения";
            // lblFormula
            this.lblFormula.AutoSize = true;
            this.lblFormula.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.lblFormula.Location = new System.Drawing.Point(12, 42);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Text = "f(x) = b·sin x + a·x² + d·x + c";
            // b
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(12, 78);
            this.lblB.Name = "lblB";
            this.lblB.Text = "b (sin x):";
            this.txtB.Location = new System.Drawing.Point(85, 75);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(55, 25);
            // a
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(150, 78);
            this.lblA.Name = "lblA";
            this.lblA.Text = "a (x²):";
            this.txtA.Location = new System.Drawing.Point(210, 75);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(55, 25);
            // d
            this.lblD.AutoSize = true;
            this.lblD.Location = new System.Drawing.Point(12, 113);
            this.lblD.Name = "lblD";
            this.lblD.Text = "d (x):";
            this.txtD.Location = new System.Drawing.Point(85, 110);
            this.txtD.Name = "txtD";
            this.txtD.Size = new System.Drawing.Size(55, 25);
            // c
            this.lblC.AutoSize = true;
            this.lblC.Location = new System.Drawing.Point(12, 148);
            this.lblC.Name = "lblC";
            this.lblC.Text = "c (число):";
            this.txtC.Location = new System.Drawing.Point(85, 145);
            this.txtC.Name = "txtC";
            this.txtC.Size = new System.Drawing.Size(55, 25);
            // lblEqTitle
            this.lblEqTitle.AutoSize = true;
            this.lblEqTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblEqTitle.Location = new System.Drawing.Point(12, 185);
            this.lblEqTitle.Name = "lblEqTitle";
            this.lblEqTitle.Text = "Решаемое уравнение:";
            // lblEquation
            this.lblEquation.AutoSize = true;
            this.lblEquation.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblEquation.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.lblEquation.Location = new System.Drawing.Point(12, 208);
            this.lblEquation.Name = "lblEquation";
            // lblLegend
            this.lblLegend.AutoSize = true;
            this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLegend.ForeColor = System.Drawing.Color.DimGray;
            this.lblLegend.Location = new System.Drawing.Point(12, 245);
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Text = "b — множитель перед sin x\na — коэффициент при x²\nd — коэффициент при x\nc — число без x";
            // lblFixedTitle
            this.lblFixedTitle.AutoSize = true;
            this.lblFixedTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblFixedTitle.Location = new System.Drawing.Point(12, 325);
            this.lblFixedTitle.Name = "lblFixedTitle";
            this.lblFixedTitle.Text = "Фиксированные параметры";
            // lblFixed
            this.lblFixed.AutoSize = true;
            this.lblFixed.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFixed.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.lblFixed.Location = new System.Drawing.Point(12, 348);
            this.lblFixed.Name = "lblFixed";
            // root
            this.lblRoot.AutoSize = true;
            this.lblRoot.Location = new System.Drawing.Point(12, 428);
            this.lblRoot.Name = "lblRoot";
            this.lblRoot.Text = "Уточняемый корень (отрезок):";
            this.cmbRoot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoot.Location = new System.Drawing.Point(15, 453);
            this.cmbRoot.Name = "cmbRoot";
            this.cmbRoot.Size = new System.Drawing.Size(250, 25);
            this.cmbRoot.SelectedIndexChanged += new System.EventHandler(this.cmbRoot_SelectedIndexChanged);
            // btnCalc
            this.btnCalc.BackColor = System.Drawing.Color.FromArgb(74, 124, 214);
            this.btnCalc.FlatAppearance.BorderSize = 0;
            this.btnCalc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalc.ForeColor = System.Drawing.Color.White;
            this.btnCalc.Location = new System.Drawing.Point(15, 488);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(250, 38);
            this.btnCalc.Text = "Рассчитать";
            this.btnCalc.UseVisualStyleBackColor = false;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // btnReset
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(74, 124, 214);
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.btnReset.Location = new System.Drawing.Point(15, 531);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(250, 34);
            this.btnReset.Text = "Вариант 6 (по умолчанию)";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // cardDih
            this.cardDih.BackColor = System.Drawing.Color.White;
            this.cardDih.Controls.Add(this.capDih);
            this.cardDih.Controls.Add(this.valDih);
            this.cardDih.Location = new System.Drawing.Point(320, 100);
            this.cardDih.Name = "cardDih";
            this.cardDih.Size = new System.Drawing.Size(210, 85);
            this.capDih.Location = new System.Drawing.Point(0, 10);
            this.capDih.Name = "capDih";
            this.capDih.Size = new System.Drawing.Size(210, 24);
            this.capDih.Text = "Дихотомия";
            this.capDih.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.valDih.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.valDih.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.valDih.Location = new System.Drawing.Point(0, 40);
            this.valDih.Name = "valDih";
            this.valDih.Size = new System.Drawing.Size(210, 32);
            this.valDih.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // cardChord
            this.cardChord.BackColor = System.Drawing.Color.White;
            this.cardChord.Controls.Add(this.capChord);
            this.cardChord.Controls.Add(this.valChord);
            this.cardChord.Location = new System.Drawing.Point(545, 100);
            this.cardChord.Name = "cardChord";
            this.cardChord.Size = new System.Drawing.Size(210, 85);
            this.capChord.Location = new System.Drawing.Point(0, 10);
            this.capChord.Name = "capChord";
            this.capChord.Size = new System.Drawing.Size(210, 24);
            this.capChord.Text = "Метод хорд";
            this.capChord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.valChord.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.valChord.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.valChord.Location = new System.Drawing.Point(0, 40);
            this.valChord.Name = "valChord";
            this.valChord.Size = new System.Drawing.Size(210, 32);
            this.valChord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // cardNewton
            this.cardNewton.BackColor = System.Drawing.Color.White;
            this.cardNewton.Controls.Add(this.capNewton);
            this.cardNewton.Controls.Add(this.valNewton);
            this.cardNewton.Location = new System.Drawing.Point(770, 100);
            this.cardNewton.Name = "cardNewton";
            this.cardNewton.Size = new System.Drawing.Size(210, 85);
            this.capNewton.Location = new System.Drawing.Point(0, 10);
            this.capNewton.Name = "capNewton";
            this.capNewton.Size = new System.Drawing.Size(210, 24);
            this.capNewton.Text = "Метод касательных";
            this.capNewton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.valNewton.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.valNewton.ForeColor = System.Drawing.Color.FromArgb(40, 72, 135);
            this.valNewton.Location = new System.Drawing.Point(0, 40);
            this.valNewton.Name = "valNewton";
            this.valNewton.Size = new System.Drawing.Size(210, 32);
            this.valNewton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // tabs
            this.tabs.Controls.Add(this.tabRoots);
            this.tabs.Controls.Add(this.tabDih);
            this.tabs.Controls.Add(this.tabChord);
            this.tabs.Controls.Add(this.tabNewton);
            this.tabs.Controls.Add(this.tabGraph);
            this.tabs.Location = new System.Drawing.Point(320, 200);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(660, 460);
            // вкладки
            this.tabRoots.Controls.Add(this.dgvRoots);
            this.tabRoots.Name = "tabRoots";
            this.tabRoots.Text = "Отделение корней";
            this.dgvRoots.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRoots.Name = "dgvRoots";
            this.tabDih.Controls.Add(this.dgvDih);
            this.tabDih.Name = "tabDih";
            this.tabDih.Text = "Дихотомия";
            this.dgvDih.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDih.Name = "dgvDih";
            this.tabChord.Controls.Add(this.dgvChord);
            this.tabChord.Name = "tabChord";
            this.tabChord.Text = "Хорды";
            this.dgvChord.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChord.Name = "dgvChord";
            this.tabNewton.Controls.Add(this.dgvNewton);
            this.tabNewton.Name = "tabNewton";
            this.tabNewton.Text = "Касательные";
            this.dgvNewton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNewton.Name = "dgvNewton";
            this.tabGraph.Controls.Add(this.picGraph);
            this.tabGraph.Name = "tabGraph";
            this.tabGraph.Text = "График";
            this.picGraph.BackColor = System.Drawing.Color.White;
            this.picGraph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picGraph.Name = "picGraph";
            this.picGraph.TabStop = false;
            this.picGraph.Paint += new System.Windows.Forms.PaintEventHandler(this.picGraph_Paint);
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.cardDih);
            this.Controls.Add(this.cardChord);
            this.Controls.Add(this.cardNewton);
            this.Controls.Add(this.tabs);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа № 5";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelTop.ResumeLayout(false);
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.cardDih.ResumeLayout(false);
            this.cardChord.ResumeLayout(false);
            this.cardNewton.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.tabRoots.ResumeLayout(false);
            this.tabDih.ResumeLayout(false);
            this.tabChord.ResumeLayout(false);
            this.tabNewton.ResumeLayout(false);
            this.tabGraph.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoots)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDih)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChord)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNewton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGraph)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop, panelInput, cardDih, cardChord, cardNewton;
        private System.Windows.Forms.Label lblTitle, lblData, lblFormula, lblA, lblD, lblB, lblC;
        private System.Windows.Forms.Label lblEqTitle, lblEquation, lblLegend, lblFixedTitle, lblFixed, lblRoot;
        private System.Windows.Forms.Label capDih, valDih, capChord, valChord, capNewton, valNewton;
        private System.Windows.Forms.TextBox txtA, txtD, txtB, txtC;
        private System.Windows.Forms.ComboBox cmbRoot;
        private System.Windows.Forms.Button btnCalc, btnReset;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabRoots, tabDih, tabChord, tabNewton, tabGraph;
        private System.Windows.Forms.DataGridView dgvRoots, dgvDih, dgvChord, dgvNewton;
        private System.Windows.Forms.PictureBox picGraph;
    }
}