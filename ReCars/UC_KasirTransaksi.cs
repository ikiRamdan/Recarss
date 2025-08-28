using MySql.Data.MySqlClient;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;

namespace ReCars
{
    public partial class UC_KasirTransaksi : UserControl
    {
        MySqlConnection conn = new MySqlConnection("server=localhost;user=root;database=rental;password=");

        public static class Session
        {
            public static int UserId { get; set; }
        }

        public UC_KasirTransaksi()
        {
            InitializeComponent();

            // SET ID KASIR YANG VALID DARI TABEL users
            Session.UserId = 2; // <-- Ganti dengan ID kasir valid dari tabel `users`

            LoadMobil();
            LoadTransaksiTerakhir();
        }

        private void LoadMobil()
        {
            cmbMobilTransaksi.Items.Clear();
            try
            {
                conn.Open();
                string query = "SELECT id, nama_mobil, harga_sewa FROM mobil WHERE status = 'Tersedia'";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cmbMobilTransaksi.Items.Add(new ComboboxItem
                    {
                        Text = reader["nama_mobil"].ToString(),
                        Value = new MobilItem
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nama = reader["nama_mobil"].ToString(),
                            Harga = Convert.ToDecimal(reader["harga_sewa"])
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load mobil: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void LoadTransaksiTerakhir()
        {
            try
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close(); // Tutup dulu kalau masih terbuka

                conn.Open();

                string query = @"SELECT t.id, m.nama_mobil, t.nama_pelanggan, t.tgl_sewa, t.durasi, t.total_harga
                         FROM transaksi t 
                         JOIN mobil m ON t.id_mobil = m.id
                         ORDER BY t.id DESC LIMIT 5";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTransaksi.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    dgvTransaksi.Rows.Add(
                        row["id"],
                        row["nama_mobil"],
                        row["nama_pelanggan"],
                        Convert.ToDateTime(row["tgl_sewa"]).ToString("yyyy-MM-dd"),
                        row["durasi"],
                        Convert.ToDecimal(row["total_harga"]).ToString("N0")
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load transaksi: " + ex.Message);
            }
            finally
            {
                conn.Close(); // Pastikan ditutup
            }
        }

        private void CetakStrukPDF(int idTransaksi)
        {
            try
            {
                conn.Open();
                string query = @"SELECT t.id, m.nama_mobil, t.nama_pelanggan, t.email, t.tgl_sewa, t.durasi, t.total_harga 
                                 FROM transaksi t 
                                 JOIN mobil m ON t.id_mobil = m.id 
                                 WHERE t.id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idTransaksi);
                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    PdfDocument doc = new PdfDocument();
                    doc.Info.Title = "Struk Transaksi";
                    PdfPage page = doc.AddPage();
                    XGraphics gfx = XGraphics.FromPdfPage(page);
                    XFont font = new XFont("Verdana", 12, XFontStyle.Regular);

                    gfx.DrawString("STRUK TRANSAKSI SEWA MOBIL", new XFont("Verdana", 14, XFontStyle.Bold), XBrushes.Black, new XRect(0, 30, page.Width, 40), XStringFormats.TopCenter);
                    gfx.DrawString("ID Transaksi: " + reader["id"], font, XBrushes.Black, 50, 80);
                    gfx.DrawString("Nama Mobil : " + reader["nama_mobil"], font, XBrushes.Black, 50, 100);
                    gfx.DrawString("Nama Pelanggan: " + reader["nama_pelanggan"], font, XBrushes.Black, 50, 120);
                    gfx.DrawString("Email: " + reader["email"], font, XBrushes.Black, 50, 140);
                    gfx.DrawString("Tanggal Sewa: " + Convert.ToDateTime(reader["tgl_sewa"]).ToString("yyyy-MM-dd"), font, XBrushes.Black, 50, 160);
                    gfx.DrawString("Durasi: " + reader["durasi"] + " hari", font, XBrushes.Black, 50, 180);
                    gfx.DrawString("Total Harga: Rp " + Convert.ToDecimal(reader["total_harga"]).ToString("N0"), font, XBrushes.Black, 50, 200);

                    string filename = $"Struk_Transaksi_{reader["id"]}.pdf";
                    string path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), filename);
                    doc.Save(path);
                    Process.Start("explorer.exe", path);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal cetak struk: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void ClearForm()
        {
            cmbMobilTransaksi.SelectedIndex = -1;
            txtNamaPelangganT.Clear();
            txtEmailPelangganT.Clear();
            lblTotalHargaT.Text = "Rp 0";
            numDurasiT.Value = 1;
        }

        private void btnHitungHargaT_Click(object sender, EventArgs e)
        {
            if (cmbMobilTransaksi.SelectedItem != null && numDurasiT.Value > 0)
            {
                var selected = (MobilItem)((ComboboxItem)cmbMobilTransaksi.SelectedItem).Value;
                decimal total = selected.Harga * numDurasiT.Value;
                lblTotalHargaT.Text = $"Rp {total:N0}";
            }
        }

        private void btnSimpanTransaksi_Click(object sender, EventArgs e)
        {
            if (cmbMobilTransaksi.SelectedItem == null || txtNamaPelangganT.Text == "" || txtEmailPelangganT.Text == "")
            {
                MessageBox.Show("Isi semua field terlebih dahulu!");
                return;
            }

            var mobil = (MobilItem)((ComboboxItem)cmbMobilTransaksi.SelectedItem).Value;
            decimal total = mobil.Harga * numDurasiT.Value;

            try
            {
                conn.Open();
                string query = @"
                    INSERT INTO transaksi (id_mobil, id_kasir, nama_pelanggan, email, tgl_sewa, durasi, total_harga, status) 
                    VALUES (@id_mobil, @id_kasir, @nama_pelanggan, @email, @tgl_sewa, @durasi, @total_harga, 'selesai');
                    UPDATE mobil SET status='disewa' WHERE id=@id_mobil;
                ";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id_mobil", mobil.Id);
                cmd.Parameters.AddWithValue("@id_kasir", Session.UserId);
                cmd.Parameters.AddWithValue("@nama_pelanggan", txtNamaPelangganT.Text);
                cmd.Parameters.AddWithValue("@email", txtEmailPelangganT.Text);
                cmd.Parameters.AddWithValue("@tgl_sewa", dtpTanggalSewaT.Value);
                cmd.Parameters.AddWithValue("@durasi", numDurasiT.Value);
                cmd.Parameters.AddWithValue("@total_harga", total);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Transaksi berhasil disimpan!");
                LoadTransaksiTerakhir();
                LoadMobil();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal simpan transaksi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnCetakStruk_Click(object sender, EventArgs e)
        {
            if (dgvTransaksi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvTransaksi.CurrentRow.Cells[0].Value);
                CetakStrukPDF(id);
            }
        }

        // Kelas bantu
        class ComboboxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }
            public override string ToString() => Text;
        }

        class MobilItem
        {
            public int Id { get; set; }
            public string Nama { get; set; }
            public decimal Harga { get; set; }
        }
    }
}
