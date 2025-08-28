using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ReCars
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user=root;password=;database=rental;";
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM users WHERE name = @name AND password = @password";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string role = reader["role"].ToString();

                                MessageBox.Show("Login berhasil sebagai " + role, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                this.Hide(); // sembunyikan form login

                                if (role == "admin")
                                {
                                    DashboardAdmin adminForm = new DashboardAdmin();
                                    adminForm.Show();
                                }
                                else if (role == "kasir")
                                {
                                    DashboardKasir kasirForm = new DashboardKasir();
                                    kasirForm.Show();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Username atau password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan: " + ex.Message);
                }
            }
        }

        private void panelLogin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void piclogo_Click(object sender, EventArgs e)
        {

        }
    }
}
