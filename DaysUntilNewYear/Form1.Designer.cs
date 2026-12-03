using System;
using System.Drawing;
using System.Windows.Forms;

namespace DaysUntilNewYear
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlGlassCard;
        private Label lblTitle;
        private Label lblTargetYear;
        private Label lblDaysBig;
        private Label lblDaysText;
        private Label lblLiveTimer;
        private Button btnToggleLive;
        private System.Windows.Forms.Timer timerCountdown;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlGlassCard = new Panel();
            this.lblTitle = new Label();
            this.lblTargetYear = new Label();
            this.lblDaysBig = new Label();
            this.lblDaysText = new Label();
            this.lblLiveTimer = new Label();
            this.btnToggleLive = new Button();
            this.timerCountdown = new System.Windows.Forms.Timer(this.components);

            this.pnlGlassCard.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlGlassCard (pozitionat in partea de jos ca sa lase artificiile si anul 2027 vizibile sus)
            // 
            this.pnlGlassCard.BackColor = Color.FromArgb(165, 15, 23, 42);
            this.pnlGlassCard.Controls.Add(this.lblTitle);
            this.pnlGlassCard.Controls.Add(this.lblTargetYear);
            this.pnlGlassCard.Controls.Add(this.lblDaysBig);
            this.pnlGlassCard.Controls.Add(this.lblDaysText);
            this.pnlGlassCard.Controls.Add(this.lblLiveTimer);
            this.pnlGlassCard.Controls.Add(this.btnToggleLive);
            this.pnlGlassCard.Location = new Point(170, 315);
            this.pnlGlassCard.Name = "pnlGlassCard";
            this.pnlGlassCard.Size = new Size(560, 275);
            this.pnlGlassCard.TabIndex = 0;

            // 
            // lblTitle (font ajustat ca sa incapa tot textul fara taiere)
            // 
            this.lblTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(250, 204, 21);
            this.lblTitle.Location = new Point(10, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(540, 26);
            this.lblTitle.Text = "✨ NUMĂRĂTOARE INVERSĂ PÂNĂ LA ANUL NOU ✨";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblTargetYear
            // 
            this.lblTargetYear.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblTargetYear.ForeColor = Color.FromArgb(226, 232, 240);
            this.lblTargetYear.Location = new Point(10, 42);
            this.lblTargetYear.Name = "lblTargetYear";
            this.lblTargetYear.Size = new Size(540, 22);
            this.lblTargetYear.Text = "Azi: -  |  Țintă: 01.01.2027";
            this.lblTargetYear.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblDaysBig
            // 
            this.lblDaysBig.Font = new Font("Segoe UI", 42F, FontStyle.Bold);
            this.lblDaysBig.ForeColor = Color.White;
            this.lblDaysBig.Location = new Point(10, 68);
            this.lblDaysBig.Name = "lblDaysBig";
            this.lblDaysBig.Size = new Size(540, 88);
            this.lblDaysBig.Text = "35";
            this.lblDaysBig.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblDaysText
            // 
            this.lblDaysText.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblDaysText.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblDaysText.Location = new Point(10, 160);
            this.lblDaysText.Name = "lblDaysText";
            this.lblDaysText.Size = new Size(540, 24);
            this.lblDaysText.Text = "ZILE RĂMASE PÂNĂ LA ANUL NOU";
            this.lblDaysText.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblLiveTimer
            // 
            this.lblLiveTimer.BackColor = Color.FromArgb(30, 41, 59);
            this.lblLiveTimer.BorderStyle = BorderStyle.FixedSingle;
            this.lblLiveTimer.Font = new Font("Consolas", 13F, FontStyle.Bold);
            this.lblLiveTimer.ForeColor = Color.FromArgb(56, 189, 248);
            this.lblLiveTimer.Location = new Point(65, 202);
            this.lblLiveTimer.Name = "lblLiveTimer";
            this.lblLiveTimer.Size = new Size(375, 44);
            this.lblLiveTimer.Text = "00z : 00h : 00m : 00s";
            this.lblLiveTimer.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // btnToggleLive
            // 
            this.btnToggleLive.BackColor = Color.FromArgb(234, 179, 8);
            this.btnToggleLive.Cursor = Cursors.Hand;
            this.btnToggleLive.FlatAppearance.BorderSize = 0;
            this.btnToggleLive.FlatStyle = FlatStyle.Flat;
            this.btnToggleLive.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnToggleLive.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnToggleLive.Location = new Point(450, 202);
            this.btnToggleLive.Name = "btnToggleLive";
            this.btnToggleLive.Size = new Size(45, 44);
            this.btnToggleLive.TabIndex = 1;
            this.btnToggleLive.Text = "▶";
            this.btnToggleLive.UseVisualStyleBackColor = false;
            this.btnToggleLive.Click += new EventHandler(this.btnToggleLive_Click);

            // 
            // timerCountdown
            // 
            this.timerCountdown.Interval = 1000;
            this.timerCountdown.Tick += new EventHandler(this.timerCountdown_Tick);

            // 
            // Form1 (fereastra marita la 900 x 620)
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.ClientSize = new Size(900, 620);
            this.Controls.Add(this.pnlGlassCard);
            this.DoubleBuffered = true;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = true;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Days Until New Year";
            this.Load += new EventHandler(this.Form1_Load);

            this.pnlGlassCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}