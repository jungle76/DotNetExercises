using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DaysUntilNewYear
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "2027.jpg");

            if (File.Exists(imagePath))
            {
                this.BackgroundImage = Image.FromFile(imagePath);
            }

            DateTime nextNewYear = NewYearCalculator.GetNextNewYear();
            int daysRemaining = NewYearCalculator.GetRemainingDays();

            lblTargetYear.Text = $"Azi: {DateTime.Today:dd.MM.yyyy}   |   Țintă: {nextNewYear:dd.MM.yyyy}";
            lblDaysBig.Text = daysRemaining.ToString();
            lblDaysText.Text = daysRemaining == 1 ? "ZI RĂMASĂ PÂNĂ LA ANUL NOU" : "ZILE RĂMASE PÂNĂ LA ANUL NOU";

            UpdateLiveCounter();
        }

        private void btnToggleLive_Click(object sender, EventArgs e)
        {
            if (!timerCountdown.Enabled)
            {
                UpdateLiveCounter();
                timerCountdown.Start();
                btnToggleLive.Text = "⏸";
                btnToggleLive.BackColor = Color.FromArgb(239, 68, 68);
                btnToggleLive.ForeColor = Color.White;
            }
            else
            {
                timerCountdown.Stop();
                btnToggleLive.Text = "▶";
                btnToggleLive.BackColor = Color.FromArgb(234, 179, 8);
                btnToggleLive.ForeColor = Color.FromArgb(15, 23, 42);
            }
        }

        private void timerCountdown_Tick(object sender, EventArgs e)
        {
            UpdateLiveCounter();
        }

        private void UpdateLiveCounter()
        {
            TimeSpan rem = NewYearCalculator.GetExactRemainingTime();
            lblLiveTimer.Text = $"{rem.Days}z : {rem.Hours:D2}h : {rem.Minutes:D2}m : {rem.Seconds:D2}s";
        }
    }
}