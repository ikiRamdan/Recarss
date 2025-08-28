using MySql.Data.MySqlClient;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace ReCars
{
    public partial class UC_LaporanTransaksi : UserControl
    {
        public UC_LaporanTransaksi()
        {
            InitializeComponent();
            LoadLaporanTransaksi();
        }

        // Load data transaksi dari database ke DataGridView
        private void LoadLaporanTransaksi()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("server=localhost;user=root;database=rental;password="))
                {
                    conn.Open();

                    if (dgvLaporanTransaksi.Columns.Count == 0)
                    {
                        dgvLaporanTransaksi.Columns.Add("colId", "ID");
                        dgvLaporanTransaksi.Columns.Add("colNama", "Pelanggan");
                        dgvLaporanTransaksi.Columns.Add("colEmail", "Email");
                        dgvLaporanTransaksi.Columns.Add("colTanggal", "Tgl Sewa");
                        dgvLaporanTransaksi.Columns.Add("colDurasi", "Durasi");
                        dgvLaporanTransaksi.Columns.Add("colTotal", "Total");
                        dgvLaporanTransaksi.Columns.Add("colStatus", "Status");
                        dgvLaporanTransaksi.Columns.Add("colMobil", "Mobil");
                        dgvLaporanTransaksi.Columns.Add("colKasir", "Kasir");
                    }

                    dgvLaporanTransaksi.Rows.Clear();

                    string query = @"
                        SELECT t.id, t.nama_pelanggan, t.email, t.tgl_sewa, t.durasi, 
                               t.total_harga, t.status, m.nama_mobil, u.name AS kasir
                        FROM transaksi t
                        JOIN mobil m ON t.id_mobil = m.id
                        JOIN users u ON t.id_kasir = u.id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        dgvLaporanTransaksi.Rows.Add(
                            row["id"],
                            row["nama_pelanggan"],
                            row["email"],
                            Convert.ToDateTime(row["tgl_sewa"]).ToString("dd/MM/yyyy HH:mm"),
                            row["durasi"] + " hari",
                            Convert.ToDecimal(row["total_harga"]).ToString("C"),
                            row["status"],
                            row["nama_mobil"],
                            row["kasir"]
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat laporan transaksi: " + ex.Message);
            }
        }

        // Export isi DataGridView ke PDF menggunakan PDFsharp
        private void ExportToPDF()
        {
            try
            {
                PdfDocument document = new PdfDocument();
                document.Info.Title = "Laporan Transaksi";
                PdfPage page = document.AddPage();
                XGraphics gfx = XGraphics.FromPdfPage(page);

                XFont fontTitle = new XFont("Verdana", 14, XFontStyle.Bold);
                XFont fontHeader = new XFont("Verdana", 10, XFontStyle.Bold);
                XFont fontContent = new XFont("Verdana", 9, XFontStyle.Regular);

                int marginTop = 40;
                int lineHeight = 24;
                int x = 40;
                int y = marginTop;

                // Judul
                gfx.DrawString("Laporan Transaksi", fontTitle, XBrushes.Black,
                    new XRect(0, y, page.Width, 20), XStringFormats.TopCenter);
                y += lineHeight + 10;

                // Header kolom
                string[] headers = { "ID", "Pelanggan", "Email", "Tgl Sewa", "Durasi", "Total", "Status", "Mobil", "Kasir" };
                int[] colWidths = { 30, 90, 110, 85, 55, 80, 60, 90, 80 };
                int colX = x;

                for (int i = 0; i < headers.Length; i++)
                {
                    gfx.DrawRectangle(XPens.Black, XBrushes.LightGray, colX, y, colWidths[i], lineHeight);
                    gfx.DrawString(headers[i], fontHeader, XBrushes.Black,
                        new XRect(colX + 3, y + 4, colWidths[i], lineHeight), XStringFormats.TopLeft);
                    colX += colWidths[i];
                }

                y += lineHeight;

                // Isi Data
                foreach (DataGridViewRow row in dgvLaporanTransaksi.Rows)
                {
                    if (row.IsNewRow) continue;
                    colX = x;

                    for (int i = 0; i < headers.Length; i++)
                    {
                        if (i >= row.Cells.Count) continue;
                        object value = row.Cells[i].Value;
                        string text = "";

                        if (value != null)
                        {
                            string header = headers[i];

                            if (header == "Tgl Sewa" && DateTime.TryParse(value.ToString(), out DateTime tgl))
                                text = tgl.ToString("dd/MM/yyyy");
                            else if (header == "Total" && decimal.TryParse(value.ToString().Replace("Rp", "").Replace(",", "").Trim(), out decimal total))
                                text = "Rp " + total.ToString("N0");
                            else
                                text = value.ToString();
                        }

                        gfx.DrawRectangle(XPens.Black, colX, y, colWidths[i], lineHeight);
                        gfx.DrawString(text, fontContent, XBrushes.Black,
                            new XRect(colX + 3, y + 4, colWidths[i], lineHeight), XStringFormats.TopLeft);

                        colX += colWidths[i];
                    }

                    y += lineHeight;

                    // Tambah halaman baru jika melebihi panjang halaman
                    if (y > page.Height - 50)
                    {
                        page = document.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        y = marginTop;
                    }
                }

                // Simpan PDF
                string filename = $"Laporan_Transaksi_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), filename);
                document.Save(path);
                Process.Start("explorer.exe", path);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal export PDF: " + ex.Message);
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            ExportToPDF();
        }

        private void panelTopbarKasir_Paint(object sender, PaintEventArgs e)
        {
            // Optional: tambahkan efek background jika perlu
        }
    }
}
