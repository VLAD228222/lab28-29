using System;
using System.Windows.Forms;

namespace Lab4_Area
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBoxFigures.Items.AddRange(new string[]
            {
                "Прямокутник",
                "Трикутник",
                "Паралелограм"
            });

            comboBoxFigures.SelectedIndex = 0;
            radioMM.Checked = true;
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(textA.Text);
                double b = double.Parse(textB.Text);

                string fig = comboBoxFigures.SelectedItem.ToString();
                double result = 0;

                if (fig == "Прямокутник")
                    result = a * b;

                else if (fig == "Трикутник")
                    result = 0.5 * a * b;

                else if (fig == "Паралелограм")
                    result = a * b;

                string unit = "";

                if (radioMM.Checked) unit = " мм²";
                if (radioCM.Checked) unit = " см²";
                if (radioM.Checked) unit = " м²";

                labelResult.Text = "Площа: " + result.ToString("F2") + unit;
                labelUnit.Text = "Одиниця: " + unit;

                if (checkShowFigure.Checked)
                    labelFigure.Text = fig;
                else
                    labelFigure.Text = "";
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть правильні числа.");
            }
        }

        private void checkClear_CheckedChanged(object sender, EventArgs e)
        {
            if (checkClear.Checked)
            {
                textA.Clear();
                textB.Clear();
                labelFigure.Text = "";
                labelUnit.Text = "";
                labelResult.Text = "";
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.Y)
                ShowAuthor();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            ShowAuthor();
        }

        private void ShowAuthor()
        {
            MessageBox.Show("Автор: Дейко Влад\nВаріант: 4",
                "Інформація");
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

