using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAO
{
    public class KhachHang_DAO
    {
        static SqlConnection con;

        public static List<KhachHang_DTO> LayDSKhachHang()
        {
            string sTruyVan = "select * from KhachHang";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);

            if (dt == null || dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con);
                return null;
            }

            List<KhachHang_DTO> lstKhachHang = new List<KhachHang_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                KhachHang_DTO kh = new KhachHang_DTO();
                kh.SMaKH = dt.Rows[i]["MaKH"].ToString();
                kh.STenKH = dt.Rows[i]["TenKH"].ToString();
                kh.SSDT = dt.Rows[i]["SDT"].ToString();

                // KIỂM TRA CỘT ĐỊA CHỈ TRƯỚC KHI GÁN ĐỂ TRÁNH LỖI CRASH
                if (dt.Columns.Contains("DiaChi"))
                {
                    kh.SDiaChi = dt.Rows[i]["DiaChi"].ToString();
                }
                else
                {
                    kh.SDiaChi = ""; // Hoặc gán giá trị mặc định nếu database thiếu cột
                }

                lstKhachHang.Add(kh);
            }
            DataProvider.DongKetNoi(con);
            return lstKhachHang;
        }

        public static bool ThemKhachHang(KhachHang_DTO kh)
        {
            // Thêm chữ N trước các chuỗi tiếng Việt để không bị lỗi dấu ???
            string sTruyVan = string.Format(@"insert into KhachHang values('{0}', N'{1}', '{2}', N'{3}')",
                                            kh.SMaKH, kh.STenKH, kh.SSDT, kh.SDiaChi);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool XoaKhachHang(string ma)
        {
            string sTruyVan = string.Format("delete from KhachHang where MaKH='{0}'", ma);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool SuaKhachHang(KhachHang_DTO kh)
        {
            // Sửa lại thứ tự và thêm N cho tiếng Việt
            string sTruyVan = string.Format(@"update KhachHang set TenKH=N'{0}', SDT='{1}', DiaChi=N'{2}' where MaKH='{3}'",
                                            kh.STenKH, kh.SSDT, kh.SDiaChi, kh.SMaKH);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static List<KhachHang_DTO> TimKhachHangTheoTen(string ten)
        {
            string sTruyVan = string.Format("select * from KhachHang where TenKH like N'%{0}%'", ten);
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);

            if (dt == null || dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con);
                return null;
            }

            List<KhachHang_DTO> lstKhachHang = new List<KhachHang_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                KhachHang_DTO kh = new KhachHang_DTO();
                kh.SMaKH = dt.Rows[i]["MaKH"].ToString();
                kh.STenKH = dt.Rows[i]["TenKH"].ToString();
                kh.SSDT = dt.Rows[i]["SDT"].ToString();

                if (dt.Columns.Contains("DiaChi"))
                {
                    kh.SDiaChi = dt.Rows[i]["DiaChi"].ToString();
                }

                lstKhachHang.Add(kh);
            }
            DataProvider.DongKetNoi(con);
            return lstKhachHang;
        }
    }
}