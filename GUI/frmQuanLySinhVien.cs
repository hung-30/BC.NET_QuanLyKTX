using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyKTX.BUS;
using QuanLyKTX.DTO;

namespace QuanLyKTX.GUI
{
    public partial class frmQuanLySinhVien : Form
    {
        private LuuTruBUS bus = new LuuTruBUS();

        public frmQuanLySinhVien()
        {
            InitializeComponent();
        }

        private void frmQuanLySinhVien_Load(object sender, EventArgs e)
        {
            cboGioiTinh.SelectedIndex = 0;
            dgvSinhVien.DataSource = bus.GetDanhSachSinhVien();
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvSinhVien.ColumnHeadersHeight = 35;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            dgvSinhVien.DataSource = bus.TimKiemSinhVien(txtTimKiem.Text.Trim());
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow r = dgvSinhVien.Rows[e.RowIndex];
                txtMaSV.Text = r.Cells["MaSV"].Value.ToString();
                txtMaSV.Enabled = false;
                txtHoTen.Text = r.Cells["HoTen"].Value.ToString();
                dtpNgaySinh.Value = Convert.ToDateTime(r.Cells["NgaySinh"].Value);
                cboGioiTinh.Text = r.Cells["GioiTinh"].Value.ToString();
                txtCCCD.Text = r.Cells["CCCD"].Value.ToString();
                txtSDT.Text = r.Cells["SDT"].Value.ToString();
                txtQueQuan.Text = r.Cells["QueQuan"].Value.ToString();
                txtLop.Text = r.Cells["Lop"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            SinhVienDTO sv = new SinhVienDTO
            {
                MaSV = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = cboGioiTinh.Text,
                CCCD = txtCCCD.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                QueQuan = txtQueQuan.Text.Trim(),
                Lop = txtLop.Text.Trim()
            };

            string res = bus.ThemSinhVien(sv);
            if (res == "OK")
            {
                MessageBox.Show("Thêm hồ sơ sinh viên thành công!", "Thông báo");
                dgvSinhVien.DataSource = bus.GetDanhSachSinhVien();
                btnLamMoi.PerformClick();
            }
            else MessageBox.Show(res, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SinhVienDTO sv = new SinhVienDTO
            {
                MaSV = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = cboGioiTinh.Text,
                CCCD = txtCCCD.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                QueQuan = txtQueQuan.Text.Trim(),
                Lop = txtLop.Text.Trim()
            };

            string res = bus.SuaSinhVien(sv);
            if (res == "OK")
            {
                MessageBox.Show("Cập nhật hồ sơ thành công!", "Thông báo");
                dgvSinhVien.DataSource = bus.GetDanhSachSinhVien();
            }
            else MessageBox.Show(res, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null) return;
            string maSV = txtMaSV.Text.Trim();
            string trangThai = dgvSinhVien.CurrentRow.Cells["TrangThaiO"].Value.ToString();

            if (MessageBox.Show($"Xóa hồ sơ sinh viên {maSV}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = bus.XoaSinhVien(maSV, trangThai);
                if (res == "OK")
                {
                    MessageBox.Show("Đã xóa sinh viên!");
                    dgvSinhVien.DataSource = bus.GetDanhSachSinhVien();
                    btnLamMoi.PerformClick();
                }
                else MessageBox.Show(res, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSV.Clear();
            txtMaSV.Enabled = true;
            txtHoTen.Clear();
            txtCCCD.Clear();
            txtSDT.Clear();
            txtQueQuan.Clear();
            txtLop.Clear();
        }
    }
}
