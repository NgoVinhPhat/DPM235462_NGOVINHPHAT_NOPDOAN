using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class ChiTietHoaDon_BUS
    {
        public static bool Them(ChiTietHoaDon_DTO cthd)
        {
            return ChiTietHoaDon_DAO.ThemChiTietHD(cthd);
        }

        public static DataTable LayDS(string maHD)
        {
            return ChiTietHoaDon_DAO.LayDSTheoMa(maHD);
        }
        public static DataTable LayLichSu()
        {
            // Gọi hàm DAO vừa sửa ở trên
            return ChiTietHoaDon_DAO.LayLichSu();
        }
        public static bool LuuChiTiet(string maHD, string maCT, int sl, double gia)
        {
            return DAO.ChiTietHoaDon_DAO.LuuChiTiet(maHD, maCT, sl, gia);
        }
        public static DataTable LayLichSuDayDu()
        {
            // Câu SQL này sẽ lấy đầy đủ thông tin để vừa hiện lên bảng, vừa làm Report
            string sql = @"SELECT h.MaHD, h.NgayLap, s.TenSP AS TenGiay, cts.Size, 
                          ct.SoLuong, ct.DonGia, (ct.SoLuong * ct.DonGia) AS ThanhTien
                   FROM HoaDon h
                   JOIN ChiTietHoaDon ct ON h.MaHD = ct.MaHD
                   JOIN ChiTietSanPham cts ON ct.MaCTSP = cts.MaCTSP
                   JOIN SanPham s ON cts.MaSP = s.MaSP
                   ORDER BY h.NgayLap DESC";
            return DataProvider.Instance.ExecuteQuery(sql); // Thay bằng hàm gọi DataTable của bạn
        }
    }
}
