using System;
using System.Windows.Forms;
using QuanLyKTX.BUS;
using QuanLyKTX.DTO;

namespace QuanLyKTX.GUI
{
    public partial class frmTaiKhoan : Form
    {
        private readonly TaiKhoanBUS _bus = new TaiKhoanBUS();
        private readonly TaiKhoanDTO _currentUser;
        private int _selectedMaTK = 0;

        public frmTaiKhoan(TaiKhoanDTO currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            cboVaiTro.SelectedIndex = 1;
            LoadData();
        }

        private void LoadData()
        {
            dgvTaiKhoan.DataSource = _bus.GetAll();
            if (dgvTaiKhoan.Columns["MaTK"] != null) dgvTaiKhoan.Columns["MaTK"].HeaderText = "Mã TK";
            if (dgvTaiKhoan.Columns["TenDangNhap"] != null) dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            if (dgvTaiKhoan.Columns["VaiTro"] != null) dgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai trò";
            if (dgvTaiKhoan.Columns["HoTen"] != null) dgvTaiKhoan.Columns["HoTen"].HeaderText = "Họ tên";
            if (dgvTaiKhoan.Columns["TrangThai"] != null) dgvTaiKhoan.Columns["TrangThai"].HeaderText = "Hoạt động";
        }

        private void ResetForm()
        {
            _selectedMaTK = 0;
            txtTenDN.Clear();
            txtTenDN.Enabled = true;
            txtMatKhau.Clear();
            txtHoTen.Clear();
            txtEmail.Clear();
            cboVaiTro.SelectedIndex = 1;
            chkTrangThai.Checked = true;
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvTaiKhoan.Rows[e.RowIndex];
            _selectedMaTK = Convert.ToInt32(row.Cells["MaTK"].Value);
            txtTenDN.Text = row.Cells["TenDangNhap"].Value?.ToString();
            txtTenDN.Enabled = false;
            txtMatKhau.Clear();
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            cboVaiTro.SelectedItem = row.Cells["VaiTro"].Value?.ToString();
            chkTrangThai.Checked = Convert.ToBoolean(row.Cells["TrangThai"].Value);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var tk = new TaiKhoanDTO
            {
                TenDangNhap = txtTenDN.Text.Trim(),
                VaiTro = cboVaiTro.SelectedItem?.ToString() ?? "NhanVien",
                HoTen = txtHoTen.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                TrangThai = chkTrangThai.Checked
            };
            var res = _bus.ThemTaiKhoan(tk, txtMatKhau.Text);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) { LoadData(); ResetForm(); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedMaTK == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa.");
                return;
            }
            var tk = new TaiKhoanDTO
            {
                MaTK = _selectedMaTK,
                VaiTro = cboVaiTro.SelectedItem?.ToString() ?? "NhanVien",
                HoTen = txtHoTen.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                TrangThai = chkTrangThai.Checked
            };
            var res = _bus.SuaTaiKhoan(tk, txtMatKhau.Text);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) { LoadData(); ResetForm(); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedMaTK == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            var res = _bus.XoaTaiKhoan(_selectedMaTK, _currentUser.MaTK);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) { LoadData(); ResetForm(); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => ResetForm();
    }
}
