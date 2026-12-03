namespace QuanLyKTX.DTO
{
    public class TaiKhoanDTO
    {
        public int MaTK { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; } // "Admin" | "NhanVien"
        public string HoTen { get; set; }
        public string Email { get; set; }
        public bool TrangThai { get; set; }

        public bool IsAdmin => VaiTro == "Admin";
    }
}
