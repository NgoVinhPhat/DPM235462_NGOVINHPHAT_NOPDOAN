using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAO
{
    public class ChiTietSanPham_DAO
    {
        // Lấy toàn bộ danh sách chi tiết (Quản lý kho)
        public static DataTable LayDSChiTietSP()
        {
            string sql = "SELECT * FROM ChiTietSanPham";
            using (SqlConnection con = DataProvider.MoKetNoi())
            {
                return DataProvider.TruyVanLayDuLieu(sql, con);
            }
        }

        // Lấy danh sách đầy đủ Tên SP và Giá (Dùng để bán hàng)
        public static DataTable LayDSChiTietDeBan()
        {
            string sql = @"SELECT ct.MaCTSP, sp.TenSP, ct.Size, ct.MauSac, sp.GiaBan, ct.SoLuongTon 
                       FROM ChiTietSanPham ct 
                       JOIN SanPham sp ON ct.MaSP = sp.MaSP";
            using (SqlConnection con = DataProvider.MoKetNoi())
            {
                return DataProvider.TruyVanLayDuLieu(sql, con);
            }
        }

        // Hàm cập nhật tồn kho (Dùng chung cho cả cộng và trừ)
        public static bool CapNhatTonKho(string maCTSP, int soLuongThayDoi)
        {
            string sql = string.Format("UPDATE ChiTietSanPham SET SoLuongTon = SoLuongTon + ({0}) WHERE MaCTSP = '{1}'",
                                        soLuongThayDoi, maCTSP);
            using (SqlConnection con = DataProvider.MoKetNoi())
            {
                return DataProvider.TruyVanKhongLayDuLieu(sql, con);
            }
        }

        // Hàm trừ tồn kho (Bán hàng)
        public static bool TruTonKho(string maCT, int slMua)
        {
            string sql = string.Format("UPDATE ChiTietSanPham SET SoLuongTon = SoLuongTon - {0} WHERE MaCTSP = '{1}'", slMua, maCT);
            using (SqlConnection con = DataProvider.MoKetNoi())
            {
                return DataProvider.TruyVanKhongLayDuLieu(sql, con);
            }
        }

        // Thêm mới biến thể
        public static bool ThemChiTietSP(string ma, string maSP, int size, string mau, int ton)
        {
            // Thêm N trước dấu nháy đơn của Màu sắc để hỗ trợ tiếng Việt có dấu
            string sql = string.Format("INSERT INTO ChiTietSanPham VALUES ('{0}', '{1}', {2}, N'{3}', {4})",
                                        ma, maSP, size, mau, ton);
            using (SqlConnection con = DataProvider.MoKetNoi())
            {
                return DataProvider.TruyVanKhongLayDuLieu(sql, con);
            }
        }

        // Sửa thông tin
        public static bool SuaChiTietSP(string ma, string maSP, int size, string mau, int ton)
        {
            string sql = string.Format("UPDATE ChiTietSanPham SET MaSP='{1}', Size={2}, MauSac=N'{3}', SoLuongTon={4} WHERE MaCTSP='{0}'",
                                        ma, maSP, size, mau, ton);
            using (SqlConnection con = DataProvider.MoKetNoi())
            {
                return DataProvider.TruyVanKhongLayDuLieu(sql, con);
            }
        }

        // Xóa
        public static bool XoaChiTietSP(string ma)
        {
            string sql = string.Format("DELETE FROM ChiTietSanPham WHERE MaCTSP='{0}'", ma);
            using (SqlConnection con = DataProvider.MoKetNoi())
            {
                return DataProvider.TruyVanKhongLayDuLieu(sql, con);
            }
        }

        // Tự động sinh mã mới CT...
        public static string TaoMaMoi()
        {
            string sql = "SELECT MAX(MaCTSP) FROM ChiTietSanPham";
            using (SqlConnection con = DataProvider.MoKetNoi())
            {
                DataTable dt = DataProvider.TruyVanLayDuLieu(sql, con);
                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    string maMax = dt.Rows[0][0].ToString();
                    // Tách phần số ra khỏi chữ "CT"
                    int so = int.Parse(maMax.Replace("CT", "")) + 1;
                    return "CT" + so.ToString("D2"); // D2 giúp tạo mã như CT01, CT09, CT10...
                }
                return "CT01";
            }
        }
        public static DataTable TimKiemTheoTen(string ten)
        {
            string sql = string.Format(@"SELECT ct.MaCTSP, sp.TenSP, ct.Size, ct.MauSac, sp.GiaBan, ct.SoLuongTon 
                                 FROM ChiTietSanPham ct 
                                 JOIN SanPham sp ON ct.MaSP = sp.MaSP 
                                 WHERE sp.TenSP LIKE N'%{0}%'", ten);

            using (SqlConnection con = DataProvider.MoKetNoi())
            {
                return DataProvider.TruyVanLayDuLieu(sql, con);
            }
        }
    }
}