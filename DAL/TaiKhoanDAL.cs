using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyKTX.DTO;

namespace QuanLyKTX.DAL
{
    public class TaiKhoanDAL
    {
        public TaiKhoanDTO Login(string tenDangNhap, string matKhauMD5)
        {
            const string query = @"
                SELECT MaTK, TenDangNhap, VaiTro, HoTen, Email, TrangThai
                FROM TaiKhoan
                WHERE TenDangNhap = @TDN AND MatKhau = @MK AND TrangThai = 1";

            DataTable dt = DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter("@TDN", tenDangNhap),
                new SqlParameter("@MK", matKhauMD5));

            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return new TaiKhoanDTO
            {
                MaTK = Convert.ToInt32(row["MaTK"]),
                TenDangNhap = row["TenDangNhap"].ToString(),
                VaiTro = row["VaiTro"].ToString(),
                HoTen = row["HoTen"].ToString(),
                Email = row["Email"]?.ToString(),
                TrangThai = Convert.ToBoolean(row["TrangThai"])
            };
        }

        public DataTable GetAll()
        {
            const string query = @"
                SELECT MaTK, TenDangNhap, VaiTro, HoTen, Email, TrangThai
                FROM TaiKhoan
                ORDER BY MaTK";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool ExistsUsername(string tenDangNhap)
        {
            const string query = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TDN";
            int count = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(query,
                new SqlParameter("@TDN", tenDangNhap)));
            return count > 0;
        }

        public int Insert(TaiKhoanDTO tk)
        {
            const string query = @"
                INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, HoTen, Email, TrangThai)
                VALUES (@TDN, @MK, @VaiTro, @HoTen, @Email, @TrangThai)";

            return DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@TDN", tk.TenDangNhap),
                new SqlParameter("@MK", tk.MatKhau),
                new SqlParameter("@VaiTro", tk.VaiTro),
                new SqlParameter("@HoTen", tk.HoTen),
                new SqlParameter("@Email", (object)tk.Email ?? DBNull.Value),
                new SqlParameter("@TrangThai", tk.TrangThai));
        }

        public int Update(TaiKhoanDTO tk, bool updatePassword)
        {
            string query = updatePassword
                ? @"UPDATE TaiKhoan
                    SET MatKhau = @MK, VaiTro = @VaiTro, HoTen = @HoTen, Email = @Email, TrangThai = @TrangThai
                    WHERE MaTK = @MaTK"
                : @"UPDATE TaiKhoan
                    SET VaiTro = @VaiTro, HoTen = @HoTen, Email = @Email, TrangThai = @TrangThai
                    WHERE MaTK = @MaTK";

            if (updatePassword)
            {
                return DataProvider.Instance.ExecuteNonQuery(query,
                    new SqlParameter("@MaTK", tk.MaTK),
                    new SqlParameter("@MK", tk.MatKhau),
                    new SqlParameter("@VaiTro", tk.VaiTro),
                    new SqlParameter("@HoTen", tk.HoTen),
                    new SqlParameter("@Email", (object)tk.Email ?? DBNull.Value),
                    new SqlParameter("@TrangThai", tk.TrangThai));
            }

            return DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@MaTK", tk.MaTK),
                new SqlParameter("@VaiTro", tk.VaiTro),
                new SqlParameter("@HoTen", tk.HoTen),
                new SqlParameter("@Email", (object)tk.Email ?? DBNull.Value),
                new SqlParameter("@TrangThai", tk.TrangThai));
        }

        public int Delete(int maTK)
        {
            const string query = "DELETE FROM TaiKhoan WHERE MaTK = @MaTK";
            return DataProvider.Instance.ExecuteNonQuery(query, new SqlParameter("@MaTK", maTK));
        }
    }
}
