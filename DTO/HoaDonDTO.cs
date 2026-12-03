using System;

namespace QuanLyKTX.DTO
{
    public class HoaDonDTO
    {
        public int MaHD { get; set; }
        public string MaSV { get; set; }
        public string MaPhong { get; set; }
        public int Thang { get; set; }
        public int Nam { get; set; }
        public decimal ChiSoDien_Cu { get; set; }
        public decimal ChiSoDien_Moi { get; set; }
        public decimal ChiSoNuoc_Cu { get; set; }
        public decimal ChiSoNuoc_Moi { get; set; }
        public decimal DonGiaDien { get; set; } = 3500m;
        public decimal DonGiaNuoc { get; set; } = 15000m;
        public decimal TienPhong { get; set; }
        public decimal TienDien { get; set; }
        public decimal TienNuoc { get; set; }
        public decimal TongTien { get; set; }
        public DateTime NgayLap { get; set; }
        public string TrangThaiTT { get; set; } // "Đã thu" | "Còn nợ"
        public DateTime? NgayThanhToan { get; set; }

        public void TinhTien()
        {
            TienDien = (ChiSoDien_Moi - ChiSoDien_Cu) * DonGiaDien;
            TienNuoc = (ChiSoNuoc_Moi - ChiSoNuoc_Cu) * DonGiaNuoc;
            TongTien = TienPhong + TienDien + TienNuoc;
        }
    }
}
