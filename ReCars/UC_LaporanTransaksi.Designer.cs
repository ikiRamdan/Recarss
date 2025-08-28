namespace ReCars
{
    partial class UC_LaporanTransaksi
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTopbarKasir = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.lblJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnExportPDF = new Guna.UI2.WinForms.Guna2Button();
            this.btnFilter = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.dgvLaporanTransaksi = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMobil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKasir = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPelanggan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTanggal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDurasi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalHarga = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelTopbarKasir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaporanTransaksi)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTopbarKasir
            // 
            this.panelTopbarKasir.Controls.Add(this.lblJudul);
            this.panelTopbarKasir.Controls.Add(this.btnExportPDF);
            this.panelTopbarKasir.Controls.Add(this.btnFilter);
            this.panelTopbarKasir.Controls.Add(this.txtSearch);
            this.panelTopbarKasir.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopbarKasir.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.panelTopbarKasir.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.panelTopbarKasir.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.panelTopbarKasir.Location = new System.Drawing.Point(0, 0);
            this.panelTopbarKasir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelTopbarKasir.Name = "panelTopbarKasir";
            this.panelTopbarKasir.Size = new System.Drawing.Size(1155, 85);
            this.panelTopbarKasir.TabIndex = 8;
            this.panelTopbarKasir.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTopbarKasir_Paint);
            // 
            // lblJudul
            // 
            this.lblJudul.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblJudul.BackColor = System.Drawing.Color.Transparent;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI Black", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblJudul.Location = new System.Drawing.Point(3, 26);
            this.lblJudul.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(209, 33);
            this.lblJudul.TabIndex = 8;
            this.lblJudul.Text = "Laporan Transaksi";
            this.lblJudul.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnExportPDF
            // 
            this.btnExportPDF.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportPDF.BackColor = System.Drawing.Color.Transparent;
            this.btnExportPDF.BorderRadius = 20;
            this.btnExportPDF.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnExportPDF.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnExportPDF.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnExportPDF.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnExportPDF.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnExportPDF.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportPDF.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnExportPDF.Location = new System.Drawing.Point(1010, 20);
            this.btnExportPDF.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnExportPDF.Name = "btnExportPDF";
            this.btnExportPDF.ShadowDecoration.BorderRadius = 25;
            this.btnExportPDF.ShadowDecoration.Enabled = true;
            this.btnExportPDF.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.btnExportPDF.Size = new System.Drawing.Size(132, 50);
            this.btnExportPDF.TabIndex = 7;
            this.btnExportPDF.Text = "Cetak PDF";
            this.btnExportPDF.Click += new System.EventHandler(this.btnExportPDF_Click);
            // 
            // btnFilter
            // 
            this.btnFilter.BackColor = System.Drawing.Color.Transparent;
            this.btnFilter.BorderRadius = 20;
            this.btnFilter.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFilter.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFilter.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFilter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFilter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnFilter.Location = new System.Drawing.Point(738, 20);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.ShadowDecoration.BorderRadius = 25;
            this.btnFilter.ShadowDecoration.Enabled = true;
            this.btnFilter.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.btnFilter.Size = new System.Drawing.Size(164, 50);
            this.btnFilter.TabIndex = 6;
            this.btnFilter.Text = "filter";
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.Transparent;
            this.txtSearch.BorderRadius = 20;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "search";
            this.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearch.FillColor = System.Drawing.Color.Silver;
            this.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearch.Location = new System.Drawing.Point(293, 20);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "";
            this.txtSearch.SelectedText = "";
            this.txtSearch.ShadowDecoration.BorderRadius = 25;
            this.txtSearch.ShadowDecoration.Enabled = true;
            this.txtSearch.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.txtSearch.Size = new System.Drawing.Size(429, 50);
            this.txtSearch.TabIndex = 0;
            // 
            // dgvLaporanTransaksi
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvLaporanTransaksi.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLaporanTransaksi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLaporanTransaksi.ColumnHeadersHeight = 18;
            this.dgvLaporanTransaksi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvLaporanTransaksi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNo,
            this.colMobil,
            this.colKasir,
            this.colPelanggan,
            this.colTanggal,
            this.colDurasi,
            this.colTotalHarga,
            this.colStatus});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLaporanTransaksi.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvLaporanTransaksi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLaporanTransaksi.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvLaporanTransaksi.Location = new System.Drawing.Point(0, 85);
            this.dgvLaporanTransaksi.Name = "dgvLaporanTransaksi";
            this.dgvLaporanTransaksi.RowHeadersVisible = false;
            this.dgvLaporanTransaksi.RowHeadersWidth = 51;
            this.dgvLaporanTransaksi.RowTemplate.Height = 24;
            this.dgvLaporanTransaksi.Size = new System.Drawing.Size(1155, 656);
            this.dgvLaporanTransaksi.TabIndex = 9;
            this.dgvLaporanTransaksi.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvLaporanTransaksi.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvLaporanTransaksi.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvLaporanTransaksi.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvLaporanTransaksi.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvLaporanTransaksi.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvLaporanTransaksi.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvLaporanTransaksi.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvLaporanTransaksi.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvLaporanTransaksi.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvLaporanTransaksi.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvLaporanTransaksi.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvLaporanTransaksi.ThemeStyle.HeaderStyle.Height = 18;
            this.dgvLaporanTransaksi.ThemeStyle.ReadOnly = false;
            this.dgvLaporanTransaksi.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvLaporanTransaksi.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLaporanTransaksi.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvLaporanTransaksi.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvLaporanTransaksi.ThemeStyle.RowsStyle.Height = 24;
            this.dgvLaporanTransaksi.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvLaporanTransaksi.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // colNo
            // 
            this.colNo.HeaderText = "No";
            this.colNo.MinimumWidth = 6;
            this.colNo.Name = "colNo";
            // 
            // colMobil
            // 
            this.colMobil.HeaderText = "Nama Mobil";
            this.colMobil.MinimumWidth = 6;
            this.colMobil.Name = "colMobil";
            // 
            // colKasir
            // 
            this.colKasir.HeaderText = "Nama Kasir";
            this.colKasir.MinimumWidth = 6;
            this.colKasir.Name = "colKasir";
            // 
            // colPelanggan
            // 
            this.colPelanggan.HeaderText = "Nama Pelanggan";
            this.colPelanggan.MinimumWidth = 6;
            this.colPelanggan.Name = "colPelanggan";
            // 
            // colTanggal
            // 
            this.colTanggal.HeaderText = "Tanggal Sewa";
            this.colTanggal.MinimumWidth = 6;
            this.colTanggal.Name = "colTanggal";
            // 
            // colDurasi
            // 
            this.colDurasi.HeaderText = "Durasi (hari)";
            this.colDurasi.MinimumWidth = 6;
            this.colDurasi.Name = "colDurasi";
            // 
            // colTotalHarga
            // 
            this.colTotalHarga.HeaderText = "Total Harga";
            this.colTotalHarga.MinimumWidth = 6;
            this.colTotalHarga.Name = "colTotalHarga";
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            // 
            // UC_LaporanTransaksi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.Controls.Add(this.dgvLaporanTransaksi);
            this.Controls.Add(this.panelTopbarKasir);
            this.Name = "UC_LaporanTransaksi";
            this.Size = new System.Drawing.Size(1155, 741);
            this.panelTopbarKasir.ResumeLayout(false);
            this.panelTopbarKasir.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaporanTransaksi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel panelTopbarKasir;
        private Guna.UI2.WinForms.Guna2Button btnExportPDF;
        private Guna.UI2.WinForms.Guna2Button btnFilter;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJudul;
        private Guna.UI2.WinForms.Guna2DataGridView dgvLaporanTransaksi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMobil;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKasir;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPelanggan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTanggal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDurasi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalHarga;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}
