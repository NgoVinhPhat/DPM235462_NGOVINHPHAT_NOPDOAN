using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAO.SanPham_DAO;
namespace DAO
{
    public class SanPham_DAO
    {
        static SqlConnection con;
        public static List<SanPham_DTO> LayDSSanPham()
        {
            string sTruyVan = "select * from SanPham";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            List<SanPham_DTO> lstSanPham = new List<DTO.SanPham_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                SanPham_DTO sp = new SanPham_DTO();
                sp.SMaSP = dt.Rows[i]["MaSp"].ToString();
                sp.STenSP = dt.Rows[i]["TenSP"].ToString();
                sp.SPhanLoai = dt.Rows[i]["PhanLoai"].ToString();
                sp.DGiaBan = Convert.ToDecimal(dt.Rows[i]["GiaBan"]);
                sp.SMoTa = dt.Rows[i]["MoTa"].ToString();
                lstSanPham.Add(sp);
            }
            DataProvider.DongKetNoi(con);
            return lstSanPham;
        }
        public static bool ThemSanPham(SanPham_DTO sp)
        {
            string sTruyVan = string.Format(@"insert into SanPham values('{0}', N'{1}', N'{2}', {3}, N'{4}')",
                sp.SMaSP,
                sp.STenSP,
                sp.SPhanLoai,
                sp.DGiaBan,
                sp.SMoTa);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        public static bool XoaSanPham(string ma)
        {
            string sTruyVan = string.Format("delete from SanPham where masp='{0}'", ma);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        public static bool SuaSanPham(SanPham_DTO sp)
        {
            string sTruyVan = string.Format(@"update SanPham set TenSP=N'{0}', PhanLoai=N'{1}', GiaBan={2}, MoTa=N'{3}' where MaSP='{4}'",
                 sp.STenSP,
                 sp.SPhanLoai,
                 sp.DGiaBan,
                 sp.SMoTa,
                 sp.SMaSP);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        public static List<SanPham_DTO> TimSanPhamTheoTen(string ten)
        {
            string sTruyVan = string.Format("select * from SanPham where TenSP like N'%{0}%'", ten);
            SqlConnection con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);

            if (dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con); // Nhớ đóng kết nối trước khi return
                return null;
            }

            List<SanPham_DTO> lstSanPham = new List<SanPham_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                SanPham_DTO sp = new SanPham_DTO();
                sp.SMaSP = dt.Rows[i]["MaSP"].ToString();
                sp.STenSP = dt.Rows[i]["TenSP"].ToString();
                sp.SPhanLoai = dt.Rows[i]["PhanLoai"].ToString();
                sp.DGiaBan = Convert.ToDecimal(dt.Rows[i]["GiaBan"]);
                sp.SMoTa = dt.Rows[i]["MoTa"].ToString();

                lstSanPham.Add(sp);
            }

            DataProvider.DongKetNoi(con);
            return lstSanPham;
        }
        // Trong lớp SanPhamDAO hoặc tương đương
        public static bool KiemTraSanPhamTonTai(string maSP)
        {
            // Sử dụng hàm TruyVanLayDuLieu có sẵn trong DataProvider của bạn
            string sTruyVan = string.Format("select * from SanPham where MaSP = '{0}'", maSP);
            SqlConnection con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            bool tonTai = dt.Rows.Count > 0;
            DataProvider.DongKetNoi(con);
            return tonTai;
        }

        public static bool ThemNhanhSanPham(string maSP, string tenSP)
        {
            // Cấu trúc bảng: MaSP, TenSP, PhanLoai, GiaBan, MoTa
            string sTruyVan = string.Format(@"insert into SanPham values('{0}', N'{1}', N'', 0, N'')", maSP, tenSP);
            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

    }
}
