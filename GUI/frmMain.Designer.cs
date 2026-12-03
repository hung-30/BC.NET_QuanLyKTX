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
            grpHung = new GroupBox();
            btnToaNhaPhong = new Button();
            btnSinhVien = new Button();
            btnXepPhong = new Button();
            btnTaiKhoan = new Button();
            btnDienNuoc = new Button();
            btnHoaDon = new Button();
            pnlHeader.SuspendLayout();
            grpAn.SuspendLayout();
            grpHung.SuspendLayout();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(30, 64, 175);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(760, 74);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 12);
            lblTitle.Text = "HỆ THỐNG QUẢN LÝ KÝ TÚC XÁ";

            lblUserInfo.AutoSize = true;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F);
            lblUserInfo.ForeColor = Color.FromArgb(219, 234, 254);
            lblUserInfo.Location = new Point(22, 42);
            lblUserInfo.Text = "Xin chào...";

            btnLogout.BackColor = Color.FromArgb(220, 38, 38);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(628, 20);
            btnLogout.Size = new Size(110, 34);
            btnLogout.Text = "Đăng xuất";
            btnLogout.Click += btnLogout_Click;

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblUserInfo, btnLogout });

            // grpAn
            grpAn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpAn.Location = new Point(24, 96);
            grpAn.Size = new Size(345, 270);
            grpAn.Text = "Module Lưu trú (Nguyễn Xuân An)";

            btnToaNhaPhong.Font = new Font("Segoe UI", 10F);
            btnToaNhaPhong.Location = new Point(24, 42);
            btnToaNhaPhong.Size = new Size(295, 52);
            btnToaNhaPhong.Text = "Quản lý Tòa nhà & Phòng";
            btnToaNhaPhong.Click += btnAnPlaceholder_Click;

            btnSinhVien.Font = new Font("Segoe UI", 10F);
            btnSinhVien.Location = new Point(24, 112);
            btnSinhVien.Size = new Size(295, 52);
            btnSinhVien.Text = "Quản lý Hồ sơ Sinh viên";
            btnSinhVien.Click += btnAnPlaceholder_Click;

            btnXepPhong.Font = new Font("Segoe UI", 10F);
            btnXepPhong.Location = new Point(24, 182);
            btnXepPhong.Size = new Size(295, 52);
            btnXepPhong.Text = "Nghiệp vụ Xếp / Trả phòng";
            btnXepPhong.Click += btnAnPlaceholder_Click;

            grpAn.Controls.AddRange(new Control[] { btnToaNhaPhong, btnSinhVien, btnXepPhong });

            // grpHung
            grpHung.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpHung.Location = new Point(390, 96);
            grpHung.Size = new Size(345, 270);
            grpHung.Text = "Module Tài chính & Hệ thống (Phạm Hữu Hưng)";

            btnDienNuoc.BackColor = Color.FromArgb(37, 99, 235);
            btnDienNuoc.FlatStyle = FlatStyle.Flat;
            btnDienNuoc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDienNuoc.ForeColor = Color.White;
            btnDienNuoc.Location = new Point(24, 42);
            btnDienNuoc.Size = new Size(295, 52);
            btnDienNuoc.Text = "Quản lý Điện & Nước";
            btnDienNuoc.Click += btnDienNuoc_Click;

            btnHoaDon.BackColor = Color.FromArgb(22, 163, 74);
            btnHoaDon.FlatStyle = FlatStyle.Flat;
            btnHoaDon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHoaDon.ForeColor = Color.White;
            btnHoaDon.Location = new Point(24, 112);
            btnHoaDon.Size = new Size(295, 52);
            btnHoaDon.Text = "Hóa đơn & Thống kê Doanh thu";
            btnHoaDon.Click += btnHoaDon_Click;

            btnTaiKhoan.BackColor = Color.FromArgb(71, 85, 105);
            btnTaiKhoan.FlatStyle = FlatStyle.Flat;
            btnTaiKhoan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTaiKhoan.ForeColor = Color.White;
            btnTaiKhoan.Location = new Point(24, 182);
            btnTaiKhoan.Size = new Size(295, 52);
            btnTaiKhoan.Text = "Quản lý Tài khoản Nhân viên";
            btnTaiKhoan.Click += btnTaiKhoan_Click;

            grpHung.Controls.AddRange(new Control[] { btnDienNuoc, btnHoaDon, btnTaiKhoan });

            ClientSize = new Size(760, 392);
            Controls.Add(grpHung);
            Controls.Add(grpAn);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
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
