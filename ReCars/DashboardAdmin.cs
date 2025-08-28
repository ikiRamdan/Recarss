using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReCars
{
    public partial class DashboardAdmin : Form
    {
        public DashboardAdmin()
        {
            InitializeComponent();
        }

        private void piclogo_Click(object sender, EventArgs e)
        {

        }
        private void LoadUserControl(UserControl uc)
        {
            panelContainer.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelContainer.Controls.Add(uc);
        }

        // Contoh pemanggilan:
        private void btnKelolaMobil_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_KelolaMobil());
        }


        private void btnKelolaKasir_Click_1(object sender, EventArgs e)
        {
            LoadUserControl(new UC_KelolaKasir());
        }

        private void btnLaporan_Click_1(object sender, EventArgs e)
        {
            LoadUserControl(new UC_LaporanTransaksi());
        }

        private void panelContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide(); // Sembunyikan form saat ini (Dashboard)
                LoginForm LoginForm = new LoginForm();
                LoginForm.Show();
            }
        }
    }
}
