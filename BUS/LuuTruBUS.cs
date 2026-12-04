using System;
using System.Data;
using QuanLyKTX.DAL;
using QuanLyKTX.DTO;

namespace QuanLyKTX.BUS
{
    public class LuuTruBUS
    {
        private readonly LuuTruDAL dal = new LuuTruDAL();

        // ================= 1. NGHIỆP VỤ PHÒNG =================
        public DataTable GetDanhSachPhong() => dal.GetDanhSachPhong();
        public DataTable GetToaNha() => dal.GetToaNha();
        public DataTable GetLoaiPhong() => dal.GetLoaiPhong();

        public string ThemPhong(PhongDTO p, int sucChuaMacDinh, decimal giaPhong = 800000m)
        {
            if (string.IsNullOrWhiteSpace(p.MaPhong) || string.IsNullOrWhiteSpace(p.TenPhong))
                return "Mã phòng và tên phòng không được để trống!";

            p.SucChua = sucChuaMacDinh;
            p.SoGiuongTrong = sucChuaMacDinh;
            p.GiaPhong = giaPhong;
            p.TrangThai = "Trống";
            return dal.ThemPhong(p) ? "OK" : "Thêm phòng thất bại (có thể trùng mã phòng)!";
        }

        public string SuaPhong(PhongDTO p)
        {
            if (string.IsNullOrWhiteSpace(p.TenPhong))
                return "Tên phòng không được để trống!";
            return dal.SuaPhong(p) ? "OK" : "Cập nhật phòng thất bại!";
        }

        public string XoaPhong(string maPhong, int soGiuongTrong, int sucChua)
        {
            if (soGiuongTrong < sucChua)
                return "Không thể xóa phòng đang có sinh viên ở!";
            return dal.XoaPhong(maPhong) ? "OK" : "Xóa phòng thất bại!";
        }

        // ================= 2. NGHIỆP VỤ SINH VIÊN =================
        public DataTable GetDanhSachSinhVien() => dal.GetDanhSachSinhVien();
        public DataTable TimKiemSinhVien(string kw) => dal.TimKiemSinhVien(kw);

        public string ThemSinhVien(SinhVienDTO sv)
        {
            if (string.IsNullOrWhiteSpace(sv.MaSV) || string.IsNullOrWhiteSpace(sv.HoTen) || string.IsNullOrWhiteSpace(sv.CCCD))
                return "Vui lòng nhập đầy đủ Mã SV, Họ tên và CCCD!";
            if (sv.CCCD.Length != 12)
                return "Số CCCD phải gồm đúng 12 chữ số!";
            return dal.ThemSinhVien(sv) ? "OK" : "Thêm sinh viên thất bại (trùng Mã SV hoặc CCCD)!";
        }

        public string SuaSinhVien(SinhVienDTO sv)
        {
            if (string.IsNullOrWhiteSpace(sv.HoTen))
                return "Họ tên không được để trống!";
            return dal.SuaSinhVien(sv) ? "OK" : "Cập nhật sinh viên thất bại!";
        }

        public string XoaSinhVien(string maSV, string trangThaiO)
        {
            if (trangThaiO == "Đang ở")
                return "Sinh viên đang nội trú, vui lòng làm thủ tục Check-out trước khi xóa!";
            return dal.XoaSinhVien(maSV) ? "OK" : "Xóa sinh viên thất bại!";
        }

        // ================= 3. NGHIỆP VỤ CHECK-IN / CHECK-OUT =================
        public DataTable GetSinhVienTrongPhong(string maPhong) => dal.GetSinhVienTrongPhong(maPhong);
        public DataTable GetSinhVienChuaXepPhong() => dal.GetSinhVienChuaXepPhong();

        public string CheckIn(string maSV, string maPhong, int soGiuongTrong, DateTime ngayVao)
        {
            if (string.IsNullOrEmpty(maSV) || string.IsNullOrEmpty(maPhong))
                return "Vui lòng chọn đầy đủ Phòng và Sinh viên!";
            if (soGiuongTrong <= 0)
                return "Phòng này đã đầy, không thể xếp thêm sinh viên!";
            return dal.CheckIn(maSV, maPhong, ngayVao) ? "OK" : "Xếp phòng thất bại!";
        }

        public string CheckOut(int maHD, string maSV, string maPhong)
        {
            if (maHD <= 0)
                return "Vui lòng chọn sinh viên cần trả phòng trong danh sách!";
            return dal.CheckOut(maHD, maSV, maPhong) ? "OK" : "Trả phòng thất bại!";
        }
    }
}
