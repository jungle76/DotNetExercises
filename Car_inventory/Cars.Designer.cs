using System;
using System.Drawing;
using System.Windows.Forms;

namespace Car_inventory
{
    partial class Cars
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvCars;
        private Button btnAdd;
        private Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvCars = new DataGridView();
            this.btnAdd = new Button();
            this.btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).BeginInit();
            this.SuspendLayout();

            this.dgvCars.Location = new Point(20, 20);
            this.dgvCars.Size = new Size(740, 320);
            this.dgvCars.ReadOnly = true;
            this.dgvCars.AllowUserToAddRows = false;
            this.dgvCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCars.MultiSelect = false;
            this.dgvCars.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.btnAdd.Text = "Add";
            this.btnAdd.Location = new Point(20, 360);
            this.btnAdd.Size = new Size(140, 40);
            this.btnAdd.BackColor = Color.FromArgb(37, 99, 235);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new Point(180, 360);
            this.btnDelete.Size = new Size(140, 40);
            this.btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            this.ClientSize = new Size(780, 420);
            this.Text = "Car Inventory";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Controls.Add(this.dgvCars);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Load += new EventHandler(this.Cars_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).EndInit();
            this.ResumeLayout(false);
        }
    }
}