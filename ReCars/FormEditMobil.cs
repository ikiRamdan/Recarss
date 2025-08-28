using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ReCars
{
    public partial class FormEditMobil : Form
    {
        private string pathGambar = "";
        private int idMobil;
        private string namaFileCoverLama = "";

        MySqlConnection conn = new MySqlConnection("server=localhost;user=root;database=rental;password=");

        public FormEditMobil(int idMobil)
        {
            InitializeComponent();
            this.idMobil = idMobil;
            cmbStatus.Items.AddRange(new string[] { "tersedia", "disewa", "booking" });
            cmbStatus.SelectedIndex = 0;
            LoadDataMobil();
        }

        private void LoadDataMobil()
        {
            try
            {
                conn.Open();
                string query = "SELECT * FROM mobil WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idMobil);

                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtNamaMobil.Text = reader["nama_mobil"].ToString();
                    txtTipe.Text = reader["tipe"].ToString();
                    txtNoPlat.Text = reader["no_plat"].ToString();
                    txtHargaSewa.Text = reader["harga_sewa"].ToString();
                    cmbStatus.SelectedItem = reader["status"].ToString();

                    namaFileCoverLama = reader["cover"].ToString();
                    string path = Path.Combine(Application.StartupPath, namaFileCoverLama);
                    if (File.Exists(path))
                        pictureCover.Image = Image.FromFile(path);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data mobil: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
            

     

        private void panelTopbar_Paint(object sender, PaintEventArgs e)
        {
            // Optional
        }

        private void btnUploadGambar_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pathGambar = openFileDialog1.FileName;
                pictureCover.Image = Image.FromFile(pathGambar);
            }
        }

        private void btnSimpan_Click_1(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string namaFileBaru = namaFileCoverLama;
                if (!string.IsNullOrEmpty(pathGambar))
                {
                    string folderTujuan = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(folderTujuan))
                        Directory.CreateDirectory(folderTujuan);

                    namaFileBaru = "Images/" + Path.GetFileName(pathGambar);
                    string fullPathBaru = Path.Combine(Application.StartupPath, namaFileBaru);

                    if (!File.Exists(fullPathBaru))
                        File.Copy(pathGambar, fullPathBaru);
                }

                string query = @"UPDATE mobil SET 
                                nama_mobil = @nama, 
                                tipe = @tipe, 
                                no_plat = @plat, 
                                harga_sewa = @harga, 
                                status = @status,
                                cover = @cover 
                                WHERE id = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nama", txtNamaMobil.Text);
                cmd.Parameters.AddWithValue("@tipe", txtTipe.Text);
                cmd.Parameters.AddWithValue("@plat", txtNoPlat.Text);
                cmd.Parameters.AddWithValue("@harga", txtHargaSewa.Text);
                cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem?.ToString() ?? "Tersedia");
                cmd.Parameters.AddWithValue("@cover", namaFileBaru);
                cmd.Parameters.AddWithValue("@id", idMobil);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil diperbarui.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
