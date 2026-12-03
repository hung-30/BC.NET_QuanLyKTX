using System;
using System.Windows.Forms;
using QuanLyKTX.BUS;
using QuanLyKTX.DTO;

namespace QuanLyKTX.GUI
{
    public partial class frmLogin : Form
    {
        private readonly TaiKhoanBUS _bus = new TaiKhoanBUS();
        private int _failedAttempts = 0;
        private int _lockSeconds = 0;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPass.Checked ? '\0' : '●';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return;
            }

            try
            {
                TaiKhoanDTO account = _bus.Login(username, password);
                if (account != null)
                {
                    _failedAttempts = 0;
                    lblError.Text = "";
                    txtPassword.Clear();

                    var mainForm = new frmMain(account, this);
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    _failedAttempts++;
                    lblError.Text = $"Sai tên đăng nhập hoặc mật khẩu! (Lần {_failedAttempts}/3)";
                    if (_failedAttempts >= 3)
                    {
                        btnLogin.Enabled = false;
                        _lockSeconds = 30;
                        lblError.Text = $"Nhập sai 3 lần. Vui lòng đợi {_lockSeconds} giây...";
                        timerLock.Start();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL:\n" + ex.Message,
                    "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timerLock_Tick(object sender, EventArgs e)
        {
            _lockSeconds--;
            if (_lockSeconds <= 0)
            {
                timerLock.Stop();
                _failedAttempts = 0;
                btnLogin.Enabled = true;
                lblError.Text = "";
            }
            else
            {
                lblError.Text = $"Nhập sai 3 lần. Vui lòng đợi {_lockSeconds} giây...";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
