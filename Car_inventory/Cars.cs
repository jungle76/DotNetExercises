using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Car_inventory
{
    public partial class Cars : Form
    {
        // Verifica numele serverului tau (ex: .\SQLEXPRESS sau localhost)
        private string connectionString = @"Server=COCOLINO\SQLEXPRESS;Database=Car_database;Trusted_Connection=True;TrustServerCertificate=True;";

        public Cars()
        {
            InitializeComponent();
        }

        private void Cars_Load(object sender, EventArgs e)
        {
            GetCars();
        }

        private void GetCars()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT CarId, Model, Price, Color, Capacity FROM CarsView";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvCars.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddCar addForm = new AddCar(connectionString);
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                GetCars();
            }
        }

        private void DeleteCar()
        {
            if (dgvCars.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecteaza mai intai un rand din tabel!");
                return;
            }

            int carId = Convert.ToInt32(dgvCars.SelectedRows[0].Cells["CarId"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Car WHERE ID = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", carId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            GetCars();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteCar();
        }
    }
}