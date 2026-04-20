using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class BaoCao_DAO
    {
        public static DataTable LayDuLieuBaoCao()
        {
            // Truy vấn JOIN các bảng để lấy thông tin chi tiết lịch sử
            string sql = @"SELECT h.MaHD, h.NgayLap, s.TenSP AS TenGiay, cts.Size, 
                                  ct.SoLuong, ct.DonGia, (ct.SoLuong * ct.DonGia) AS ThanhTien
                           FROM HoaDon h
                           JOIN ChiTietHoaDon ct ON h.MaHD = ct.MaHD
                           JOIN ChiTietSanPham cts ON ct.MaCTSP = cts.MaCTSP
                           JOIN SanPham s ON cts.MaSP = s.MaSP
                           ORDER BY h.NgayLap DESC";
            return DataProvider.Instance.ExecuteQuery(sql);
        }
        public static DataTable LocBaoCaoTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            // Định dạng ngày về chuỗi yyyy-MM-dd để SQL không bị nhầm lẫn
            string sTuNgay = tuNgay.ToString("yyyy-MM-dd 00:00:00");
            string sDenNgay = denNgay.ToString("yyyy-MM-dd 23:59:59");

            string sql = $@"SELECT h.MaHD, h.NgayLap, s.TenSP AS TenGiay, cts.Size, 
                          ct.SoLuong, ct.DonGia, (ct.SoLuong * ct.DonGia) AS ThanhTien
                   FROM HoaDon h
                   JOIN ChiTietHoaDon ct ON h.MaHD = ct.MaHD
                   JOIN ChiTietSanPham cts ON ct.MaCTSP = cts.MaCTSP
                   JOIN SanPham s ON cts.MaSP = s.MaSP
                   WHERE h.NgayLap >= '{sTuNgay}' AND h.NgayLap <= '{sDenNgay}'
                   ORDER BY h.NgayLap DESC";

            // Gọi hàm truy vấn DataTable thông thường của bạn (không truyền parameter)
            return DataProvider.Instance.ExecuteQuery(sql);
        }
    }
}
