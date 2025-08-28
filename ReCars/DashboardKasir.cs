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
    public partial class DashboardKasir : Form
    {
        public DashboardKasir()
        {
            InitializeComponent();
        }
        private void ShowUC(UserControl uc)
        {
            panelContainerKasir.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelContainerKasir.Controls.Add(uc);
        }

        private void btnTransaksi_Click(object sender, EventArgs e)
        {
            ShowUC(new UC_KasirTransaksi());
        }

        private void btnDashboardKasir_Click(object sender, EventArgs e)
        {
            ShowUC(new UC_KasirDashboard());
        }

        private void btnBookingKasir_Click(object sender, EventArgs e)
        {
            ShowUC(new UC_KasirBooking());
        }

        private void lblName_Click(object sender, EventArgs e)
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
