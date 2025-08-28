using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ReCars
{
    public partial class FormEditKasir : Form
    {
        private int idKasir;

        public FormEditKasir(int idKasir)
        {
            InitializeComponent();
            this.idKasir = idKasir;
            LoadDataKasir();
        }

        private void LoadDataKasir()
        {
            try
            {
                using (var conn = new MySqlConnection("server=localhost;user=root;database=rental;password="))
                {
                    conn.Open();
                    string query = "SELECT name, email, password FROM users WHERE id = @id AND role = 'kasir'";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idKasir);

                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtNama.Text = reader["name"].ToString();
                        txtEmail.Text = reader["email"].ToString();
                        txtPassword.Text = reader["password"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data kasir: " + ex.Message);
            }
        }

        private void btnSimpan_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new MySqlConnection("server=localhost;user=root;database=rental;password="))
                {
                    conn.Open();
                    string query = "UPDATE users SET name = @name, email = @email, password = @password WHERE id = @id AND role = 'kasir'";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idKasir);
                    cmd.Parameters.AddWithValue("@name", txtNama.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Data kasir berhasil diperbarui!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memperbarui data: " + ex.Message);
            }
        }
    }
}
