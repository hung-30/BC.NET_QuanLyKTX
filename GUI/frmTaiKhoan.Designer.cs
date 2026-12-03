using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKTX.GUI
{
    partial class frmTaiKhoan
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpInfo;
        private Label lblTenDN, lblMatKhau, lblHoTen, lblEmail, lblVaiTro;
        private TextBox txtTenDN, txtMatKhau, txtHoTen, txtEmail;
        private ComboBox cboVaiTro;
        private CheckBox chkTrangThai;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private DataGridView dgvTaiKhoan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpInfo = new GroupBox();
            lblTenDN = new Label();
            txtTenDN = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblVaiTro = new Label();
            cboVaiTro = new ComboBox();
            chkTrangThai = new CheckBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvTaiKhoan = new DataGridView();
            grpInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).BeginInit();
            SuspendLayout();
            // 
            // grpInfo
            // 
            grpInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpInfo.Controls.Add(lblTenDN);
            grpInfo.Controls.Add(txtTenDN);
            grpInfo.Controls.Add(lblMatKhau);
            grpInfo.Controls.Add(txtMatKhau);
            grpInfo.Controls.Add(lblHoTen);
            grpInfo.Controls.Add(txtHoTen);
            grpInfo.Controls.Add(lblEmail);
            grpInfo.Controls.Add(txtEmail);
            grpInfo.Controls.Add(lblVaiTro);
            grpInfo.Controls.Add(cboVaiTro);
            grpInfo.Controls.Add(chkTrangThai);
            grpInfo.Controls.Add(btnThem);
            grpInfo.Controls.Add(btnSua);
            grpInfo.Controls.Add(btnXoa);
            grpInfo.Controls.Add(btnLamMoi);
            grpInfo.Font = new Font("Segoe UI", 9.5F);
            grpInfo.Location = new Point(14, 16);
            grpInfo.Margin = new Padding(3, 4, 3, 4);
            grpInfo.Name = "grpInfo";
            grpInfo.Padding = new Padding(3, 4, 3, 4);
            grpInfo.Size = new Size(349, 540);
            grpInfo.TabIndex = 0;
            grpInfo.TabStop = false;
            grpInfo.Text = "Thông tin tài khoản";
            // 
            // lblTenDN
            // 
            lblTenDN.AutoSize = true;
            lblTenDN.Location = new Point(18, 40);
            lblTenDN.Name = "lblTenDN";
            lblTenDN.Size = new Size(114, 21);
            lblTenDN.TabIndex = 0;
            lblTenDN.Text = "Tên đăng nhập:";
            // 
            // txtTenDN
            // 
            txtTenDN.Location = new Point(18, 71);
            txtTenDN.Margin = new Padding(3, 4, 3, 4);
            txtTenDN.Name = "txtTenDN";
            txtTenDN.Size = new Size(308, 29);
            txtTenDN.TabIndex = 1;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(18, 120);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(255, 21);
            lblMatKhau.TabIndex = 2;
            lblMatKhau.Text = "Mật khẩu (để trống nếu không đổi):";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(18, 151);
            txtMatKhau.Margin = new Padding(3, 4, 3, 4);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '●';
            txtMatKhau.Size = new Size(308, 29);
            txtMatKhau.TabIndex = 3;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(18, 200);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(79, 21);
            lblHoTen.TabIndex = 4;
            lblHoTen.Text = "Họ và tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(18, 231);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(308, 29);
            txtHoTen.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(18, 280);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 21);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(18, 311);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(308, 29);
            txtEmail.TabIndex = 7;
            // 
            // lblVaiTro
            // 
            lblVaiTro.AutoSize = true;
            lblVaiTro.Location = new Point(18, 360);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Size = new Size(58, 21);
            lblVaiTro.TabIndex = 8;
            lblVaiTro.Text = "Vai trò:";
            // 
            // cboVaiTro
            // 
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Items.AddRange(new object[] { "Admin", "NhanVien" });
            cboVaiTro.Location = new Point(18, 391);
            cboVaiTro.Margin = new Padding(3, 4, 3, 4);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(159, 29);
            cboVaiTro.TabIndex = 9;
            // 
            // chkTrangThai
            // 
            chkTrangThai.AutoSize = true;
            chkTrangThai.Checked = true;
            chkTrangThai.CheckState = CheckState.Checked;
            chkTrangThai.Location = new Point(197, 396);
            chkTrangThai.Margin = new Padding(3, 4, 3, 4);
            chkTrangThai.Name = "chkTrangThai";
            chkTrangThai.Size = new Size(105, 25);
            chkTrangThai.TabIndex = 10;
            chkTrangThai.Text = "Hoạt động";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(37, 99, 235);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(18, 459);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(71, 48);
            btnThem.TabIndex = 11;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(245, 158, 11);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(97, 459);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(71, 48);
            btnSua.TabIndex = 12;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(176, 459);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(71, 48);
            btnXoa.TabIndex = 13;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(255, 459);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(72, 48);
            btnLamMoi.TabIndex = 14;
            btnLamMoi.Text = "Mới";
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvTaiKhoan
            // 
            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.ColumnHeadersHeight = 29;
            dgvTaiKhoan.Location = new Point(377, 24);
            dgvTaiKhoan.Margin = new Padding(3, 4, 3, 4);
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.ReadOnly = true;
            dgvTaiKhoan.RowHeadersWidth = 51;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.Size = new Size(617, 532);
            dgvTaiKhoan.TabIndex = 1;
            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;
            // 
            // frmTaiKhoan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1010, 576);
            Controls.Add(grpInfo);
            Controls.Add(dgvTaiKhoan);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "frmTaiKhoan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Tài khoản Cán bộ Nhân viên";
            Load += frmTaiKhoan_Load;
            grpInfo.ResumeLayout(false);
            grpInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).EndInit();
            ResumeLayout(false);
        }
    }
}
