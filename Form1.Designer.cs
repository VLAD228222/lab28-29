namespace Lab4_Area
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

        #region Код дизайнера

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.comboBoxFigures = new System.Windows.Forms.ComboBox();
            this.textA = new System.Windows.Forms.TextBox();
            this.textB = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelFigure = new System.Windows.Forms.Label();
            this.labelResult = new System.Windows.Forms.Label();
            this.checkShowFigure = new System.Windows.Forms.CheckBox();
            this.checkClear = new System.Windows.Forms.CheckBox();
            this.radioMM = new System.Windows.Forms.RadioButton();
            this.radioCM = new System.Windows.Forms.RadioButton();
            this.radioM = new System.Windows.Forms.RadioButton();
            this.buttonCalc = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.labelUnit = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            this.comboBoxFigures.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFigures.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.comboBoxFigures.Location = new System.Drawing.Point(30, 30);
            this.comboBoxFigures.Name = "comboBoxFigures";
            this.comboBoxFigures.Size = new System.Drawing.Size(200, 33);
            this.comboBoxFigures.TabIndex = 0;

            this.textA.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.textA.Location = new System.Drawing.Point(30, 100);
            this.textA.Name = "textA";
            this.textA.Size = new System.Drawing.Size(150, 32);
            this.textA.TabIndex = 1;
 
            this.textB.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.textB.Location = new System.Drawing.Point(30, 160);
            this.textB.Name = "textB";
            this.textB.Size = new System.Drawing.Size(150, 32);
            this.textB.TabIndex = 2;

            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label1.Location = new System.Drawing.Point(30, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Сторона A / Основа:";

            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label2.Location = new System.Drawing.Point(30, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "Сторона B / Висота:";

            this.labelFigure.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelFigure.ForeColor = System.Drawing.Color.DarkBlue;
            this.labelFigure.Location = new System.Drawing.Point(30, 210);
            this.labelFigure.Name = "labelFigure";
            this.labelFigure.Size = new System.Drawing.Size(200, 25);
            this.labelFigure.TabIndex = 5;
 
            this.labelResult.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelResult.ForeColor = System.Drawing.Color.DarkGreen;
            this.labelResult.Location = new System.Drawing.Point(30, 330);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(250, 40);
            this.labelResult.TabIndex = 12;

            this.checkShowFigure.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.checkShowFigure.Location = new System.Drawing.Point(30, 240);
            this.checkShowFigure.Name = "checkShowFigure";
            this.checkShowFigure.Size = new System.Drawing.Size(104, 24);
            this.checkShowFigure.TabIndex = 6;
            this.checkShowFigure.Text = "Показати назву фігури";

            this.checkClear.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.checkClear.Location = new System.Drawing.Point(30, 265);
            this.checkClear.Name = "checkClear";
            this.checkClear.Size = new System.Drawing.Size(104, 24);
            this.checkClear.TabIndex = 7;
            this.checkClear.Text = "Очищення всіх полів";
            this.checkClear.CheckedChanged += new System.EventHandler(this.checkClear_CheckedChanged);

            this.radioMM.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.radioMM.Location = new System.Drawing.Point(220, 100);
            this.radioMM.Name = "radioMM";
            this.radioMM.Size = new System.Drawing.Size(104, 24);
            this.radioMM.TabIndex = 8;
            this.radioMM.Text = "мм";
 
            this.radioCM.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.radioCM.Location = new System.Drawing.Point(220, 130);
            this.radioCM.Name = "radioCM";
            this.radioCM.Size = new System.Drawing.Size(104, 24);
            this.radioCM.TabIndex = 9;
            this.radioCM.Text = "см";

            this.radioM.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.radioM.Location = new System.Drawing.Point(220, 160);
            this.radioM.Name = "radioM";
            this.radioM.Size = new System.Drawing.Size(104, 24);
            this.radioM.TabIndex = 10;
            this.radioM.Text = "м";

            this.buttonCalc.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.buttonCalc.Location = new System.Drawing.Point(30, 390);
            this.buttonCalc.Name = "buttonCalc";
            this.buttonCalc.Size = new System.Drawing.Size(80, 40);
            this.buttonCalc.TabIndex = 13;
            this.buttonCalc.Text = "=";
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);

            this.buttonExit.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.buttonExit.Location = new System.Drawing.Point(130, 390);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(100, 40);
            this.buttonExit.TabIndex = 14;
            this.buttonExit.Text = "Вихід";
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);

            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 0;

            this.labelUnit.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelUnit.Location = new System.Drawing.Point(30, 295);
            this.labelUnit.Name = "labelUnit";
            this.labelUnit.Size = new System.Drawing.Size(200, 30);
            this.labelUnit.TabIndex = 11;

            this.pictureBox1.ErrorImage = null;
            this.pictureBox1.Image = global::WindowsFormsApp2.Properties.Resources.Знімок_екрана_2025_11_16_135502;
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(350, 30);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(200, 200);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);

            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(600, 460);
            this.Controls.Add(this.comboBoxFigures);
            this.Controls.Add(this.textA);
            this.Controls.Add(this.textB);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelFigure);
            this.Controls.Add(this.checkShowFigure);
            this.Controls.Add(this.checkClear);
            this.Controls.Add(this.radioMM);
            this.Controls.Add(this.radioCM);
            this.Controls.Add(this.radioM);
            this.Controls.Add(this.labelUnit);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.buttonCalc);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "Площа геометричних фігур – Дейко Влад";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxFigures;
        private System.Windows.Forms.TextBox textA;
        private System.Windows.Forms.TextBox textB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelFigure;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.CheckBox checkShowFigure;
        private System.Windows.Forms.CheckBox checkClear;
        private System.Windows.Forms.RadioButton radioMM;
        private System.Windows.Forms.RadioButton radioCM;
        private System.Windows.Forms.RadioButton radioM;
        private System.Windows.Forms.Button buttonCalc;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelUnit;
    }
}
