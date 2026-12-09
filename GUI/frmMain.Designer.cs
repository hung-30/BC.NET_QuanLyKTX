using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKTX.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlHeader;
        private Label lblTitle, lblUserInfo;
        private Button btnLogout;
        private GroupBox grpAn, grpHung;
        private Button btnToaNhaPhong, btnSinhVien, btnXepPhong;
        private Button btnTaiKhoan, btnDienNuoc, btnHoaDon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            btnLogout = new Button();
            grpAn = new GroupBox();
            btnToaNhaPhong = new Button();
            btnSinhVien = new Button();
            btnXepPhong = new Button();
            grpHung = new GroupBox();
            btnDienNuoc = new Button();
            btnHoaDon = new Button();
            btnTaiKhoan = new Button();
            pnlHeader.SuspendLayout();
            grpAn.SuspendLayout();
            grpHung.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 64, 175);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(760, 74);
            pnlHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(380, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HỆ THỐNG QUẢN LÝ KÝ TÚC XÁ";
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F);
            lblUserInfo.ForeColor = Color.FromArgb(219, 234, 254);
            lblUserInfo.Location = new Point(22, 42);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(78, 21);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Xin chào...";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(220, 38, 38);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(628, 20);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 34);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // grpAn
            // 
            grpAn.Controls.Add(btnToaNhaPhong);
            grpAn.Controls.Add(btnSinhVien);
            grpAn.Controls.Add(btnXepPhong);
            grpAn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpAn.Location = new Point(24, 96);
            grpAn.Name = "grpAn";
            grpAn.Size = new Size(345, 270);
            grpAn.TabIndex = 1;
            grpAn.TabStop = false;
            grpAn.Text = "Module Lưu trú ";
            // 
            // btnToaNhaPhong
            // 
            btnToaNhaPhong.Font = new Font("Segoe UI", 10F);
            btnToaNhaPhong.Location = new Point(24, 42);
            btnToaNhaPhong.Name = "btnToaNhaPhong";
            btnToaNhaPhong.Size = new Size(295, 52);
            btnToaNhaPhong.TabIndex = 0;
            btnToaNhaPhong.Text = "Quản lý Tòa nhà && Phòng";
            btnToaNhaPhong.Click += btnToaNhaPhong_Click;
            // 
            // btnSinhVien
            // 
            btnSinhVien.Font = new Font("Segoe UI", 10F);
            btnSinhVien.Location = new Point(24, 112);
            btnSinhVien.Name = "btnSinhVien";
            btnSinhVien.Size = new Size(295, 52);
            btnSinhVien.TabIndex = 1;
            btnSinhVien.Text = "Quản lý Hồ sơ Sinh viên";
            btnSinhVien.Click += btnSinhVien_Click;
            // 
            // btnXepPhong
            // 
            btnXepPhong.Font = new Font("Segoe UI", 10F);
            btnXepPhong.Location = new Point(24, 182);
            btnXepPhong.Name = "btnXepPhong";
            btnXepPhong.Size = new Size(295, 52);
            btnXepPhong.TabIndex = 2;
            btnXepPhong.Text = "Nghiệp vụ Xếp / Trả phòng";
            btnXepPhong.Click += btnXepPhong_Click;
            // 
            // grpHung
            // 
            grpHung.Controls.Add(btnDienNuoc);
            grpHung.Controls.Add(btnHoaDon);
            grpHung.Controls.Add(btnTaiKhoan);
            grpHung.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpHung.Location = new Point(390, 96);
            grpHung.Name = "grpHung";
            grpHung.Size = new Size(345, 270);
            grpHung.TabIndex = 0;
            grpHung.TabStop = false;
            grpHung.Text = "Module Tài chính && Hệ thống ";
            // 
            // btnDienNuoc
            // 
            btnDienNuoc.BackColor = Color.FromArgb(37, 99, 235);
            btnDienNuoc.FlatStyle = FlatStyle.Flat;
            btnDienNuoc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDienNuoc.ForeColor = Color.White;
            btnDienNuoc.Location = new Point(24, 42);
            btnDienNuoc.Name = "btnDienNuoc";
            btnDienNuoc.Size = new Size(295, 52);
            btnDienNuoc.TabIndex = 0;
            btnDienNuoc.Text = "Quản lý Điện && Nước";
            btnDienNuoc.UseVisualStyleBackColor = false;
            btnDienNuoc.Click += btnDienNuoc_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackColor = Color.FromArgb(22, 163, 74);
            btnHoaDon.FlatStyle = FlatStyle.Flat;
            btnHoaDon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHoaDon.ForeColor = Color.White;
            btnHoaDon.Location = new Point(24, 112);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(295, 52);
            btnHoaDon.TabIndex = 1;
            btnHoaDon.Text = "Hóa đơn && Thống kê Doanh thu";
            btnHoaDon.UseVisualStyleBackColor = false;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.BackColor = Color.FromArgb(71, 85, 105);
            btnTaiKhoan.FlatStyle = FlatStyle.Flat;
            btnTaiKhoan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTaiKhoan.ForeColor = Color.White;
            btnTaiKhoan.Location = new Point(24, 182);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(295, 52);
            btnTaiKhoan.TabIndex = 2;
            btnTaiKhoan.Text = "Quản lý Tài khoản Nhân viên";
            btnTaiKhoan.UseVisualStyleBackColor = false;
            btnTaiKhoan.Click += btnTaiKhoan_Click;
            // 
            // frmMain
            // 
            ClientSize = new Size(760, 392);
            Controls.Add(grpHung);
            Controls.Add(grpAn);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trang chủ — Quản lý Ký Túc Xá";
            FormClosed += frmMain_FormClosed;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpAn.ResumeLayout(false);
            grpHung.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
