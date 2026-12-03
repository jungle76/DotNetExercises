using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculateAge
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblDetails.Text = $"Data curentă (DateTime.Today): {DateTime.Today:dd.MM.yyyy}";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            DateTime birthdate = dtpBirthdate.Value.Date;
            int age = AgeCalculator.CalculateYears(birthdate);

            lblResult.ForeColor = Color.FromArgb(22, 163, 74);
            lblResult.Text = $"Vârsta ta este: {age} ani";
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}