using System;
using System.Drawing;
using System.Windows.Forms;

namespace Car_inventory
{
    partial class AddCar
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblModel, lblPrice, lblColor, lblCapacity;
        private ComboBox cmbModel;
        private TextBox txtPrice, txtColor, txtCapacity;
        private Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblModel = new Label { Text = "Model:", Location = new Point(25, 25), AutoSize = true };
            this.cmbModel = new ComboBox { Location = new Point(120, 22), Size = new Size(210, 28), DropDownStyle = ComboBoxStyle.DropDownList };

            this.lblPrice = new Label { Text = "Price:", Location = new Point(25, 65), AutoSize = true };
            this.txtPrice = new TextBox { Location = new Point(120, 62), Size = new Size(210, 28) };

            this.lblColor = new Label { Text = "Color:", Location = new Point(25, 105), AutoSize = true };
            this.txtColor = new TextBox { Location = new Point(120, 102), Size = new Size(210, 28) };

            this.lblCapacity = new Label { Text = "Capacity:", Location = new Point(25, 145), AutoSize = true };
            this.txtCapacity = new TextBox { Location = new Point(120, 142), Size = new Size(210, 28) };

            this.btnSave = new Button
            {
                Text = "Save Car",
                Location = new Point(120, 190),
                Size = new Size(210, 38),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            this.btnSave.Click += new EventHandler(this.btnSave_Click);

            this.ClientSize = new Size(370, 255);
            this.Text = "Add New Car";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Controls.AddRange(new Control[] { lblModel, cmbModel, lblPrice, txtPrice, lblColor, txtColor, lblCapacity, txtCapacity, btnSave });
            this.Load += new EventHandler(this.AddCar_Load);
        }
    }
}