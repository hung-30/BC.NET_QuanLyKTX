using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyKTX.BUS;

namespace QuanLyKTX.GUI
{
    public partial class frmHoaDon : Form
    {
        private readonly HoaDonBUS _bus = new HoaDonBUS();

        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            numThang.Value = DateTime.Now.Month;
            numNam.Value = DateTime.Now.Year;
            numNamTK.Value = DateTime.Now.Year;
            cboTrangThai.SelectedIndex = 0;

            LoadHoaDon();
            LoadThongKe();
        }

        private void LoadHoaDon()
        {
            int thang = (int)numThang.Value;
            int nam = (int)numNam.Value;
            string tt = cboTrangThai.SelectedItem?.ToString() ?? "Tất cả";

            DataTable dt = _bus.GetHoaDon(thang, nam, tt);
            dgvHoaDon.DataSource = dt;

            FormatHoaDonGrid();

            decimal tong = 0, daThu = 0, conNo = 0;
            foreach (DataRow row in dt.Rows)
            {
                decimal t = Convert.ToDecimal(row["TongTien"]);
                tong += t;
                if (row["TrangThaiTT"]?.ToString() == "Đã thu") daThu += t;
                else conNo += t;
            }

            lblTongHD.Text = $"Tổng phát sinh: {tong:N0} đ";
            lblDaThu.Text = $"Đã thu: {daThu:N0} đ";
            lblConNo.Text = $"Còn nợ: {conNo:N0} đ";
        }

        private void FormatHoaDonGrid()
        {
            if (dgvHoaDon.Columns["MaHD"] != null) dgvHoaDon.Columns["MaHD"].HeaderText = "Mã HĐ";
            if (dgvHoaDon.Columns["MaSV"] != null) dgvHoaDon.Columns["MaSV"].HeaderText = "Mã SV";
            if (dgvHoaDon.Columns["HoTen"] != null) dgvHoaDon.Columns["HoTen"].HeaderText = "Sinh viên";
            if (dgvHoaDon.Columns["MaPhong"] != null) dgvHoaDon.Columns["MaPhong"].HeaderText = "Phòng";
            if (dgvHoaDon.Columns["Thang"] != null) dgvHoaDon.Columns["Thang"].Visible = false;
            if (dgvHoaDon.Columns["Nam"] != null) dgvHoaDon.Columns["Nam"].Visible = false;

            foreach (string col in new[] { "TienPhong", "TienDien", "TienNuoc", "TongTien" })
            {
                if (dgvHoaDon.Columns[col] != null)
                    dgvHoaDon.Columns[col].DefaultCellStyle.Format = "N0";
            }

            if (dgvHoaDon.Columns["TienPhong"] != null) dgvHoaDon.Columns["TienPhong"].HeaderText = "Tiền phòng";
            if (dgvHoaDon.Columns["TienDien"] != null) dgvHoaDon.Columns["TienDien"].HeaderText = "Tiền điện";
            if (dgvHoaDon.Columns["TienNuoc"] != null) dgvHoaDon.Columns["TienNuoc"].HeaderText = "Tiền nước";
            if (dgvHoaDon.Columns["TongTien"] != null) dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
            if (dgvHoaDon.Columns["NgayLap"] != null) dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
            if (dgvHoaDon.Columns["TrangThaiTT"] != null) dgvHoaDon.Columns["TrangThaiTT"].HeaderText = "Trạng thái";
            if (dgvHoaDon.Columns["NgayThanhToan"] != null) dgvHoaDon.Columns["NgayThanhToan"].HeaderText = "Ngày thu";

            foreach (DataGridViewRow row in dgvHoaDon.Rows)
            {
                string status = row.Cells["TrangThaiTT"]?.Value?.ToString();
                row.DefaultCellStyle.BackColor = status == "Đã thu"
                    ? Color.FromArgb(220, 252, 231)
                    : Color.FromArgb(254, 226, 226);
            }
        }

        private void LoadThongKe()
        {
            int nam = (int)numNamTK.Value;
            DataTable dt = _bus.ThongKeDoanhThu(nam);
            dgvThongKe.DataSource = dt;

            if (dgvThongKe.Columns["Thang"] != null) dgvThongKe.Columns["Thang"].HeaderText = "Tháng";
            if (dgvThongKe.Columns["SoHoaDon"] != null) dgvThongKe.Columns["SoHoaDon"].HeaderText = "Số hóa đơn";
            if (dgvThongKe.Columns["DaThu"] != null)
            {
                dgvThongKe.Columns["DaThu"].HeaderText = "Đã thu (VNĐ)";
                dgvThongKe.Columns["DaThu"].DefaultCellStyle.Format = "N0";
            }
            if (dgvThongKe.Columns["ConNo"] != null)
            {
                dgvThongKe.Columns["ConNo"].HeaderText = "Còn nợ (VNĐ)";
                dgvThongKe.Columns["ConNo"].DefaultCellStyle.Format = "N0";
            }
            if (dgvThongKe.Columns["TongPhatSinh"] != null)
            {
                dgvThongKe.Columns["TongPhatSinh"].HeaderText = "Tổng phát sinh (VNĐ)";
                dgvThongKe.Columns["TongPhatSinh"].DefaultCellStyle.Format = "N0";
            }

            decimal tongDaThuNam = 0;
            foreach (DataRow row in dt.Rows)
                tongDaThuNam += Convert.ToDecimal(row["DaThu"]);

            lblTongNam.Text = $"Tổng doanh thu đã thu trong năm {nam}: {tongDaThuNam:N0} VNĐ";
        }

        private void btnTaiHD_Click(object sender, EventArgs e) => LoadHoaDon();

        private void btnPhatSinh_Click(object sender, EventArgs e)
        {
            var res = _bus.PhatSinhHoaDonThang((int)numThang.Value, (int)numNam.Value);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadHoaDon();
            LoadThongKe();
        }

        private void CapNhatTrangThai(string trangThai)
        {
            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn trong danh sách.");
                return;
            }

            int maHD = Convert.ToInt32(dgvHoaDon.SelectedRows[0].Cells["MaHD"].Value);
            var res = _bus.CapNhatThanhToan(maHD, trangThai);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (res.Success)
            {
                LoadHoaDon();
                LoadThongKe();
            }
        }

        private void btnDaThu_Click(object sender, EventArgs e) => CapNhatTrangThai("Đã thu");

        private void btnConNo_Click(object sender, EventArgs e) => CapNhatTrangThai("Còn nợ");

        private void btnXemTK_Click(object sender, EventArgs e) => LoadThongKe();
    }
}
