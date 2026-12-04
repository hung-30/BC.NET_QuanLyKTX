using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyKTX.BUS;
using QuanLyKTX.DTO;

namespace QuanLyKTX.GUI
{
    public partial class frmQuanLyPhong : Form
    {
        private LuuTruBUS bus = new LuuTruBUS();
        private DataTable dtLoaiPhong;

        public frmQuanLyPhong()
        {
            InitializeComponent();
        }

        private void frmQuanLyPhong_Load(object sender, EventArgs e)
        {
            dgvPhong.EnableHeadersVisualStyles = false;
            dgvPhong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgvPhong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvPhong.ColumnHeadersHeight = 35;
            dgvPhong.RowTemplate.Height = 30;

            cboToaNha.DataSource = bus.GetToaNha();
            cboToaNha.DisplayMember = "TenToa";
            cboToaNha.ValueMember = "MaToa";

            dtLoaiPhong = bus.GetLoaiPhong();
            cboLoaiPhong.DataSource = dtLoaiPhong;
            cboLoaiPhong.DisplayMember = "TenLoai";
            cboLoaiPhong.ValueMember = "MaLoai";

            cboTrangThai.SelectedIndex = 0;
            LoadDanhSachPhong();
        }

        private void LoadDanhSachPhong()
        {
            dgvPhong.DataSource = bus.GetDanhSachPhong();
            if (dgvPhong.Columns.Contains("MaToa")) dgvPhong.Columns["MaToa"].Visible = false;
            if (dgvPhong.Columns.Contains("MaLoai")) dgvPhong.Columns["MaLoai"].Visible = false;
            if (dgvPhong.Columns.Contains("GiaPhong"))
                dgvPhong.Columns["GiaPhong"].DefaultCellStyle.Format = "N0";
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhong.Rows[e.RowIndex];
                txtMaPhong.Text = row.Cells["MaPhong"].Value.ToString();
                txtMaPhong.Enabled = false;
                txtTenPhong.Text = row.Cells["TenPhong"].Value.ToString();
                cboToaNha.SelectedValue = row.Cells["MaToa"].Value.ToString();
                cboLoaiPhong.SelectedValue = row.Cells["MaLoai"].Value.ToString();
                cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            DataRowView selectedLoai = (DataRowView)cboLoaiPhong.SelectedItem;
            int sucChua = Convert.ToInt32(selectedLoai["SucChua"]);
            decimal giaPhong = Convert.ToDecimal(selectedLoai["GiaPhong"]);

            PhongDTO p = new PhongDTO
            {
                MaPhong = txtMaPhong.Text.Trim(),
                TenPhong = txtTenPhong.Text.Trim(),
                MaToa = cboToaNha.SelectedValue.ToString(),
                MaLoai = cboLoaiPhong.SelectedValue.ToString()
            };

            string res = bus.ThemPhong(p, sucChua, giaPhong);
            if (res == "OK")
            {
                MessageBox.Show("Thêm phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhong();
                btnLamMoi.PerformClick();
            }
            else MessageBox.Show(res, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DataRowView selectedLoai = (DataRowView)cboLoaiPhong.SelectedItem;
            int sucChua = Convert.ToInt32(selectedLoai["SucChua"]);
            decimal giaPhong = Convert.ToDecimal(selectedLoai["GiaPhong"]);

            PhongDTO p = new PhongDTO
            {
                MaPhong = txtMaPhong.Text.Trim(),
                TenPhong = txtTenPhong.Text.Trim(),
                MaToa = cboToaNha.SelectedValue.ToString(),
                MaLoai = cboLoaiPhong.SelectedValue.ToString(),
                SucChua = sucChua,
                GiaPhong = giaPhong,
                TrangThai = cboTrangThai.Text
            };

            string res = bus.SuaPhong(p);
            if (res == "OK")
            {
                MessageBox.Show("Cập nhật phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhong();
            }
            else MessageBox.Show(res, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhong.CurrentRow == null) return;
            string maPhong = txtMaPhong.Text.Trim();
            int trong = Convert.ToInt32(dgvPhong.CurrentRow.Cells["SoGiuongTrong"].Value);
            int sucChua = Convert.ToInt32(dgvPhong.CurrentRow.Cells["SucChua"].Value);

            if (MessageBox.Show($"Bạn chắc chắn muốn xóa phòng {maPhong}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string res = bus.XoaPhong(maPhong, trong, sucChua);
                if (res == "OK")
                {
                    MessageBox.Show("Đã xóa phòng!", "Thông báo");
                    LoadDanhSachPhong();
                    btnLamMoi.PerformClick();
                }
                else MessageBox.Show(res, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaPhong.Clear();
            txtMaPhong.Enabled = true;
            txtTenPhong.Clear();
            cboTrangThai.SelectedIndex = 0;
            txtMaPhong.Focus();
        }
    }
}
