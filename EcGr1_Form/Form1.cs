namespace EcGr1_Form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox1.Text);
            if (a == 0)
            {
                MessageBox.Show("Valoarea lui 'a' nu poate fi 0!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                int b = int.Parse(textBox2.Text);
                float x = -b / (float)a;
                MessageBox.Show($"Rezultatul ecuatiei este x = {x}", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
