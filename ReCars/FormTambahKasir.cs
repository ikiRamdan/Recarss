using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ReCars
{
    public partial class FormTambahKasir : Form
    {
        public FormTambahKasir()
        {
            InitializeComponent();
        }

        private void btnSimpan_Click_1(object sender, EventArgs e)
        {
            string name = txtNama.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;

            try
            {
                using (var conn = new MySqlConnection("server=localhost;user=root;database=rental;password="))
                {
                    conn.Open();
                    string query = "INSERT INTO users (name, email, password, role) VALUES (@name, @email, @password, 'kasir')";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Kasir berhasil ditambahkan!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan kasir: " + ex.Message);
            }
        }
    }
}
