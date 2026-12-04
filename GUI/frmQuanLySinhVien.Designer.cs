namespace QuanLyKTX.GUI
{
    partial class frmQuanLySinhVien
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
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.txtCCCD = new System.Windows.Forms.TextBox();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.txtQueQuan = new System.Windows.Forms.TextBox();
            this.txtLop = new System.Windows.Forms.TextBox();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            this.lblSearch = new System.Windows.Forms.Label();

            this.grpInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Height = 50;
            this.lblTitle.Text = "   QUẢN LÝ HỒ SƠ SINH VIÊN NỘI TRÚ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.grpInfo.Location = new System.Drawing.Point(15, 65);
            this.grpInfo.Size = new System.Drawing.Size(330, 510);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpInfo.Text = "Thông tin cá nhân sinh viên";

            AddField("Mã SV:", txtMaSV, 30);
            AddField("Họ và tên:", txtHoTen, 82);

            var l3 = new System.Windows.Forms.Label { Text = "Ngày sinh:", Location = new System.Drawing.Point(15, 134), AutoSize = true };
            this.dtpNgaySinh.Location = new System.Drawing.Point(15, 155); this.dtpNgaySinh.Size = new System.Drawing.Size(165, 25);
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            var l4 = new System.Windows.Forms.Label { Text = "Giới tính:", Location = new System.Drawing.Point(195, 134), AutoSize = true };
            this.cboGioiTinh.Location = new System.Drawing.Point(195, 155); this.cboGioiTinh.Size = new System.Drawing.Size(115, 25);
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });

            this.grpInfo.Controls.AddRange(new System.Windows.Forms.Control[] { l3, dtpNgaySinh, l4, cboGioiTinh });

            AddField("Số CCCD (12 số):", txtCCCD, 186);
            AddField("Số điện thoại:", txtSDT, 238);
            AddField("Quê quán:", txtQueQuan, 290);
            AddField("Lớp hành chính:", txtLop, 342);

            this.btnThem.Text = "Thêm SV"; this.btnThem.Location = new System.Drawing.Point(15, 405); this.btnThem.Size = new System.Drawing.Size(140, 36);
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(16, 185, 129); this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.Text = "Cập nhật"; this.btnSua.Location = new System.Drawing.Point(170, 405); this.btnSua.Size = new System.Drawing.Size(140, 36);
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(37, 99, 235); this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Text = "Xóa SV"; this.btnXoa.Location = new System.Drawing.Point(15, 450); this.btnXoa.Size = new System.Drawing.Size(140, 36);
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 38, 38); this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Text = "Làm mới"; this.btnLamMoi.Location = new System.Drawing.Point(170, 450); this.btnLamMoi.Size = new System.Drawing.Size(140, 36);
            this.btnLamMoi.BackColor = System.Drawing.Color.Gray; this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.grpInfo.Controls.AddRange(new System.Windows.Forms.Control[] { btnThem, btnSua, btnXoa, btnLamMoi });

            this.lblSearch.Text = "Tìm nhanh (Mã SV / Họ tên / CCCD):";
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(360, 72); this.lblSearch.AutoSize = true;

            this.txtTimKiem.Location = new System.Drawing.Point(620, 69); this.txtTimKiem.Size = new System.Drawing.Size(390, 27);
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);

            this.dgvSinhVien.Location = new System.Drawing.Point(360, 105);
            this.dgvSinhVien.Size = new System.Drawing.Size(650, 470);
            this.dgvSinhVien.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSinhVien.ReadOnly = true;
            this.dgvSinhVien.AllowUserToAddRows = false;
            this.dgvSinhVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvSinhVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSinhVien_CellClick);

            this.ClientSize = new System.Drawing.Size(1025, 590);
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { dgvSinhVien, txtTimKiem, lblSearch, grpInfo, lblTitle });
            this.Text = "Quản lý Sinh viên";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmQuanLySinhVien_Load);

            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void AddField(string labelText, System.Windows.Forms.TextBox tb, int top)
        {
            var lbl = new System.Windows.Forms.Label { Text = labelText, Location = new System.Drawing.Point(15, top), AutoSize = true };
            tb.Location = new System.Drawing.Point(15, top + 21);
            tb.Size = new System.Drawing.Size(295, 25);
            this.grpInfo.Controls.Add(lbl);
            this.grpInfo.Controls.Add(tb);
        }

        private System.Windows.Forms.Label lblTitle, lblSearch;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.TextBox txtMaSV, txtHoTen, txtCCCD, txtSDT, txtQueQuan, txtLop, txtTimKiem;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Button btnThem, btnSua, btnXoa, btnLamMoi;
        private System.Windows.Forms.DataGridView dgvSinhVien;
    }
}
