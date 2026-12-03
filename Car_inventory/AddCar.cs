using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Car_inventory
{
    public partial class AddCar : Form
    {
        private string connectionString;

        public AddCar(string connStr)
        {
            InitializeComponent();
            this.connectionString = connStr;
        }

        private void AddCar_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT ID, Description FROM Model", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbModel.DataSource = dt;
                cmbModel.DisplayMember = "Description";
                cmbModel.ValueMember = "ID";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int modelId = Convert.ToInt32(cmbModel.SelectedValue);
            decimal price = decimal.Parse(txtPrice.Text);
            string color = txtColor.Text;
            int capacity = int.Parse(txtCapacity.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Car (ModelId, Price, Color, Capacity) VALUES (@ModelId, @Price, @Color, @Capacity)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ModelId", modelId);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Color", color);
                cmd.Parameters.AddWithValue("@Capacity", capacity);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}