using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class LuuTruDAL
    {
        private SqlConnection conn = new SqlConnection(
            @"Data Source=DESKTOP-97BA5AI;Initial Catalog=QuanLyKTX;Integrated Security=True;TrustServerCertificate=True");

        // ================= 1. QUẢN LÝ PHÒNG & TÒA NHÀ =================
        public DataTable GetDanhSachPhong()
        {
            string sql = @"SELECT p.MaPhong, p.TenPhong, t.TenToa, l.TenLoai, l.SucChua, 
                                  p.SoGiuongTrong, l.GiaPhong, p.TrangThai, p.MaToa, p.MaLoai
                           FROM Phong p
                           JOIN ToaNha t ON p.MaToa = t.MaToa
                           JOIN LoaiPhong l ON p.MaLoai = l.MaLoai";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetToaNha()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaToa, TenToa FROM ToaNha", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetLoaiPhong()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaLoai, TenLoai, SucChua, GiaPhong FROM LoaiPhong", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool ThemPhong(PhongDTO p)
        {
            try
            {
                conn.Open();
                string sql = "INSERT INTO Phong(MaPhong, TenPhong, MaToa, MaLoai, SoGiuongTrong, TrangThai) VALUES (@ma, @ten, @toa, @loai, @trong, @tt)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", p.MaPhong);
                cmd.Parameters.AddWithValue("@ten", p.TenPhong);
                cmd.Parameters.AddWithValue("@toa", p.MaToa);
                cmd.Parameters.AddWithValue("@loai", p.MaLoai);
                cmd.Parameters.AddWithValue("@trong", p.SoGiuongTrong);
                cmd.Parameters.AddWithValue("@tt", p.TrangThai);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { conn.Close(); }
        }

        public bool SuaPhong(PhongDTO p)
        {
            try
            {
                conn.Open();
                string sql = "UPDATE Phong SET TenPhong=@ten, MaToa=@toa, MaLoai=@loai, TrangThai=@tt WHERE MaPhong=@ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", p.MaPhong);
                cmd.Parameters.AddWithValue("@ten", p.TenPhong);
                cmd.Parameters.AddWithValue("@toa", p.MaToa);
                cmd.Parameters.AddWithValue("@loai", p.MaLoai);
                cmd.Parameters.AddWithValue("@tt", p.TrangThai);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { conn.Close(); }
        }

        public bool XoaPhong(string maPhong)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Phong WHERE MaPhong=@ma", conn);
                cmd.Parameters.AddWithValue("@ma", maPhong);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { conn.Close(); }
        }

        // ================= 2. QUẢN LÝ SINH VIÊN =================
        public DataTable GetDanhSachSinhVien()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM SinhVien", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable TimKiemSinhVien(string keyword)
        {
            string sql = "SELECT * FROM SinhVien WHERE MaSV LIKE @kw OR HoTen LIKE @kw OR CCCD LIKE @kw";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool ThemSinhVien(SinhVienDTO sv)
        {
            try
            {
                conn.Open();
                string sql = @"INSERT INTO SinhVien(MaSV, HoTen, NgaySinh, GioiTinh, CCCD, SDT, QueQuan, Lop, TrangThaiO) 
                               VALUES (@ma, @ten, @ns, @gt, @cccd, @sdt, @qq, @lop, N'Chưa xếp phòng')";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", sv.MaSV);
                cmd.Parameters.AddWithValue("@ten", sv.HoTen);
                cmd.Parameters.AddWithValue("@ns", sv.NgaySinh);
                cmd.Parameters.AddWithValue("@gt", sv.GioiTinh);
                cmd.Parameters.AddWithValue("@cccd", sv.CCCD);
                cmd.Parameters.AddWithValue("@sdt", sv.SDT);
                cmd.Parameters.AddWithValue("@qq", sv.QueQuan);
                cmd.Parameters.AddWithValue("@lop", sv.Lop);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { conn.Close(); }
        }

        public bool SuaSinhVien(SinhVienDTO sv)
        {
            try
            {
                conn.Open();
                string sql = @"UPDATE SinhVien SET HoTen=@ten, NgaySinh=@ns, GioiTinh=@gt, 
                               CCCD=@cccd, SDT=@sdt, QueQuan=@qq, Lop=@lop WHERE MaSV=@ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", sv.MaSV);
                cmd.Parameters.AddWithValue("@ten", sv.HoTen);
                cmd.Parameters.AddWithValue("@ns", sv.NgaySinh);
                cmd.Parameters.AddWithValue("@gt", sv.GioiTinh);
                cmd.Parameters.AddWithValue("@cccd", sv.CCCD);
                cmd.Parameters.AddWithValue("@sdt", sv.SDT);
                cmd.Parameters.AddWithValue("@qq", sv.QueQuan);
                cmd.Parameters.AddWithValue("@lop", sv.Lop);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { conn.Close(); }
        }

        public bool XoaSinhVien(string maSV)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM SinhVien WHERE MaSV=@ma AND TrangThaiO <> N'Đang ở'", conn);
                cmd.Parameters.AddWithValue("@ma", maSV);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { conn.Close(); }
        }

        // ================= 3. NGHIỆP VỤ CHECK-IN / CHECK-OUT =================
        public DataTable GetSinhVienTrongPhong(string maPhong)
        {
            string sql = @"SELECT hd.MaHD, sv.MaSV, sv.HoTen, sv.GioiTinh, sv.SDT, sv.Lop, hd.NgayVao
                           FROM HopDongNoiTru hd
                           JOIN SinhVien sv ON hd.MaSV = sv.MaSV
                           WHERE hd.MaPhong = @maPhong AND hd.TrangThai = N'Đang hiệu lực'";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            da.SelectCommand.Parameters.AddWithValue("@maPhong", maPhong);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetSinhVienChuaXepPhong()
        {
            string sql = "SELECT MaSV, MaSV + ' - ' + HoTen + ' (' + GioiTinh + ')' AS HienThi FROM SinhVien WHERE TrangThaiO = N'Chưa xếp phòng'";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool CheckIn(string maSV, string maPhong, DateTime ngayVao)
        {
            conn.Open();
            SqlTransaction trans = conn.BeginTransaction();
            try
            {
                SqlCommand cmdCheck = new SqlCommand("SELECT SoGiuongTrong FROM Phong WHERE MaPhong = @mp", conn, trans);
                cmdCheck.Parameters.AddWithValue("@mp", maPhong);
                int giuongTrong = Convert.ToInt32(cmdCheck.ExecuteScalar());
                if (giuongTrong <= 0) { trans.Rollback(); return false; }

                SqlCommand cmdHD = new SqlCommand("INSERT INTO HopDongNoiTru(MaSV, MaPhong, NgayVao, TrangThai) VALUES (@sv, @mp, @nv, N'Đang hiệu lực')", conn, trans);
                cmdHD.Parameters.AddWithValue("@sv", maSV);
                cmdHD.Parameters.AddWithValue("@mp", maPhong);
                cmdHD.Parameters.AddWithValue("@nv", ngayVao);
                cmdHD.ExecuteNonQuery();

                string ttMoi = (giuongTrong - 1 == 0) ? "N'Đầy'" : "N'Còn chỗ'";
                SqlCommand cmdPhong = new SqlCommand($"UPDATE Phong SET SoGiuongTrong = SoGiuongTrong - 1, TrangThai = {ttMoi} WHERE MaPhong = @mp", conn, trans);
                cmdPhong.Parameters.AddWithValue("@mp", maPhong);
                cmdPhong.ExecuteNonQuery();

                SqlCommand cmdSV = new SqlCommand("UPDATE SinhVien SET TrangThaiO = N'Đang ở' WHERE MaSV = @sv", conn, trans);
                cmdSV.Parameters.AddWithValue("@sv", maSV);
                cmdSV.ExecuteNonQuery();

                trans.Commit();
                return true;
            }
            catch { trans.Rollback(); return false; }
            finally { conn.Close(); }
        }

        public bool CheckOut(int maHD, string maSV, string maPhong)
        {
            conn.Open();
            SqlTransaction trans = conn.BeginTransaction();
            try
            {
                SqlCommand cmdHD = new SqlCommand("UPDATE HopDongNoiTru SET NgayRa = GETDATE(), TrangThai = N'Đã thanh lý' WHERE MaHD = @mahd", conn, trans);
                cmdHD.Parameters.AddWithValue("@mahd", maHD);
                cmdHD.ExecuteNonQuery();

                SqlCommand cmdPhong = new SqlCommand("UPDATE Phong SET SoGiuongTrong = SoGiuongTrong + 1, TrangThai = N'Còn chỗ' WHERE MaPhong = @mp", conn, trans);
                cmdPhong.Parameters.AddWithValue("@mp", maPhong);
                cmdPhong.ExecuteNonQuery();

                SqlCommand cmdSV = new SqlCommand("UPDATE SinhVien SET TrangThaiO = N'Chưa xếp phòng' WHERE MaSV = @sv", conn, trans);
                cmdSV.Parameters.AddWithValue("@sv", maSV);
                cmdSV.ExecuteNonQuery();

                trans.Commit();
                return true;
            }
            catch { trans.Rollback(); return false; }
            finally { conn.Close(); }
        }
    }
}