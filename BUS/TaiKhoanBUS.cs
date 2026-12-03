using System.Data;
using System.Security.Cryptography;
using System.Text;
using QuanLyKTX.DAL;
using QuanLyKTX.DTO;

namespace QuanLyKTX.BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL _dal = new TaiKhoanDAL();

        public TaiKhoanDTO Login(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
                return null;

            string md5 = MD5Encrypt(matKhau);
            return _dal.Login(tenDangNhap.Trim(), md5);
        }

        public DataTable GetAll() => _dal.GetAll();

        public (bool Success, string Message) ThemTaiKhoan(TaiKhoanDTO tk, string matKhauThuong)
        {
            if (string.IsNullOrWhiteSpace(tk.TenDangNhap) || string.IsNullOrWhiteSpace(tk.HoTen))
                return (false, "Tên đăng nhập và họ tên không được để trống.");
            if (string.IsNullOrWhiteSpace(matKhauThuong) || matKhauThuong.Length < 4)
                return (false, "Mật khẩu phải có ít nhất 4 ký tự.");
            if (_dal.ExistsUsername(tk.TenDangNhap.Trim()))
                return (false, "Tên đăng nhập đã tồn tại.");

            tk.TenDangNhap = tk.TenDangNhap.Trim();
            tk.MatKhau = MD5Encrypt(matKhauThuong);
            int rows = _dal.Insert(tk);
            return rows > 0 ? (true, "Thêm tài khoản thành công!") : (false, "Thêm tài khoản thất bại.");
        }

        public (bool Success, string Message) SuaTaiKhoan(TaiKhoanDTO tk, string matKhauMoi)
        {
            if (string.IsNullOrWhiteSpace(tk.HoTen))
                return (false, "Họ tên không được để trống.");

            bool doiMatKhau = !string.IsNullOrWhiteSpace(matKhauMoi);
            if (doiMatKhau)
            {
                if (matKhauMoi.Length < 4)
                    return (false, "Mật khẩu mới phải có ít nhất 4 ký tự.");
                tk.MatKhau = MD5Encrypt(matKhauMoi);
            }

            int rows = _dal.Update(tk, doiMatKhau);
            return rows > 0 ? (true, "Cập nhật tài khoản thành công!") : (false, "Cập nhật thất bại.");
        }

        public (bool Success, string Message) XoaTaiKhoan(int maTK, int currentMaTK)
        {
            if (maTK == currentMaTK)
                return (false, "Không thể xóa tài khoản đang đăng nhập.");

            int rows = _dal.Delete(maTK);
            return rows > 0 ? (true, "Đã xóa tài khoản!") : (false, "Xóa tài khoản thất bại.");
        }

        public static string MD5Encrypt(string input)
        {
            byte[] bytes = MD5.HashData(Encoding.UTF8.GetBytes(input));
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
