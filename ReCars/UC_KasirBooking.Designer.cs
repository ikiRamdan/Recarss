namespace ReCars
{
    partial class UC_KasirBooking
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTopbarKasir = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.btnCari = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelInput = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.cmbMobilBooking = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dgvBookingPreview = new Guna.UI2.WinForms.Guna2DataGridView();
            this.txtNamaPelanggan = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtEmailPelanggan = new Guna.UI2.WinForms.Guna2TextBox();
            this.dtpTanggalSewa = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.numDurasi = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblTotalHarga = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnHitungHarga = new Guna.UI2.WinForms.Guna2Button();
            this.btnSimpanBooking = new Guna.UI2.WinForms.Guna2Button();
            this.panelTopbarKasir.SuspendLayout();
            this.panelInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookingPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDurasi)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTopbarKasir
            // 
            this.panelTopbarKasir.Controls.Add(this.btnCari);
            this.panelTopbarKasir.Controls.Add(this.txtSearch);
            this.panelTopbarKasir.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopbarKasir.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.panelTopbarKasir.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.panelTopbarKasir.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.panelTopbarKasir.Location = new System.Drawing.Point(0, 0);
            this.panelTopbarKasir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelTopbarKasir.Name = "panelTopbarKasir";
            this.panelTopbarKasir.Size = new System.Drawing.Size(1147, 85);
            this.panelTopbarKasir.TabIndex = 5;
            // 
            // btnCari
            // 
            this.btnCari.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCari.BackColor = System.Drawing.Color.Transparent;
            this.btnCari.BorderRadius = 20;
            this.btnCari.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCari.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCari.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCari.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCari.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnCari.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCari.Location = new System.Drawing.Point(909, 20);
            this.btnCari.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCari.Name = "btnCari";
            this.btnCari.ShadowDecoration.BorderRadius = 25;
            this.btnCari.ShadowDecoration.Enabled = true;
            this.btnCari.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.btnCari.Size = new System.Drawing.Size(201, 50);
            this.btnCari.TabIndex = 6;
            this.btnCari.Text = "filter";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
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
            this.txtSearch.Location = new System.Drawing.Point(31, 20);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "";
            this.txtSearch.SelectedText = "";
            this.txtSearch.ShadowDecoration.BorderRadius = 25;
            this.txtSearch.ShadowDecoration.Enabled = true;
            this.txtSearch.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.txtSearch.Size = new System.Drawing.Size(839, 50);
            this.txtSearch.TabIndex = 0;
            // 
            // panelInput
            // 
            this.panelInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelInput.BorderRadius = 25;
            this.panelInput.Controls.Add(this.btnSimpanBooking);
            this.panelInput.Controls.Add(this.btnHitungHarga);
            this.panelInput.Controls.Add(this.lblTotalHarga);
            this.panelInput.Controls.Add(this.numDurasi);
            this.panelInput.Controls.Add(this.dtpTanggalSewa);
            this.panelInput.Controls.Add(this.txtEmailPelanggan);
            this.panelInput.Controls.Add(this.txtNamaPelanggan);
            this.panelInput.Controls.Add(this.cmbMobilBooking);
            this.panelInput.FillColor = System.Drawing.Color.Silver;
            this.panelInput.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(58)))), ((int)(((byte)(89)))));
            this.panelInput.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.panelInput.Location = new System.Drawing.Point(31, 119);
            this.panelInput.Margin = new System.Windows.Forms.Padding(4);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(304, 508);
            this.panelInput.TabIndex = 6;
            // 
            // cmbMobilBooking
            // 
            this.cmbMobilBooking.BackColor = System.Drawing.Color.Transparent;
            this.cmbMobilBooking.BorderRadius = 18;
            this.cmbMobilBooking.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbMobilBooking.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMobilBooking.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbMobilBooking.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbMobilBooking.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMobilBooking.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbMobilBooking.ItemHeight = 30;
            this.cmbMobilBooking.Location = new System.Drawing.Point(53, 19);
            this.cmbMobilBooking.Name = "cmbMobilBooking";
            this.cmbMobilBooking.Size = new System.Drawing.Size(197, 36);
            this.cmbMobilBooking.TabIndex = 8;
            // 
            // dgvBookingPreview
            // 
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            this.dgvBookingPreview.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvBookingPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBookingPreview.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvBookingPreview.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBookingPreview.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvBookingPreview.ColumnHeadersHeight = 4;
            this.dgvBookingPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBookingPreview.DefaultCellStyle = dataGridViewCellStyle12;
            this.dgvBookingPreview.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBookingPreview.Location = new System.Drawing.Point(381, 119);
            this.dgvBookingPreview.Margin = new System.Windows.Forms.Padding(4);
            this.dgvBookingPreview.Name = "dgvBookingPreview";
            this.dgvBookingPreview.RowHeadersVisible = false;
            this.dgvBookingPreview.RowHeadersWidth = 51;
            this.dgvBookingPreview.Size = new System.Drawing.Size(729, 508);
            this.dgvBookingPreview.TabIndex = 7;
            this.dgvBookingPreview.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBookingPreview.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvBookingPreview.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvBookingPreview.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvBookingPreview.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvBookingPreview.ThemeStyle.BackColor = System.Drawing.Color.Gainsboro;
            this.dgvBookingPreview.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBookingPreview.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvBookingPreview.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvBookingPreview.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBookingPreview.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBookingPreview.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvBookingPreview.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvBookingPreview.ThemeStyle.ReadOnly = false;
            this.dgvBookingPreview.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBookingPreview.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBookingPreview.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBookingPreview.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvBookingPreview.ThemeStyle.RowsStyle.Height = 22;
            this.dgvBookingPreview.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBookingPreview.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // txtNamaPelanggan
            // 
            this.txtNamaPelanggan.BackColor = System.Drawing.Color.Transparent;
            this.txtNamaPelanggan.BorderRadius = 20;
            this.txtNamaPelanggan.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNamaPelanggan.DefaultText = "masukan nama pelanggan";
            this.txtNamaPelanggan.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNamaPelanggan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNamaPelanggan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNamaPelanggan.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNamaPelanggan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNamaPelanggan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNamaPelanggan.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNamaPelanggan.Location = new System.Drawing.Point(53, 74);
            this.txtNamaPelanggan.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNamaPelanggan.Name = "txtNamaPelanggan";
            this.txtNamaPelanggan.PlaceholderText = "";
            this.txtNamaPelanggan.SelectedText = "";
            this.txtNamaPelanggan.Size = new System.Drawing.Size(197, 48);
            this.txtNamaPelanggan.TabIndex = 8;
            // 
            // txtEmailPelanggan
            // 
            this.txtEmailPelanggan.BackColor = System.Drawing.Color.Transparent;
            this.txtEmailPelanggan.BorderRadius = 20;
            this.txtEmailPelanggan.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmailPelanggan.DefaultText = "masukan email pelanggan";
            this.txtEmailPelanggan.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtEmailPelanggan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtEmailPelanggan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmailPelanggan.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmailPelanggan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmailPelanggan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmailPelanggan.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmailPelanggan.Location = new System.Drawing.Point(53, 143);
            this.txtEmailPelanggan.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEmailPelanggan.Name = "txtEmailPelanggan";
            this.txtEmailPelanggan.PlaceholderText = "";
            this.txtEmailPelanggan.SelectedText = "";
            this.txtEmailPelanggan.Size = new System.Drawing.Size(197, 48);
            this.txtEmailPelanggan.TabIndex = 9;
            // 
            // dtpTanggalSewa
            // 
            this.dtpTanggalSewa.BackColor = System.Drawing.Color.Transparent;
            this.dtpTanggalSewa.BorderRadius = 20;
            this.dtpTanggalSewa.Checked = true;
            this.dtpTanggalSewa.FillColor = System.Drawing.Color.White;
            this.dtpTanggalSewa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTanggalSewa.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpTanggalSewa.Location = new System.Drawing.Point(53, 210);
            this.dtpTanggalSewa.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpTanggalSewa.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpTanggalSewa.Name = "dtpTanggalSewa";
            this.dtpTanggalSewa.Size = new System.Drawing.Size(197, 48);
            this.dtpTanggalSewa.TabIndex = 8;
            this.dtpTanggalSewa.Value = new System.DateTime(2025, 6, 12, 13, 41, 51, 200);
            // 
            // numDurasi
            // 
            this.numDurasi.BackColor = System.Drawing.Color.Transparent;
            this.numDurasi.BorderRadius = 20;
            this.numDurasi.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numDurasi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numDurasi.Location = new System.Drawing.Point(53, 275);
            this.numDurasi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numDurasi.Name = "numDurasi";
            this.numDurasi.Size = new System.Drawing.Size(197, 48);
            this.numDurasi.TabIndex = 10;
            // 
            // lblTotalHarga
            // 
            this.lblTotalHarga.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalHarga.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalHarga.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalHarga.Location = new System.Drawing.Point(64, 330);
            this.lblTotalHarga.Name = "lblTotalHarga";
            this.lblTotalHarga.Size = new System.Drawing.Size(172, 39);
            this.lblTotalHarga.TabIndex = 8;
            this.lblTotalHarga.Text = "jumlah harga";
            // 
            // btnHitungHarga
            // 
            this.btnHitungHarga.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHitungHarga.BackColor = System.Drawing.Color.Transparent;
            this.btnHitungHarga.BorderRadius = 20;
            this.btnHitungHarga.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnHitungHarga.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnHitungHarga.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnHitungHarga.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnHitungHarga.FillColor = System.Drawing.Color.White;
            this.btnHitungHarga.Font = new System.Drawing.Font("Segoe UI", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHitungHarga.ForeColor = System.Drawing.Color.DimGray;
            this.btnHitungHarga.Location = new System.Drawing.Point(53, 399);
            this.btnHitungHarga.Name = "btnHitungHarga";
            this.btnHitungHarga.Size = new System.Drawing.Size(197, 45);
            this.btnHitungHarga.TabIndex = 11;
            this.btnHitungHarga.Text = "simpan";
            this.btnHitungHarga.Click += new System.EventHandler(this.btnHitungHarga_Click_1);
            // 
            // btnSimpanBooking
            // 
            this.btnSimpanBooking.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSimpanBooking.BackColor = System.Drawing.Color.Transparent;
            this.btnSimpanBooking.BorderRadius = 20;
            this.btnSimpanBooking.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSimpanBooking.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSimpanBooking.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSimpanBooking.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSimpanBooking.FillColor = System.Drawing.Color.White;
            this.btnSimpanBooking.Font = new System.Drawing.Font("Segoe UI", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSimpanBooking.ForeColor = System.Drawing.Color.DimGray;
            this.btnSimpanBooking.Location = new System.Drawing.Point(53, 450);
            this.btnSimpanBooking.Name = "btnSimpanBooking";
            this.btnSimpanBooking.Size = new System.Drawing.Size(197, 45);
            this.btnSimpanBooking.TabIndex = 12;
            this.btnSimpanBooking.Text = "simpan booking";
            this.btnSimpanBooking.Click += new System.EventHandler(this.btnSimpanBooking_Click_1);
            // 
            // UC_KasirBooking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.Controls.Add(this.dgvBookingPreview);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.panelTopbarKasir);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UC_KasirBooking";
            this.Size = new System.Drawing.Size(1147, 658);
            this.panelTopbarKasir.ResumeLayout(false);
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookingPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDurasi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel panelTopbarKasir;
        private Guna.UI2.WinForms.Guna2Button btnCari;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2GradientPanel panelInput;
        private Guna.UI2.WinForms.Guna2DataGridView dgvBookingPreview;
        private Guna.UI2.WinForms.Guna2ComboBox cmbMobilBooking;
        private Guna.UI2.WinForms.Guna2TextBox txtNamaPelanggan;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpTanggalSewa;
        private Guna.UI2.WinForms.Guna2TextBox txtEmailPelanggan;
        private Guna.UI2.WinForms.Guna2Button btnHitungHarga;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalHarga;
        private Guna.UI2.WinForms.Guna2NumericUpDown numDurasi;
        private Guna.UI2.WinForms.Guna2Button btnSimpanBooking;
    }
}
