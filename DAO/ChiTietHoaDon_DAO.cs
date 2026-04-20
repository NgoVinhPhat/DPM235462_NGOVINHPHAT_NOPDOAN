using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class ChiTietHoaDon_DAO
    {
        public static bool ThemChiTietHD(ChiTietHoaDon_DTO cthd)
        {
            
            string sTruyVan = string.Format(@"INSERT INTO ChiTietHoaDon(MaHD, MaCTSP, SoLuong, DonGia) 
                                     VALUES('{0}', '{1}', {2}, {3})",
                                             cthd.SMaHD, cthd.SMaCTSP, cthd.ISoLuong,
                                             cthd.DDonGia.ToString().Replace(",", ".")); 

            using (SqlConnection con = DataProvider.MoKetNoi())
            {
                return DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            }
        }

        // Hàm lấy danh sách chi tiết của một hóa đơn (dùng để xem lại lịch sử)
        public static DataTable LayDSTheoMa(string maHD)
        {
            string sTruyVan = string.Format("SELECT * FROM ChiTietHoaDon WHERE MaHD = '{0}'", maHD);
            return DataProvider.TruyVanLayDuLieu(sTruyVan, DataProvider.MoKetNoi());
        }
        public static DataTable LayLichSu()
        {
            // Sử dụng LEFT JOIN để đảm bảo hóa đơn luôn hiện ra 
            // ngay cả khi các bảng liên quan chưa kịp cập nhật
            string sql = @"SELECT 
                        h.MaHD, 
                        h.NgayLap, 
                        s.TenSP AS TenGiay, 
                        cts.Size, 
                        ct.SoLuong, 
                        ct.DonGia, 
                        (ct.SoLuong * ct.DonGia) AS ThanhTien
                   FROM HoaDon h
                   INNER JOIN ChiTietHoaDon ct ON h.MaHD = ct.MaHD
                   LEFT JOIN ChiTietSanPham cts ON ct.MaCTSP = cts.MaCTSP
                   LEFT JOIN SanPham s ON cts.MaSP = s.MaSP
                   ORDER BY h.NgayLap DESC";

            return DataProvider.Instance.ExecuteQuery(sql);
        }
        public static bool LuuChiTiet(string maHD, string maCT, int sl, double gia)
        {
            string sql = string.Format("INSERT INTO ChiTietHoaDon VALUES ('{0}', '{1}', {2}, {3})", maHD, maCT, sl, gia);
            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

    }
}
