using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ReCars
{
    public partial class UC_KasirBooking : UserControl
    {
        private MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=rental;");
        private Dictionary<string, int> mobilMap = new Dictionary<string, int>();
        private Dictionary<string, decimal> hargaMap = new Dictionary<string, decimal>();
        private int idKasir = 2; // Ganti dengan session login kasir kalau ada

        public UC_KasirBooking()
        {
            InitializeComponent();
            LoadMobil();
            LoadBookingPreview();
        }

        private void LoadMobil()
        {
            try
            {
                conn.Open();
                string query = "SELECT id, nama_mobil, harga_sewa FROM mobil WHERE status = 'tersedia'";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                cmbMobilBooking.Items.Clear();
                mobilMap.Clear();
                hargaMap.Clear();

                while (reader.Read())
                {
                    string namaMobil = reader.GetString("nama_mobil");
                    int idMobil = reader.GetInt32("id");
                    decimal harga = reader.GetDecimal("harga_sewa");

                    cmbMobilBooking.Items.Add(namaMobil);
                    mobilMap[namaMobil] = idMobil;
                    hargaMap[namaMobil] = harga;
                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data mobil: " + ex.Message);
            }
        }

      

       
           

        private void LoadBookingPreview()
        {
            try
            {
                conn.Open();
                string query = @"SELECT t.id, m.nama_mobil AS mobil, t.nama_pelanggan, t.email, t.tgl_sewa, t.durasi, t.total_harga 
                                 FROM transaksi t
                                 JOIN mobil m ON t.id_mobil = m.id
                                 WHERE t.status = 'booking'
                                 ORDER BY t.id DESC";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBookingPreview.DataSource = dt;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat booking: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            cmbMobilBooking.SelectedIndex = -1;
            txtNamaPelanggan.Clear();
            txtEmailPelanggan.Clear();
            numDurasi.Value = 1;
            lblTotalHarga.Text = "Rp. 0";
        }

        private void btnHitungHarga_Click_1(object sender, EventArgs e)
        {

            if (cmbMobilBooking.SelectedItem != null && numDurasi.Value > 0)
            {
                string namaMobil = cmbMobilBooking.SelectedItem.ToString();
                decimal harga = hargaMap[namaMobil];
                int durasi = (int)numDurasi.Value;
                decimal total = harga * durasi;

                lblTotalHarga.Text = "Rp. " + total.ToString("N0");
            }
            else
            {
                MessageBox.Show("Pilih mobil dan masukkan durasi.");
            }
        }

        private void btnSimpanBooking_Click_1(object sender, EventArgs e)
        {
            if (cmbMobilBooking.SelectedItem == null || string.IsNullOrWhiteSpace(txtNamaPelanggan.Text) || string.IsNullOrWhiteSpace(txtEmailPelanggan.Text))
            {
                MessageBox.Show("Lengkapi semua data booking.");
                return;
            }

            try
            {
                string namaMobil = cmbMobilBooking.SelectedItem.ToString();
                int idMobil = mobilMap[namaMobil];
                string namaPelanggan = txtNamaPelanggan.Text;
                string email = txtEmailPelanggan.Text;
                DateTime tglSewa = dtpTanggalSewa.Value;
                int durasi = (int)numDurasi.Value;
                decimal totalHarga = hargaMap[namaMobil] * durasi;

                conn.Open();
                string query = "INSERT INTO transaksi (id_mobil, id_kasir, nama_pelanggan, email, tgl_sewa, durasi, total_harga, status) " +
                               "VALUES (@id_mobil, @id_kasir, @nama_pelanggan, @email, @tgl_sewa, @durasi, @total_harga, 'booking')";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id_mobil", idMobil);
                cmd.Parameters.AddWithValue("@id_kasir", idKasir);
                cmd.Parameters.AddWithValue("@nama_pelanggan", namaPelanggan);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@tgl_sewa", tglSewa);
                cmd.Parameters.AddWithValue("@durasi", durasi);
                cmd.Parameters.AddWithValue("@total_harga", totalHarga);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Booking berhasil disimpan.");
                ClearForm();
                LoadBookingPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan booking: " + ex.Message);
            }
        }
    }
}
