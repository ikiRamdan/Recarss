using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ReCars
{
    public partial class UC_KelolaKasir : UserControl
    {
        MySqlConnection conn = new MySqlConnection("server=localhost;user=root;database=rental;password=");

        public UC_KelolaKasir()
        {
            InitializeComponent();
            LoadKasir(); // Awal load semua kasir
        }

        private void LoadKasir(string keyword = "")
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                string query = @"SELECT id, name, email, password, role 
                                 FROM users 
                                 WHERE role = 'kasir' 
                                 AND (name LIKE @keyword OR email LIKE @keyword)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKasir.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    dgvKasir.Rows.Add(
                        row["id"],
                        row["name"],
                        row["email"],
                        row["password"],
                        row["role"]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnTambah_Click_1(object sender, EventArgs e)
        {
            FormTambahKasir form = new FormTambahKasir();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadKasir();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvKasir.CurrentRow != null)
            {
                int idKasir = Convert.ToInt32(dgvKasir.CurrentRow.Cells["colId"].Value);
                FormEditKasir form = new FormEditKasir(idKasir);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadKasir();
                }
            }
            else
            {
                MessageBox.Show("Pilih kasir yang ingin diedit!");
            }
        }

        private void btnCariMobil_Click(object sender, EventArgs e)
        {
            LoadKasir(txtSearchKasir.Text);
        }

        private void txtSearchKasir_TextChanged(object sender, EventArgs e)
        {
            LoadKasir(txtSearchKasir.Text);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvKasir.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show("Yakin ingin menghapus kasir ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    int idKasir = Convert.ToInt32(dgvKasir.CurrentRow.Cells["colId"].Value);

                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM users WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", idKasir);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Kasir berhasil dihapus.");
                        LoadKasir();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal menghapus kasir: " + ex.Message);
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Pilih kasir yang ingin dihapus!");
            }
        }
    }
}
