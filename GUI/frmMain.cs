using System;
using System.Windows.Forms;
using QuanLyKTX.DTO;

namespace QuanLyKTX.GUI
{
    public partial class frmMain : Form
    {
        private readonly TaiKhoanDTO _account;
        private readonly frmLogin _loginForm;
        private bool _isLoggingOut = false;

        public frmMain(TaiKhoanDTO account, frmLogin loginForm)
        {
            _account = account;
            _loginForm = loginForm;
            InitializeComponent();

            lblUserInfo.Text = $"Xin chào: {_account.HoTen} ({_account.VaiTro})";
            btnTaiKhoan.Enabled = _account.IsAdmin;
            if (!_account.IsAdmin)
                btnTaiKhoan.Text = "Quản lý Tài khoản (Chỉ Admin)";
        }

        private void btnDienNuoc_Click(object sender, EventArgs e)
        {
            using var frm = new frmDienNuoc();
            frm.ShowDialog(this);
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            using var frm = new frmHoaDon();
            frm.ShowDialog(this);
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            using var frm = new frmTaiKhoan(_account);
            frm.ShowDialog(this);
        }

        private void btnAnPlaceholder_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng này thuộc Module của thành viên Nguyễn Xuân An.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _isLoggingOut = true;
            _loginForm.Show();
            this.Close();
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_isLoggingOut)
                Application.Exit();
        }
    }
}
