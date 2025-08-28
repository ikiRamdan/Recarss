using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ReCars
{
    public partial class UC_KasirDashboard : UserControl
    {
        public UC_KasirDashboard()
        {
            InitializeComponent();
            LoadMobilTersedia();
        }

        private void LoadMobilTersedia()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("server=localhost;user=root;database=rental;password="))
                {
                    conn.Open();
                    string query = "SELECT id, nama_mobil, tipe, no_plat, harga_sewa, status FROM mobil WHERE status = 'tersedia'";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Buat kolom secara manual hanya jika belum ada
                    if (dgvMobil.Columns.Count == 0)
                    {
                        dgvMobil.Columns.Add("colId", "ID");
                        dgvMobil.Columns.Add("colNamaMobil", "Nama Mobil");
                        dgvMobil.Columns.Add("colTipe", "Tipe");
                        dgvMobil.Columns.Add("colNoPlat", "No. Plat");
                        dgvMobil.Columns.Add("colHargaSewa", "Harga Sewa");
                        dgvMobil.Columns.Add("colStatus", "Status");

                        // Optional: Atur kolom agar tidak bisa diedit
                        dgvMobil.ReadOnly = true;
                        dgvMobil.AllowUserToAddRows = false;
                        dgvMobil.RowTemplate.Height = 30;
                        dgvMobil.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    }

                    dgvMobil.Rows.Clear(); // Hapus baris lama

                    foreach (DataRow row in dt.Rows)
                    {
                        dgvMobil.Rows.Add(
                            row["id"],
                            row["nama_mobil"],
                            row["tipe"],
                            row["no_plat"],
                            Convert.ToDecimal(row["harga_sewa"]).ToString("C"),
                            row["status"]
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data mobil: " + ex.Message);
            }
        }

        private void dgvMobil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Opsional: aksi ketika sel diklik
        }
    }
}
