using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyKTX.DTO;

namespace QuanLyKTX.DAL
{
    public class LuuTruDAL
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["KTX"]?.ConnectionString
            ?? @"Server=.\SQLEXPRESS;Database=KyTucXa_DB;Integrated Security=True;TrustServerCertificate=True;";

        // ================= 1. QUẢN LÝ PHÒNG & TÒA NHÀ =================
        public DataTable GetDanhSachPhong()
        {
            const string sql = @"
                SELECT p.MaPhong,
                       p.TenPhong,
                       t.TenTN AS TenToa,
                       p.LoaiPhong AS TenLoai,
                       p.SoGiuong AS SucChua,
                       p.SoGiuongTrong,
                       p.GiaThue AS GiaPhong,
                       p.TrangThai,
                       p.MaTN AS MaToa,
                       p.LoaiPhong AS MaLoai
                FROM Phong p
                INNER JOIN ToaNha t ON p.MaTN = t.MaTN
                ORDER BY p.MaPhong";

            return DataProvider.Instance.ExecuteQuery(sql);
        }

        public DataTable GetToaNha()
        {
            return DataProvider.Instance.ExecuteQuery("SELECT MaTN AS MaToa, TenTN AS TenToa FROM ToaNha ORDER BY MaTN");
        }

        public DataTable GetLoaiPhong()
        {
            var dt = new DataTable();
            dt.Columns.Add("MaLoai", typeof(string));
            dt.Columns.Add("TenLoai", typeof(string));
            dt.Columns.Add("SucChua", typeof(int));
            dt.Columns.Add("GiaPhong", typeof(decimal));

            dt.Rows.Add("Phòng thường", "Phòng thường (6 giường)", 6, 800000m);
            dt.Rows.Add("Phòng VIP", "Phòng VIP (4 giường)", 4, 1200000m);
            dt.Rows.Add("Phòng chất lượng cao", "Phòng chất lượng cao (4 giường)", 4, 1000000m);
            return dt;
        }

        public bool ThemPhong(PhongDTO p)
        {
            try
            {
                const string sql = @"
                    INSERT INTO Phong (MaPhong, MaTN, TenPhong, LoaiPhong, SoGiuong, SoGiuongTrong, GiaThue, TrangThai)
                    VALUES (@ma, @toa, @ten, @loai, @succhua, @trong, @gia, @tt)";

                return DataProvider.Instance.ExecuteNonQuery(sql,
                    new SqlParameter("@ma", p.MaPhong),
                    new SqlParameter("@toa", p.MaToa),
                    new SqlParameter("@ten", p.TenPhong),
                    new SqlParameter("@loai", p.MaLoai),
                    new SqlParameter("@succhua", p.SucChua),
                    new SqlParameter("@trong", p.SoGiuongTrong),
                    new SqlParameter("@gia", p.GiaPhong),
                    new SqlParameter("@tt", p.TrangThai)) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool SuaPhong(PhongDTO p)
        {
            try
            {
                const string sql = @"
                    UPDATE Phong
                    SET TenPhong = @ten,
                        MaTN = @toa,
                        LoaiPhong = @loai,
                        SoGiuong = @succhua,
                        GiaThue = @gia,
                        TrangThai = @tt
                    WHERE MaPhong = @ma";

                return DataProvider.Instance.ExecuteNonQuery(sql,
                    new SqlParameter("@ma", p.MaPhong),
                    new SqlParameter("@ten", p.TenPhong),
                    new SqlParameter("@toa", p.MaToa),
                    new SqlParameter("@loai", p.MaLoai),
                    new SqlParameter("@succhua", p.SucChua),
                    new SqlParameter("@gia", p.GiaPhong),
                    new SqlParameter("@tt", p.TrangThai)) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool XoaPhong(string maPhong)
        {
            try
            {
                const string sql = "DELETE FROM Phong WHERE MaPhong = @ma";
                return DataProvider.Instance.ExecuteNonQuery(sql, new SqlParameter("@ma", maPhong)) > 0;
            }
            catch
            {
                return false;
            }
        }

        // ================= 2. QUẢN LÝ SINH VIÊN =================
        public DataTable GetDanhSachSinhVien()
        {
            const string sql = @"
                SELECT MaSV, HoTen, NgaySinh, GioiTinh, CCCD, SDT,
                       ISNULL(Email, N'') AS QueQuan, Lop,
                       TrangThai AS TrangThaiO, MaPhong, NgayCheckIn
                FROM SinhVien
                ORDER BY MaSV";
            return DataProvider.Instance.ExecuteQuery(sql);
        }

        public DataTable TimKiemSinhVien(string keyword)
        {
            const string sql = @"
                SELECT MaSV, HoTen, NgaySinh, GioiTinh, CCCD, SDT,
                       ISNULL(Email, N'') AS QueQuan, Lop,
                       TrangThai AS TrangThaiO, MaPhong, NgayCheckIn
                FROM SinhVien
                WHERE MaSV LIKE @kw OR HoTen LIKE @kw OR CCCD LIKE @kw
                ORDER BY MaSV";
            return DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@kw", $"%{keyword}%"));
        }

        public bool ThemSinhVien(SinhVienDTO sv)
        {
            try
            {
                const string sql = @"
                    INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, CCCD, SDT, Email, Lop, TrangThai)
                    VALUES (@ma, @ten, @ns, @gt, @cccd, @sdt, @qq, @lop, N'Chưa xếp phòng')";

                return DataProvider.Instance.ExecuteNonQuery(sql,
                    new SqlParameter("@ma", sv.MaSV),
                    new SqlParameter("@ten", sv.HoTen),
                    new SqlParameter("@ns", sv.NgaySinh),
                    new SqlParameter("@gt", sv.GioiTinh),
                    new SqlParameter("@cccd", sv.CCCD),
                    new SqlParameter("@sdt", sv.SDT),
                    new SqlParameter("@qq", sv.QueQuan),
                    new SqlParameter("@lop", sv.Lop)) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool SuaSinhVien(SinhVienDTO sv)
        {
            try
            {
                const string sql = @"
                    UPDATE SinhVien
                    SET HoTen = @ten, NgaySinh = @ns, GioiTinh = @gt,
                        CCCD = @cccd, SDT = @sdt, Email = @qq, Lop = @lop
                    WHERE MaSV = @ma";

                return DataProvider.Instance.ExecuteNonQuery(sql,
                    new SqlParameter("@ma", sv.MaSV),
                    new SqlParameter("@ten", sv.HoTen),
                    new SqlParameter("@ns", sv.NgaySinh),
                    new SqlParameter("@gt", sv.GioiTinh),
                    new SqlParameter("@cccd", sv.CCCD),
                    new SqlParameter("@sdt", sv.SDT),
                    new SqlParameter("@qq", sv.QueQuan),
                    new SqlParameter("@lop", sv.Lop)) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool XoaSinhVien(string maSV)
        {
            try
            {
                const string sql = "DELETE FROM SinhVien WHERE MaSV = @ma AND TrangThai <> N'Đang ở'";
                return DataProvider.Instance.ExecuteNonQuery(sql, new SqlParameter("@ma", maSV)) > 0;
            }
            catch
            {
                return false;
            }
        }

        // ================= 3. NGHIỆP VỤ CHECK-IN / CHECK-OUT =================
        public DataTable GetSinhVienTrongPhong(string maPhong)
        {
            const string sql = @"
                SELECT ROW_NUMBER() OVER (ORDER BY MaSV) AS MaHD,
                       MaSV, HoTen, GioiTinh, SDT, Lop, NgayCheckIn AS NgayVao
                FROM SinhVien
                WHERE MaPhong = @maPhong AND TrangThai = N'Đang ở'
                ORDER BY MaSV";

            return DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@maPhong", maPhong));
        }

        public DataTable GetSinhVienChuaXepPhong()
        {
            const string sql = @"
                SELECT MaSV,
                       MaSV + ' - ' + HoTen + ' (' + ISNULL(GioiTinh, N'') + ')' AS HienThi
                FROM SinhVien
                WHERE TrangThai = N'Chưa xếp phòng' OR MaPhong IS NULL
                ORDER BY MaSV";

            return DataProvider.Instance.ExecuteQuery(sql);
        }

        public bool CheckIn(string maSV, string maPhong, DateTime ngayVao)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                using var cmdCheck = new SqlCommand("SELECT SoGiuongTrong FROM Phong WHERE MaPhong = @mp", conn, trans);
                cmdCheck.Parameters.AddWithValue("@mp", maPhong);
                int giuongTrong = Convert.ToInt32(cmdCheck.ExecuteScalar());
                if (giuongTrong <= 0)
                {
                    trans.Rollback();
                    return false;
                }

                string ttMoi = (giuongTrong - 1 <= 0) ? "Đầy" : "Còn chỗ";
                using var cmdPhong = new SqlCommand(
                    "UPDATE Phong SET SoGiuongTrong = SoGiuongTrong - 1, TrangThai = @tt WHERE MaPhong = @mp",
                    conn, trans);
                cmdPhong.Parameters.AddWithValue("@tt", ttMoi);
                cmdPhong.Parameters.AddWithValue("@mp", maPhong);
                cmdPhong.ExecuteNonQuery();

                using var cmdSV = new SqlCommand(
                    "UPDATE SinhVien SET MaPhong = @mp, NgayCheckIn = @nv, TrangThai = N'Đang ở' WHERE MaSV = @sv",
                    conn, trans);
                cmdSV.Parameters.AddWithValue("@mp", maPhong);
                cmdSV.Parameters.AddWithValue("@nv", ngayVao);
                cmdSV.Parameters.AddWithValue("@sv", maSV);
                cmdSV.ExecuteNonQuery();

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                return false;
            }
        }

        public bool CheckOut(int maHD, string maSV, string maPhong)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                using var cmdSV = new SqlCommand(
                    "UPDATE SinhVien SET MaPhong = NULL, NgayCheckIn = NULL, TrangThai = N'Chưa xếp phòng' WHERE MaSV = @sv",
                    conn, trans);
                cmdSV.Parameters.AddWithValue("@sv", maSV);
                cmdSV.ExecuteNonQuery();

                using var cmdPhong = new SqlCommand(
                    @"UPDATE Phong
                      SET SoGiuongTrong = SoGiuongTrong + 1,
                          TrangThai = CASE WHEN SoGiuongTrong + 1 >= SoGiuong THEN N'Trống' ELSE N'Còn chỗ' END
                      WHERE MaPhong = @mp",
                    conn, trans);
                cmdPhong.Parameters.AddWithValue("@mp", maPhong);
                cmdPhong.ExecuteNonQuery();

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                return false;
            }
        }
    }
}
