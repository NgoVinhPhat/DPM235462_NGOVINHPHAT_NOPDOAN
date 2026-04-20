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
    public class HoaDon_DAO
    {
            // 1. Hàm lấy danh sách hóa đơn (để hiển thị lên các bảng quản lý nếu cần)
            public static DataTable LayDSHoaDon()
            {
                string sTruyVan = "SELECT * FROM HoaDon";
                SqlConnection con = DataProvider.MoKetNoi();
                DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
                DataProvider.DongKetNoi(con);
                return dt;
            }

            // 2. Hàm THÊM Hóa đơn (Dùng khi nhấn nút Thanh toán)
            public static bool ThemHoaDon(HoaDon_DTO hd)
            {
                // Lưu ý: NgayLap dùng ToString để định dạng chuẩn SQL yyyy-MM-dd
                // TongTien là kiểu số nên không dùng nháy đơn
                string sTruyVan = string.Format(@"INSERT INTO HoaDon VALUES('{0}', '{1}', '{2}', '{3}', {4})",
                    hd.SMaHD,
                    hd.DNgayLap.ToString("yyyy-MM-dd HH:mm:ss"),
                    hd.SMaKH,
                    hd.SMaNV,
                    hd.DTongTien);

                SqlConnection con = DataProvider.MoKetNoi();
                bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
                DataProvider.DongKetNoi(con);
                return kq;
            }

            // 3. Hàm kiểm tra mã trùng (Tránh lỗi khi nhập trùng Mã HD)
            public static bool KiemTraMaTrung(string maHD)
            {
                string sTruyVan = string.Format("SELECT COUNT(*) FROM HoaDon WHERE MaHD = '{0}'", maHD);
                SqlConnection con = DataProvider.MoKetNoi();
                // Thực thi trả về số lượng dòng tìm thấy
                int kq = (int)DataProvider.TruyVanLayDuLieu(sTruyVan, con).Rows.Count;
                // Lưu ý: Tùy DataProvider của bạn mà cách lấy Count này có thể khác một chút
                DataProvider.DongKetNoi(con);
                return kq > 0;
            }
        public static bool LuuHoaDon(string maHD, DateTime ngay, string maKH, string maNV, double tong)
        {
            // Cách 1: Sử dụng string.Format (Đồng bộ với các hàm khác trong DAO của bạn)
            string sql = string.Format(@"INSERT INTO HoaDon (MaHD, NgayLap, MaKH, MaNV, TongTien) 
                                 VALUES ('{0}', '{1}', '{2}', '{3}', {4})",
                                         maHD,
                                         ngay.ToString("yyyy-MM-dd HH:mm:ss"),
                                         maKH,
                                         maNV,
                                         tong);

            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        public static string LayMaHDLonNhat()
        {
            // Lấy mã hóa đơn có số thứ tự lớn nhất
            string sql = "SELECT TOP 1 MaHD FROM HoaDon ORDER BY MaHD DESC";
            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString(); // Trả về ví dụ: "HD_02"
            }
            return ""; // Chưa có hóa đơn nào
        }
        public static bool XoaHoaDon(string maHD)
        {
            // Xóa chi tiết trước, sau đó xóa hóa đơn chính
            string sTruyVan = string.Format("DELETE FROM ChiTietHoaDon WHERE MaHD = '{0}'; DELETE FROM HoaDon WHERE MaHD = '{0}';", maHD);
            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        public static DataTable TimKiemTheoKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            string sTu = tuNgay.ToString("yyyy-MM-dd");
            string sDen = denNgay.ToString("yyyy-MM-dd");

            // Sử dụng công thức tính cho ThanhTien nếu trong DB không có cột này
            string sTruyVan = string.Format(
                "SELECT h.MaHD, h.NgayLap, s.TenSP, c.Size, c.SoLuong, c.DonGia, (c.SoLuong * c.DonGia) AS ThanhTien " +
                "FROM HoaDon h " +
                "JOIN ChiTietHoaDon c ON h.MaHD = c.MaHD " +
                "JOIN SanPham s ON c.MaSP = s.MaSP " +
                "WHERE CONVERT(date, h.NgayLap) BETWEEN '{0}' AND '{1}'", sTu, sDen);

            SqlConnection con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return dt;
        }
    }
    
}
