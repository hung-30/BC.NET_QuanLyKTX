using System.Data;
using QuanLyKTX.DAL;

namespace QuanLyKTX.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new HoaDonDAL();

        public DataTable GetDanhSachPhong() => _dal.GetDanhSachPhong();

        public DataTable GetDienNuocTheoThang(int thang, int nam) =>
            _dal.GetDienNuocTheoThang(thang, nam);

        public (bool Success, string Message) CapNhatDienNuoc(
            string maPhong, int thang, int nam,
            decimal dienCu, decimal dienMoi,
            decimal nuocCu, decimal nuocMoi,
            decimal donGiaDien, decimal donGiaNuoc)
        {
            if (string.IsNullOrWhiteSpace(maPhong))
                return (false, "Vui lòng chọn phòng.");
            if (dienCu < 0 || dienMoi < 0 || nuocCu < 0 || nuocMoi < 0)
                return (false, "Chỉ số điện/nước không được âm.");
            if (dienMoi < dienCu)
                return (false, "Chỉ số điện mới phải lớn hơn hoặc bằng chỉ số điện cũ.");
            if (nuocMoi < nuocCu)
                return (false, "Chỉ số nước mới phải lớn hơn hoặc bằng chỉ số nước cũ.");

            int rows = _dal.CapNhatDienNuocPhong(maPhong, thang, nam, dienCu, dienMoi, nuocCu, nuocMoi, donGiaDien, donGiaNuoc);
            if (rows == 0)
                return (false, "Phòng này hiện chưa có sinh viên nào đang ở để lập chỉ số hóa đơn.");

            return (true, $"Đã cập nhật chỉ số điện/nước cho phòng {maPhong} ({rows} hóa đơn).");
        }

        public DataTable GetHoaDon(int thang, int nam, string trangThaiTT) =>
            _dal.GetHoaDon(thang, nam, trangThaiTT);

        public (bool Success, string Message) PhatSinhHoaDonThang(int thang, int nam)
        {
            int count = _dal.PhatSinhHoaDonThang(thang, nam);
            return count > 0
                ? (true, $"Đã phát sinh tự động {count} hóa đơn cho tháng {thang}/{nam}.")
                : (true, $"Tất cả sinh viên đang ở đã có hóa đơn tháng {thang}/{nam}.");
        }

        public (bool Success, string Message) CapNhatThanhToan(int maHD, string trangThaiTT)
        {
            int rows = _dal.CapNhatThanhToan(maHD, trangThaiTT);
            return rows > 0
                ? (true, $"Đã cập nhật trạng thái hóa đơn #{maHD} thành '{trangThaiTT}'.")
                : (false, "Cập nhật trạng thái thất bại.");
        }

        public DataTable ThongKeDoanhThu(int nam) => _dal.ThongKeDoanhThu(nam);
    }
}
