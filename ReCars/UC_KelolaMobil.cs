using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ReCars
{
    public partial class UC_KelolaMobil : UserControl
    {
        MySqlConnection conn = new MySqlConnection("server=localhost;user=root;database=rental;password=");

        public UC_KelolaMobil()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadDataMobil();
        }

        private void SetupDataGridView()
        {
            dgvMobil.Columns.Clear();
            dgvMobil.Rows.Clear();
            dgvMobil.AutoGenerateColumns = false;
            dgvMobil.RowTemplate.Height = 80;
            dgvMobil.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMobil.MultiSelect = false;
            dgvMobil.AllowUserToAddRows = false;

            dgvMobil.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "ID",
                DataPropertyName = "id",
                Width = 50
            });

            var imageCol = new DataGridViewImageColumn
            {
                Name = "colCover",
                HeaderText = "Cover",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 100
            };
            dgvMobil.Columns.Add(imageCol);

            dgvMobil.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNama",
                HeaderText = "Nama Mobil",
                Width = 150
            });

            dgvMobil.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTipe",
                HeaderText = "Tipe",
                Width = 100
            });

            dgvMobil.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPlat",
                HeaderText = "Plat Nomor",
                Width = 120
            });

            dgvMobil.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colHarga",
                HeaderText = "Harga Sewa",
                Width = 120
            });

            dgvMobil.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "Status",
                Width = 100
            });
        }

        private void LoadDataMobil(string keyword = "")
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string query = @"SELECT id, nama_mobil, tipe, no_plat, harga_sewa, status, cover 
                                 FROM mobil
                                 WHERE nama_mobil LIKE @keyword OR tipe LIKE @keyword";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvMobil.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    string coverPath = Path.Combine(Application.StartupPath, row["cover"].ToString());
                    Image img = File.Exists(coverPath) ? Image.FromFile(coverPath) : null;

                    dgvMobil.Rows.Add(
                        row["id"],
                        img,
                        row["nama_mobil"],
                        row["tipe"],
                        row["no_plat"],
                        Convert.ToDecimal(row["harga_sewa"]).ToString("C"),
                        row["status"]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void txtSearchMobil_TextChanged(object sender, EventArgs e)
        {
            LoadDataMobil(txtSearchMobil.Text);
        }

        private void btnCariMobil_Click(object sender, EventArgs e)
        {
            LoadDataMobil(txtSearchMobil.Text);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            FormTambahMobil form = new FormTambahMobil();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadDataMobil();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMobil.CurrentRow != null && !dgvMobil.CurrentRow.IsNewRow)
            {
                object value = dgvMobil.CurrentRow.Cells["colId"].Value;
                if (value == null || value == DBNull.Value)
                {
                    MessageBox.Show("Data ID tidak valid!");
                    return;
                }

                int idMobil = Convert.ToInt32(dgvMobil.CurrentRow.Cells["colId"].Value);
                FormEditMobil form = new FormEditMobil(idMobil);
                form.ShowDialog();

                {
                    LoadDataMobil();
                }
            }
        }

        private void dgvMobil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional jika kamu ingin bikin klik gambar nanti
        }

        private void panelTopbarKasir_Paint(object sender, PaintEventArgs e)
        {
            // Kosongkan jika tidak dipakai
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvMobil.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show("Yakin ingin menghapus mobil ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    int idMobil = Convert.ToInt32(dgvMobil.CurrentRow.Cells["colId"].Value);

                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM mobil WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", idMobil);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Mobil berhasil dihapus.");
                        LoadDataMobil();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal menghapus mobil: " + ex.Message);
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Pilih mobil yang ingin dihapus!");
            }
        }
    }
}
