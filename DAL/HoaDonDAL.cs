using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyKTX.DAL
{
    public class HoaDonDAL
    {
        /// <summary>Lấy danh sách các phòng để nhập điện nước</summary>
        public DataTable GetDanhSachPhong()
        {
            const string query = "SELECT MaPhong, TenPhong, GiaThue FROM Phong ORDER BY MaPhong";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        /// <summary>Lấy bảng tổng hợp chỉ số điện nước theo tháng/năm của các phòng</summary>
        public DataTable GetDienNuocTheoThang(int thang, int nam)
        {
            const string query = @"
                SELECT DISTINCT
                    p.MaPhong,
                    p.TenPhong,
                    p.GiaThue,
                    ISNULL(hd.ChiSoDien_Cu, ISNULL(prev.ChiSoDien_Moi, 0)) AS ChiSoDien_Cu,
                    ISNULL(hd.ChiSoDien_Moi, 0) AS ChiSoDien_Moi,
                    ISNULL(hd.ChiSoNuoc_Cu, ISNULL(prev.ChiSoNuoc_Moi, 0)) AS ChiSoNuoc_Cu,
                    ISNULL(hd.ChiSoNuoc_Moi, 0) AS ChiSoNuoc_Moi,
                    ISNULL(hd.DonGiaDien, 3500) AS DonGiaDien,
                    ISNULL(hd.DonGiaNuoc, 15000) AS DonGiaNuoc,
                    ISNULL(hd.TienDien, 0) AS TienDien,
                    ISNULL(hd.TienNuoc, 0) AS TienNuoc,
                    CASE WHEN hd.MaPhong IS NULL THEN N'Chưa nhập' ELSE N'Đã nhập' END AS TrangThaiNhap
                FROM Phong p
                LEFT JOIN (
                    SELECT MaPhong,
                           MAX(ChiSoDien_Cu) AS ChiSoDien_Cu,
                           MAX(ChiSoDien_Moi) AS ChiSoDien_Moi,
                           MAX(ChiSoNuoc_Cu) AS ChiSoNuoc_Cu,
                           MAX(ChiSoNuoc_Moi) AS ChiSoNuoc_Moi,
                           MAX(DonGiaDien) AS DonGiaDien,
                           MAX(DonGiaNuoc) AS DonGiaNuoc,
                           MAX(TienDien) AS TienDien,
                           MAX(TienNuoc) AS TienNuoc
                    FROM HoaDon
                    WHERE Thang = @Thang AND Nam = @Nam
                    GROUP BY MaPhong
                ) hd ON p.MaPhong = hd.MaPhong
                OUTER APPLY (
                    SELECT TOP 1 h2.ChiSoDien_Moi, h2.ChiSoNuoc_Moi
                    FROM HoaDon h2
                    WHERE h2.MaPhong = p.MaPhong
                      AND (h2.Nam < @Nam OR (h2.Nam = @Nam AND h2.Thang < @Thang))
                    ORDER BY h2.Nam DESC, h2.Thang DESC
                ) prev
                ORDER BY p.MaPhong";

            return DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam));
        }

        /// <summary>Cập nhật chỉ số điện nước cho tất cả hóa đơn của phòng trong tháng</summary>
        public int CapNhatDienNuocPhong(string maPhong, int thang, int nam,
            decimal dienCu, decimal dienMoi, decimal nuocCu, decimal nuocMoi,
            decimal donGiaDien, decimal donGiaNuoc)
        {
            decimal tienDien = (dienMoi - dienCu) * donGiaDien;
            decimal tienNuoc = (nuocMoi - nuocCu) * donGiaNuoc;

            const string updateSql = @"
                UPDATE HoaDon
                SET ChiSoDien_Cu  = @DienCu,
                    ChiSoDien_Moi = @DienMoi,
                    ChiSoNuoc_Cu  = @NuocCu,
                    ChiSoNuoc_Moi = @NuocMoi,
                    DonGiaDien    = @DonGiaDien,
                    DonGiaNuoc    = @DonGiaNuoc,
                    TienDien      = @TienDien,
                    TienNuoc      = @TienNuoc,
                    TongTien      = TienPhong + @TienDien + @TienNuoc
                WHERE MaPhong = @MaPhong AND Thang = @Thang AND Nam = @Nam";

            int updated = DataProvider.Instance.ExecuteNonQuery(updateSql,
                new SqlParameter("@DienCu", dienCu),
                new SqlParameter("@DienMoi", dienMoi),
                new SqlParameter("@NuocCu", nuocCu),
                new SqlParameter("@NuocMoi", nuocMoi),
                new SqlParameter("@DonGiaDien", donGiaDien),
                new SqlParameter("@DonGiaNuoc", donGiaNuoc),
                new SqlParameter("@TienDien", tienDien),
                new SqlParameter("@TienNuoc", tienNuoc),
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam));

            // Nếu phòng chưa có hóa đơn nào trong tháng nhưng có SV đang ở -> tự phát sinh hóa đơn kèm chỉ số
            if (updated == 0)
            {
                const string insertSql = @"
                    INSERT INTO HoaDon (MaSV, MaPhong, Thang, Nam,
                        ChiSoDien_Cu, ChiSoDien_Moi, ChiSoNuoc_Cu, ChiSoNuoc_Moi,
                        DonGiaDien, DonGiaNuoc, TienPhong, TienDien, TienNuoc, TongTien, TrangThaiTT)
                    SELECT sv.MaSV, sv.MaPhong, @Thang, @Nam,
                        @DienCu, @DienMoi, @NuocCu, @NuocMoi,
                        @DonGiaDien, @DonGiaNuoc, p.GiaThue, @TienDien, @TienNuoc,
                        p.GiaThue + @TienDien + @TienNuoc, N'Còn nợ'
                    FROM SinhVien sv
                    INNER JOIN Phong p ON sv.MaPhong = p.MaPhong
                    WHERE sv.MaPhong = @MaPhong AND sv.TrangThai = N'Đang ở'";

                updated = DataProvider.Instance.ExecuteNonQuery(insertSql,
                    new SqlParameter("@Thang", thang),
                    new SqlParameter("@Nam", nam),
                    new SqlParameter("@DienCu", dienCu),
                    new SqlParameter("@DienMoi", dienMoi),
                    new SqlParameter("@NuocCu", nuocCu),
                    new SqlParameter("@NuocMoi", nuocMoi),
                    new SqlParameter("@DonGiaDien", donGiaDien),
                    new SqlParameter("@DonGiaNuoc", donGiaNuoc),
                    new SqlParameter("@TienDien", tienDien),
                    new SqlParameter("@TienNuoc", tienNuoc),
                    new SqlParameter("@MaPhong", maPhong));
            }

            return updated;
        }

        /// <summary>Lấy danh sách hóa đơn theo tháng/năm và trạng thái thanh toán</summary>
        public DataTable GetHoaDon(int thang, int nam, string trangThaiTT)
        {
            string query = @"
                SELECT hd.MaHD, hd.MaSV, sv.HoTen, hd.MaPhong, hd.Thang, hd.Nam,
                       hd.TienPhong, hd.TienDien, hd.TienNuoc, hd.TongTien,
                       hd.NgayLap, hd.TrangThaiTT, hd.NgayThanhToan
                FROM HoaDon hd
                INNER JOIN SinhVien sv ON hd.MaSV = sv.MaSV
                WHERE hd.Thang = @Thang AND hd.Nam = @Nam";

            if (!string.IsNullOrEmpty(trangThaiTT) && trangThaiTT != "Tất cả")
            {
                query += " AND hd.TrangThaiTT = @TrangThaiTT ORDER BY hd.MaHD DESC";
                return DataProvider.Instance.ExecuteQuery(query,
                    new SqlParameter("@Thang", thang),
                    new SqlParameter("@Nam", nam),
                    new SqlParameter("@TrangThaiTT", trangThaiTT));
            }

            query += " ORDER BY hd.MaHD DESC";
            return DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam));
        }

        /// <summary>Tự động phát sinh hóa đơn hàng tháng cho tất cả sinh viên đang ở chưa có hóa đơn</summary>
        public int PhatSinhHoaDonThang(int thang, int nam)
        {
            const string query = @"
                INSERT INTO HoaDon (MaSV, MaPhong, Thang, Nam,
                    ChiSoDien_Cu, ChiSoDien_Moi, ChiSoNuoc_Cu, ChiSoNuoc_Moi,
                    DonGiaDien, DonGiaNuoc, TienPhong, TienDien, TienNuoc, TongTien, TrangThaiTT)
                SELECT sv.MaSV, sv.MaPhong, @Thang, @Nam,
                    ISNULL(prev.ChiSoDien_Moi, 0), ISNULL(prev.ChiSoDien_Moi, 0),
                    ISNULL(prev.ChiSoNuoc_Moi, 0), ISNULL(prev.ChiSoNuoc_Moi, 0),
                    3500, 15000, p.GiaThue, 0, 0, p.GiaThue, N'Còn nợ'
                FROM SinhVien sv
                INNER JOIN Phong p ON sv.MaPhong = p.MaPhong
                OUTER APPLY (
                    SELECT TOP 1 h2.ChiSoDien_Moi, h2.ChiSoNuoc_Moi
                    FROM HoaDon h2
                    WHERE h2.MaPhong = sv.MaPhong
                      AND (h2.Nam < @Nam OR (h2.Nam = @Nam AND h2.Thang < @Thang))
                    ORDER BY h2.Nam DESC, h2.Thang DESC
                ) prev
                WHERE sv.TrangThai = N'Đang ở'
                  AND sv.MaPhong IS NOT NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM HoaDon hd
                      WHERE hd.MaSV = sv.MaSV AND hd.Thang = @Thang AND hd.Nam = @Nam
                  )";

            return DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam));
        }

        /// <summary>Cập nhật trạng thái thanh toán hóa đơn</summary>
        public int CapNhatThanhToan(int maHD, string trangThaiTT)
        {
            string query = trangThaiTT == "Đã thu"
                ? "UPDATE HoaDon SET TrangThaiTT = N'Đã thu', NgayThanhToan = GETDATE() WHERE MaHD = @MaHD"
                : "UPDATE HoaDon SET TrangThaiTT = N'Còn nợ', NgayThanhToan = NULL WHERE MaHD = @MaHD";

            return DataProvider.Instance.ExecuteNonQuery(query, new SqlParameter("@MaHD", maHD));
        }

        /// <summary>Thống kê doanh thu cơ bản theo tháng/năm</summary>
        public DataTable ThongKeDoanhThu(int nam)
        {
            const string query = @"
                SELECT Thang,
                       COUNT(*) AS SoHoaDon,
                       SUM(CASE WHEN TrangThaiTT = N'Đã thu' THEN TongTien ELSE 0 END) AS DaThu,
                       SUM(CASE WHEN TrangThaiTT = N'Còn nợ' THEN TongTien ELSE 0 END) AS ConNo,
                       SUM(TongTien) AS TongPhatSinh
                FROM HoaDon
                WHERE Nam = @Nam
                GROUP BY Thang
                ORDER BY Thang";

            return DataProvider.Instance.ExecuteQuery(query, new SqlParameter("@Nam", nam));
        }
    }
}
