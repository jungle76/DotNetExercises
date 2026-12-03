using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculateAge
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel header;
        private Label lblTitle;
        private Label lblSub;
        private Panel card;
        private Label lblPrompt;
        private DateTimePicker dtpBirthdate;
        private Button btnCalculate;
        private Label lblResult;
        private Label lblDetails;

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
            header = new Panel();
            lblTitle = new Label();
            lblSub = new Label();
            card = new Panel();
            lblPrompt = new Label();
            dtpBirthdate = new DateTimePicker();
            btnCalculate = new Button();
            lblResult = new Label();
            lblDetails = new Label();
            header.SuspendLayout();
            card.SuspendLayout();
            SuspendLayout();
            // 
            // header
            // 
            header.BackColor = Color.FromArgb(30, 41, 59);
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);
            header.Dock = DockStyle.Top;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Padding = new Padding(25, 14, 25, 10);
            header.Size = new Size(504, 75);
            header.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(25, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(211, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Calculate Age";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 9.5F);
            lblSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblSub.Location = new Point(27, 42);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(0, 25);
            lblSub.TabIndex = 1;
            // 
            // card
            // 
            card.BackColor = Color.LightBlue;
            card.Controls.Add(lblPrompt);
            card.Controls.Add(dtpBirthdate);
            card.Controls.Add(btnCalculate);
            card.Controls.Add(lblResult);
            card.Controls.Add(lblDetails);
            card.Location = new Point(25, 95);
            card.Name = "card";
            card.Size = new Size(455, 225);
            card.TabIndex = 1;
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPrompt.ForeColor = Color.FromArgb(15, 23, 42);
            lblPrompt.Location = new Point(25, 22);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(247, 30);
            lblPrompt.TabIndex = 0;
            lblPrompt.Text = "Selectează data nașterii:";
            // 
            // dtpBirthdate
            // 
            dtpBirthdate.Font = new Font("Segoe UI", 11F);
            dtpBirthdate.Format = DateTimePickerFormat.Short;
            dtpBirthdate.Location = new Point(25, 50);
            dtpBirthdate.MaxDate = new DateTime(2026, 11, 27, 0, 0, 0, 0);
            dtpBirthdate.Name = "dtpBirthdate";
            dtpBirthdate.Size = new Size(230, 37);
            dtpBirthdate.TabIndex = 0;
            dtpBirthdate.Value = new DateTime(1995, 5, 20, 0, 0, 0, 0);
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(37, 99, 235);
            btnCalculate.Cursor = Cursors.Hand;
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(270, 49);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(160, 33);
            btnCalculate.TabIndex = 1;
            btnCalculate.Text = "Calculează";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(248, 250, 252);
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblResult.ForeColor = Color.FromArgb(100, 116, 139);
            lblResult.Location = new Point(25, 105);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(405, 50);
            lblResult.TabIndex = 2;
            lblResult.Text = "Alege data și apasă Calculează";
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            lblResult.Click += lblResult_Click;
            // 
            // lblDetails
            // 
            lblDetails.Font = new Font("Segoe UI", 9F);
            lblDetails.ForeColor = Color.FromArgb(100, 116, 139);
            lblDetails.Location = new Point(25, 172);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(405, 25);
            lblDetails.TabIndex = 3;
            lblDetails.Text = "Data curentă (DateTime.Today): -";
            lblDetails.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(504, 399);
            Controls.Add(card);
            Controls.Add(header);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculate Age";
            Load += Form1_Load;
            header.ResumeLayout(false);
            header.PerformLayout();
            card.ResumeLayout(false);
            card.PerformLayout();
            ResumeLayout(false);
        }
    }
}