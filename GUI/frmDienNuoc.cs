using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyKTX.BUS;

namespace QuanLyKTX.GUI
{
    public partial class frmDienNuoc : Form
    {
        private readonly HoaDonBUS _bus = new HoaDonBUS();

        public frmDienNuoc()
        {
            InitializeComponent();
        }

        private void frmDienNuoc_Load(object sender, EventArgs e)
        {
            numThang.Value = DateTime.Now.Month;
            numNam.Value = DateTime.Now.Year;
            LoadPhongCombo();
            LoadDienNuoc();
        }

        private void LoadPhongCombo()
        {
            DataTable dt = _bus.GetDanhSachPhong();
            cboPhong.DataSource = dt;
            cboPhong.DisplayMember = "TenPhong";
            cboPhong.ValueMember = "MaPhong";
        }

        private void LoadDienNuoc()
        {
            int thang = (int)numThang.Value;
            int nam = (int)numNam.Value;
            dgvDienNuoc.DataSource = _bus.GetDienNuocTheoThang(thang, nam);

            if (dgvDienNuoc.Columns["MaPhong"] != null) dgvDienNuoc.Columns["MaPhong"].HeaderText = "Mã phòng";
            if (dgvDienNuoc.Columns["TenPhong"] != null) dgvDienNuoc.Columns["TenPhong"].HeaderText = "Tên phòng";
            if (dgvDienNuoc.Columns["GiaThue"] != null)
            {
                dgvDienNuoc.Columns["GiaThue"].HeaderText = "Giá phòng";
                dgvDienNuoc.Columns["GiaThue"].DefaultCellStyle.Format = "N0";
            }
            if (dgvDienNuoc.Columns["ChiSoDien_Cu"] != null) dgvDienNuoc.Columns["ChiSoDien_Cu"].HeaderText = "Điện cũ";
            if (dgvDienNuoc.Columns["ChiSoDien_Moi"] != null) dgvDienNuoc.Columns["ChiSoDien_Moi"].HeaderText = "Điện mới";
            if (dgvDienNuoc.Columns["ChiSoNuoc_Cu"] != null) dgvDienNuoc.Columns["ChiSoNuoc_Cu"].HeaderText = "Nước cũ";
            if (dgvDienNuoc.Columns["ChiSoNuoc_Moi"] != null) dgvDienNuoc.Columns["ChiSoNuoc_Moi"].HeaderText = "Nước mới";
            if (dgvDienNuoc.Columns["DonGiaDien"] != null) dgvDienNuoc.Columns["DonGiaDien"].Visible = false;
            if (dgvDienNuoc.Columns["DonGiaNuoc"] != null) dgvDienNuoc.Columns["DonGiaNuoc"].Visible = false;
            if (dgvDienNuoc.Columns["TienDien"] != null)
            {
                dgvDienNuoc.Columns["TienDien"].HeaderText = "Tiền điện";
                dgvDienNuoc.Columns["TienDien"].DefaultCellStyle.Format = "N0";
            }
            if (dgvDienNuoc.Columns["TienNuoc"] != null)
            {
                dgvDienNuoc.Columns["TienNuoc"].HeaderText = "Tiền nước";
                dgvDienNuoc.Columns["TienNuoc"].DefaultCellStyle.Format = "N0";
            }
            if (dgvDienNuoc.Columns["TrangThaiNhap"] != null) dgvDienNuoc.Columns["TrangThaiNhap"].HeaderText = "Trạng thái";

            foreach (DataGridViewRow row in dgvDienNuoc.Rows)
            {
                string tt = row.Cells["TrangThaiNhap"]?.Value?.ToString();
                row.DefaultCellStyle.BackColor = tt == "Chưa nhập"
                    ? Color.FromArgb(254, 249, 195)
                    : Color.FromArgb(220, 252, 231);
            }
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e) => LoadDienNuoc();

        private void dgvDienNuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDienNuoc.Rows[e.RowIndex];
            cboPhong.SelectedValue = row.Cells["MaPhong"].Value?.ToString();
            txtDienCu.Text = row.Cells["ChiSoDien_Cu"].Value?.ToString();
            txtDienMoi.Text = row.Cells["ChiSoDien_Moi"].Value?.ToString();
            txtNuocCu.Text = row.Cells["ChiSoNuoc_Cu"].Value?.ToString();
            txtNuocMoi.Text = row.Cells["ChiSoNuoc_Moi"].Value?.ToString();
            txtDonGiaDien.Text = row.Cells["DonGiaDien"].Value?.ToString();
            txtDonGiaNuoc.Text = row.Cells["DonGiaNuoc"].Value?.ToString();
        }

        private void ChiSo_TextChanged(object sender, EventArgs e)
        {
            decimal.TryParse(txtDienCu.Text, out decimal dienCu);
            decimal.TryParse(txtDienMoi.Text, out decimal dienMoi);
            decimal.TryParse(txtDonGiaDien.Text, out decimal giaDien);
            decimal.TryParse(txtNuocCu.Text, out decimal nuocCu);
            decimal.TryParse(txtNuocMoi.Text, out decimal nuocMoi);
            decimal.TryParse(txtDonGiaNuoc.Text, out decimal giaNuoc);

            decimal ttDien = Math.Max(0, dienMoi - dienCu);
            decimal ttNuoc = Math.Max(0, nuocMoi - nuocCu);

            lblTieuThuDien.Text = $"Tiêu thụ: {ttDien:N0} kWh";
            lblTienDien.Text = $"Tiền: {(ttDien * giaDien):N0} đ";
            lblTieuThuNuoc.Text = $"Tiêu thụ: {ttNuoc:N0} m³";
            lblTienNuoc.Text = $"Tiền: {(ttNuoc * giaNuoc):N0} đ";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtDienCu.Text, out decimal dienCu) ||
                !decimal.TryParse(txtDienMoi.Text, out decimal dienMoi) ||
                !decimal.TryParse(txtNuocCu.Text, out decimal nuocCu) ||
                !decimal.TryParse(txtNuocMoi.Text, out decimal nuocMoi) ||
                !decimal.TryParse(txtDonGiaDien.Text, out decimal giaDien) ||
                !decimal.TryParse(txtDonGiaNuoc.Text, out decimal giaNuoc))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ số hợp lệ cho chỉ số và đơn giá.",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maPhong = cboPhong.SelectedValue?.ToString();
            var res = _bus.CapNhatDienNuoc(maPhong, (int)numThang.Value, (int)numNam.Value,
                dienCu, dienMoi, nuocCu, nuocMoi, giaDien, giaNuoc);

            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (res.Success) LoadDienNuoc();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtDienCu.Text = "0";
            txtDienMoi.Text = "0";
            txtNuocCu.Text = "0";
            txtNuocMoi.Text = "0";
        }
    }
}
