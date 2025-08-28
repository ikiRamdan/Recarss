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
using System.IO;

namespace ReCars
{
    public partial class FormTambahMobil : Form
    {
        private string pathGambar = "";

        public FormTambahMobil()
        {
            InitializeComponent();
            cmbStatus.Items.AddRange(new string[] { "tersedia", "disewa", "booking" });
            cmbStatus.SelectedIndex = 0;
        }

        private void btnUploadGambar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pathGambar = openFileDialog1.FileName;
                pictureCover.Image = Image.FromFile(pathGambar);
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string namaMobil = txtNamaMobil.Text;
            string tipe = txtTipe.Text;
            string noPlat = txtNoPlat.Text;
            string hargaSewaText = txtHargaSewa.Text;
            string status = cmbStatus.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(namaMobil) || string.IsNullOrWhiteSpace(tipe) ||
                string.IsNullOrWhiteSpace(noPlat) || string.IsNullOrWhiteSpace(hargaSewaText) || pictureCover.Image == null)
            {
                MessageBox.Show("Semua field harus diisi dan gambar harus dipilih.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(hargaSewaText, out decimal hargaSewa))
            {
                MessageBox.Show("Harga sewa harus berupa angka.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string fileName = Path.GetFileName(pathGambar);
                string folderPath = Application.StartupPath + @"\Assets\CoverMobil\";
                Directory.CreateDirectory(folderPath);
                string destinationPath = Path.Combine(folderPath, fileName);
                File.Copy(pathGambar, destinationPath, true);

                string connectionString = "server=localhost;user=root;password=;database=rental;";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO mobil (nama_mobil, tipe, no_plat, harga_sewa, status, cover) " +
                                   "VALUES (@nama, @tipe, @plat, @harga, @status, @cover)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nama", namaMobil);
                        cmd.Parameters.AddWithValue("@tipe", tipe);
                        cmd.Parameters.AddWithValue("@plat", noPlat);
                        cmd.Parameters.AddWithValue("@harga", hargaSewa);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@cover", "Assets/CoverMobil/" + fileName);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Data mobil berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
