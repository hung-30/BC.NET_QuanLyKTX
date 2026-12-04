using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyKTX.BUS;

namespace QuanLyKTX.GUI
{
    public partial class frmXepPhong : Form
    {
        private LuuTruBUS bus = new LuuTruBUS();
        private string selectedMaPhong = "";
        private int selectedGiuongTrong = 0;

        public frmXepPhong()
        {
            InitializeComponent();
        }

        private void frmXepPhong_Load(object sender, EventArgs e)
        {
            StyleGrid(dgvDanhSachPhong);
            StyleGrid(dgvSinhVienTrongPhong);
            LoadDuLieu();
        }

        private void StyleGrid(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 32;
        }

        private void LoadDuLieu()
        {
            dgvDanhSachPhong.DataSource = bus.GetDanhSachPhong();
            if (dgvDanhSachPhong.Columns.Contains("MaToa")) dgvDanhSachPhong.Columns["MaToa"].Visible = false;
            if (dgvDanhSachPhong.Columns.Contains("MaLoai")) dgvDanhSachPhong.Columns["MaLoai"].Visible = false;

            cboSinhVienChuaCoPhong.DataSource = bus.GetSinhVienChuaXepPhong();
            cboSinhVienChuaCoPhong.DisplayMember = "HienThi";
            cboSinhVienChuaCoPhong.ValueMember = "MaSV";

            if (!string.IsNullOrEmpty(selectedMaPhong))
                dgvSinhVienTrongPhong.DataSource = bus.GetSinhVienTrongPhong(selectedMaPhong);
        }

        private void dgvDanhSachPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow r = dgvDanhSachPhong.Rows[e.RowIndex];
                selectedMaPhong = r.Cells["MaPhong"].Value.ToString();
                selectedGiuongTrong = Convert.ToInt32(r.Cells["SoGiuongTrong"].Value);

                lblPhongDangChon.Text = $"Phòng đang chọn: {r.Cells["TenPhong"].Value} (Còn trống: {selectedGiuongTrong} giường)";
                dgvSinhVienTrongPhong.DataSource = bus.GetSinhVienTrongPhong(selectedMaPhong);
            }
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (cboSinhVienChuaCoPhong.SelectedValue == null)
            {
                MessageBox.Show("Không còn sinh viên nào chờ xếp phòng!", "Thông báo");
                return;
            }

            string maSV = cboSinhVienChuaCoPhong.SelectedValue.ToString();
            string res = bus.CheckIn(maSV, selectedMaPhong, selectedGiuongTrong, dtpNgayVao.Value);

            if (res == "OK")
            {
                MessageBox.Show("Check-in xếp phòng thành công! Đã tự động trừ 1 giường trống.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                selectedGiuongTrong--;
                lblPhongDangChon.Text = $"Phòng đang chọn: {selectedMaPhong} (Còn trống: {selectedGiuongTrong} giường)";
                LoadDuLieu();
            }
            else MessageBox.Show(res, "Không thể xếp phòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (dgvSinhVienTrongPhong.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên trong bảng để trả phòng!", "Thông báo");
                return;
            }

            int maHD = Convert.ToInt32(dgvSinhVienTrongPhong.CurrentRow.Cells["MaHD"].Value);
            string maSV = dgvSinhVienTrongPhong.CurrentRow.Cells["MaSV"].Value.ToString();
            string hoTen = dgvSinhVienTrongPhong.CurrentRow.Cells["HoTen"].Value.ToString();

            if (MessageBox.Show($"Xác nhận làm thủ tục Check-out trả phòng cho sinh viên {hoTen}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string res = bus.CheckOut(maHD, maSV, selectedMaPhong);
                if (res == "OK")
                {
                    MessageBox.Show("Check-out thành công! Đã cộng lại 1 giường trống cho phòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    selectedGiuongTrong++;
                    lblPhongDangChon.Text = $"Phòng đang chọn: {selectedMaPhong} (Còn trống: {selectedGiuongTrong} giường)";
                    LoadDuLieu();
                }
                else MessageBox.Show(res, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
