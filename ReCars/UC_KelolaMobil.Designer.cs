namespace ReCars
{
    partial class UC_KelolaMobil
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
            this.btnTambah = new Guna.UI2.WinForms.Guna2Button();
            this.btnEdit = new Guna.UI2.WinForms.Guna2Button();
            this.btnCariMobil = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearchMobil = new Guna.UI2.WinForms.Guna2TextBox();
            this.dgvMobil = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGambar = new System.Windows.Forms.DataGridViewImageColumn();
            this.colNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHarga = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnHapus = new Guna.UI2.WinForms.Guna2Button();
            this.panelTopbarKasir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMobil)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTopbarKasir
            // 
            this.panelTopbarKasir.Controls.Add(this.btnHapus);
            this.panelTopbarKasir.Controls.Add(this.btnTambah);
            this.panelTopbarKasir.Controls.Add(this.btnEdit);
            this.panelTopbarKasir.Controls.Add(this.btnCariMobil);
            this.panelTopbarKasir.Controls.Add(this.txtSearchMobil);
            this.panelTopbarKasir.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopbarKasir.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.panelTopbarKasir.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.panelTopbarKasir.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.panelTopbarKasir.Location = new System.Drawing.Point(0, 0);
            this.panelTopbarKasir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelTopbarKasir.Name = "panelTopbarKasir";
            this.panelTopbarKasir.Size = new System.Drawing.Size(1152, 85);
            this.panelTopbarKasir.TabIndex = 6;
            this.panelTopbarKasir.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTopbarKasir_Paint);
            // 
            // btnTambah
            // 
            this.btnTambah.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTambah.BackColor = System.Drawing.Color.Transparent;
            this.btnTambah.BorderRadius = 20;
            this.btnTambah.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTambah.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTambah.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTambah.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTambah.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnTambah.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTambah.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnTambah.Location = new System.Drawing.Point(842, 20);
            this.btnTambah.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTambah.Name = "btnTambah";
            this.btnTambah.ShadowDecoration.BorderRadius = 25;
            this.btnTambah.ShadowDecoration.Enabled = true;
            this.btnTambah.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.btnTambah.Size = new System.Drawing.Size(132, 50);
            this.btnTambah.TabIndex = 8;
            this.btnTambah.Text = "Tambah";
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEdit.BackColor = System.Drawing.Color.Transparent;
            this.btnEdit.BorderRadius = 20;
            this.btnEdit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEdit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEdit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEdit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEdit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnEdit.Location = new System.Drawing.Point(993, 20);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.ShadowDecoration.BorderRadius = 25;
            this.btnEdit.ShadowDecoration.Enabled = true;
            this.btnEdit.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.btnEdit.Size = new System.Drawing.Size(132, 50);
            this.btnEdit.TabIndex = 7;
            this.btnEdit.Text = "Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCariMobil
            // 
            this.btnCariMobil.BackColor = System.Drawing.Color.Transparent;
            this.btnCariMobil.BorderRadius = 20;
            this.btnCariMobil.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCariMobil.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCariMobil.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCariMobil.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCariMobil.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnCariMobil.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCariMobil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCariMobil.Location = new System.Drawing.Point(467, 20);
            this.btnCariMobil.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCariMobil.Name = "btnCariMobil";
            this.btnCariMobil.ShadowDecoration.BorderRadius = 25;
            this.btnCariMobil.ShadowDecoration.Enabled = true;
            this.btnCariMobil.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.btnCariMobil.Size = new System.Drawing.Size(156, 50);
            this.btnCariMobil.TabIndex = 6;
            this.btnCariMobil.Text = "filter";
            this.btnCariMobil.Click += new System.EventHandler(this.btnCariMobil_Click);
            // 
            // txtSearchMobil
            // 
            this.txtSearchMobil.BackColor = System.Drawing.Color.Transparent;
            this.txtSearchMobil.BorderRadius = 20;
            this.txtSearchMobil.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchMobil.DefaultText = "search";
            this.txtSearchMobil.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchMobil.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchMobil.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchMobil.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchMobil.FillColor = System.Drawing.Color.Silver;
            this.txtSearchMobil.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchMobil.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchMobil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSearchMobil.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchMobil.Location = new System.Drawing.Point(31, 20);
            this.txtSearchMobil.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSearchMobil.Name = "txtSearchMobil";
            this.txtSearchMobil.PlaceholderText = "";
            this.txtSearchMobil.SelectedText = "";
            this.txtSearchMobil.ShadowDecoration.BorderRadius = 25;
            this.txtSearchMobil.ShadowDecoration.Enabled = true;
            this.txtSearchMobil.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.txtSearchMobil.Size = new System.Drawing.Size(429, 50);
            this.txtSearchMobil.TabIndex = 0;
            this.txtSearchMobil.TextChanged += new System.EventHandler(this.txtSearchMobil_TextChanged);
            // 
            // dgvMobil
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvMobil.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMobil.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvMobil.ColumnHeadersHeight = 4;
            this.dgvMobil.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvMobil.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colGambar,
            this.colNama,
            this.colTipe,
            this.colPlat,
            this.colHarga,
            this.colStatus});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMobil.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvMobil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMobil.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvMobil.Location = new System.Drawing.Point(0, 85);
            this.dgvMobil.Name = "dgvMobil";
            this.dgvMobil.RowHeadersVisible = false;
            this.dgvMobil.RowHeadersWidth = 51;
            this.dgvMobil.RowTemplate.Height = 24;
            this.dgvMobil.Size = new System.Drawing.Size(1152, 655);
            this.dgvMobil.TabIndex = 7;
            this.dgvMobil.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvMobil.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvMobil.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvMobil.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvMobil.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvMobil.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvMobil.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvMobil.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvMobil.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvMobil.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMobil.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvMobil.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvMobil.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvMobil.ThemeStyle.ReadOnly = false;
            this.dgvMobil.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvMobil.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvMobil.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMobil.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvMobil.ThemeStyle.RowsStyle.Height = 24;
            this.dgvMobil.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvMobil.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvMobil.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMobil_CellContentClick);
            // 
            // colId
            // 
            this.colId.HeaderText = "ID";
            this.colId.MinimumWidth = 6;
            this.colId.Name = "colId";
            // 
            // colGambar
            // 
            this.colGambar.HeaderText = "Image";
            this.colGambar.MinimumWidth = 6;
            this.colGambar.Name = "colGambar";
            // 
            // colNama
            // 
            this.colNama.HeaderText = "Nama Mobil";
            this.colNama.MinimumWidth = 6;
            this.colNama.Name = "colNama";
            // 
            // colTipe
            // 
            this.colTipe.HeaderText = "Tipe Mobil";
            this.colTipe.MinimumWidth = 6;
            this.colTipe.Name = "colTipe";
            // 
            // colPlat
            // 
            this.colPlat.HeaderText = "No.Plat";
            this.colPlat.MinimumWidth = 6;
            this.colPlat.Name = "colPlat";
            // 
            // colHarga
            // 
            this.colHarga.HeaderText = "Harga Sewa";
            this.colHarga.MinimumWidth = 6;
            this.colHarga.Name = "colHarga";
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            // 
            // btnHapus
            // 
            this.btnHapus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHapus.BackColor = System.Drawing.Color.Transparent;
            this.btnHapus.BorderRadius = 20;
            this.btnHapus.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnHapus.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnHapus.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnHapus.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnHapus.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnHapus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHapus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnHapus.Location = new System.Drawing.Point(690, 20);
            this.btnHapus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.ShadowDecoration.BorderRadius = 25;
            this.btnHapus.ShadowDecoration.Enabled = true;
            this.btnHapus.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.btnHapus.Size = new System.Drawing.Size(132, 50);
            this.btnHapus.TabIndex = 9;
            this.btnHapus.Text = " Hapus";
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // UC_KelolaMobil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.Controls.Add(this.dgvMobil);
            this.Controls.Add(this.panelTopbarKasir);
            this.Name = "UC_KelolaMobil";
            this.Size = new System.Drawing.Size(1152, 740);
            this.panelTopbarKasir.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMobil)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel panelTopbarKasir;
        private Guna.UI2.WinForms.Guna2Button btnCariMobil;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchMobil;
        private Guna.UI2.WinForms.Guna2DataGridView dgvMobil;
        private Guna.UI2.WinForms.Guna2Button btnTambah;
        private Guna.UI2.WinForms.Guna2Button btnEdit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewImageColumn colGambar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNama;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHarga;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private Guna.UI2.WinForms.Guna2Button btnHapus;
    }
}
