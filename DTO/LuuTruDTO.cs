using System;

namespace QuanLyKTX.DTO
{
    public class PhongDTO
    {
        public string MaPhong { get; set; }
        public string TenPhong { get; set; }
        public string MaToa { get; set; }
        public string MaLoai { get; set; }
        public int SucChua { get; set; }
        public int SoGiuongTrong { get; set; }
        public decimal GiaPhong { get; set; }
        public string TrangThai { get; set; }
    }

    public class SinhVienDTO
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string CCCD { get; set; }
        public string SDT { get; set; }
        public string QueQuan { get; set; }
        public string Lop { get; set; }
        public string TrangThaiO { get; set; }
    }
}
