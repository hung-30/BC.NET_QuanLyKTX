namespace QuanLyKTX.GUI
{
    partial class frmQuanLyPhong
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.txtMaPhong = new System.Windows.Forms.TextBox();
            this.txtTenPhong = new System.Windows.Forms.TextBox();
            this.cboToaNha = new System.Windows.Forms.ComboBox();
            this.cboLoaiPhong = new System.Windows.Forms.ComboBox();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvPhong = new System.Windows.Forms.DataGridView();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.lbl5 = new System.Windows.Forms.Label();

            this.grpInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhong)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Height = 50;
            this.lblTitle.Text = "   QUẢN LÝ DANH MỤC TÒA NHÀ & PHÒNG Ở";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.grpInfo.Location = new System.Drawing.Point(15, 65);
            this.grpInfo.Size = new System.Drawing.Size(310, 440);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpInfo.Text = "Thông tin chi tiết phòng";

            this.lbl1.Text = "Mã phòng:"; this.lbl1.Location = new System.Drawing.Point(15, 35); this.lbl1.AutoSize = true;
            this.txtMaPhong.Location = new System.Drawing.Point(15, 60); this.txtMaPhong.Size = new System.Drawing.Size(275, 27);

            this.lbl2.Text = "Tên phòng:"; this.lbl2.Location = new System.Drawing.Point(15, 95); this.lbl2.AutoSize = true;
            this.txtTenPhong.Location = new System.Drawing.Point(15, 120); this.txtTenPhong.Size = new System.Drawing.Size(275, 27);

            this.lbl3.Text = "Tòa nhà:"; this.lbl3.Location = new System.Drawing.Point(15, 155); this.lbl3.AutoSize = true;
            this.cboToaNha.Location = new System.Drawing.Point(15, 180); this.cboToaNha.Size = new System.Drawing.Size(275, 27);
            this.cboToaNha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lbl4.Text = "Loại phòng:"; this.lbl4.Location = new System.Drawing.Point(15, 215); this.lbl4.AutoSize = true;
            this.cboLoaiPhong.Location = new System.Drawing.Point(15, 240); this.cboLoaiPhong.Size = new System.Drawing.Size(275, 27);
            this.cboLoaiPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lbl5.Text = "Trạng thái:"; this.lbl5.Location = new System.Drawing.Point(15, 275); this.lbl5.AutoSize = true;
            this.cboTrangThai.Location = new System.Drawing.Point(15, 300); this.cboTrangThai.Size = new System.Drawing.Size(275, 27);
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Items.AddRange(new object[] { "Còn chỗ", "Đầy", "Đang sửa chữa" });

            this.btnThem.Text = "Thêm"; this.btnThem.Location = new System.Drawing.Point(15, 345); this.btnThem.Size = new System.Drawing.Size(130, 36);
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(16, 185, 129); this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.Text = "Cập nhật"; this.btnSua.Location = new System.Drawing.Point(160, 345); this.btnSua.Size = new System.Drawing.Size(130, 36);
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(37, 99, 235); this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Text = "Xóa"; this.btnXoa.Location = new System.Drawing.Point(15, 390); this.btnXoa.Size = new System.Drawing.Size(130, 36);
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 38, 38); this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Text = "Làm mới"; this.btnLamMoi.Location = new System.Drawing.Point(160, 390); this.btnLamMoi.Size = new System.Drawing.Size(130, 36);
            this.btnLamMoi.BackColor = System.Drawing.Color.Gray; this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.grpInfo.Controls.AddRange(new System.Windows.Forms.Control[] {
                lbl1, txtMaPhong, lbl2, txtTenPhong, lbl3, cboToaNha, lbl4, cboLoaiPhong, lbl5, cboTrangThai,
                btnThem, btnSua, btnXoa, btnLamMoi
            });

            this.dgvPhong.Location = new System.Drawing.Point(340, 72);
            this.dgvPhong.Size = new System.Drawing.Size(630, 433);
            this.dgvPhong.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvPhong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhong.ReadOnly = true;
            this.dgvPhong.AllowUserToAddRows = false;
            this.dgvPhong.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhong_CellClick);

            this.ClientSize = new System.Drawing.Size(985, 525);
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.Add(this.dgvPhong);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.lblTitle);
            this.Text = "Quản lý Phòng";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmQuanLyPhong_Load);

            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhong)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle, lbl1, lbl2, lbl3, lbl4, lbl5;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.TextBox txtMaPhong, txtTenPhong;
        private System.Windows.Forms.ComboBox cboToaNha, cboLoaiPhong, cboTrangThai;
        private System.Windows.Forms.Button btnThem, btnSua, btnXoa, btnLamMoi;
        private System.Windows.Forms.DataGridView dgvPhong;
    }
}
