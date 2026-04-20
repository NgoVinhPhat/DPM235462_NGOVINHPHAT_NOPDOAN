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
    public class NhaCungCap_DAO
    {
        // 1. Lấy danh sách tất cả nhà cung cấp
        public static List<NhaCungCap_DTO> LayDSNhaCungCap()
        {
            string sTruyVan = "SELECT * FROM NhaCungCap";
            SqlConnection con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);

            if (dt == null || dt.Rows.Count == 0) return null;

            List<NhaCungCap_DTO> lstNCC = new List<NhaCungCap_DTO>();
            foreach (DataRow dr in dt.Rows)
            {
                NhaCungCap_DTO ncc = new NhaCungCap_DTO();
                ncc.SMaNCC = dr["MaNCC"].ToString();
                ncc.STenNCC = dr["TenNCC"].ToString();
                ncc.SSDT = dr["SDT"].ToString();
                ncc.SDiaChi = dr["DiaChi"].ToString();
                lstNCC.Add(ncc);
            }
            DataProvider.DongKetNoi(con);
            return lstNCC;
        }

        // 2. Thêm nhà cung cấp mới
        public static bool ThemNhaCungCap(NhaCungCap_DTO ncc)
        {
            // ĐÃ SỬA: Thêm (MaNCC, TenNCC, DiaChi, SDT) để chỉ định rõ cột. 
            // Đảo ncc.SDiaChi đứng trước ({2}), ncc.SSDT đứng sau ({3}).
            string sTruyVan = string.Format(
                @"INSERT INTO NhaCungCap (MaNCC, TenNCC, DiaChi, SDT) VALUES ('{0}', N'{1}', N'{2}', '{3}')",
                ncc.SMaNCC, ncc.STenNCC, ncc.SDiaChi, ncc.SSDT);

            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // 3. Xóa nhà cung cấp
        public static bool XoaNhaCungCap(string maNCC)
        {
            string sTruyVan = string.Format("DELETE FROM NhaCungCap WHERE MaNCC = '{0}'", maNCC);
            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // 4. Sửa nhà cung cấp
        public static bool SuaNhaCungCap(NhaCungCap_DTO ncc)
        {
            string sTruyVan = string.Format(@"UPDATE NhaCungCap SET TenNCC = N'{0}', SDT = '{1}', DiaChi = N'{2}' WHERE MaNCC = '{3}'",
                                            ncc.STenNCC, ncc.SSDT, ncc.SDiaChi, ncc.SMaNCC);
            SqlConnection con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        public static List<NhaCungCap_DTO> TimNhaCungCapTheoTen(string ten)
        {
            // Dùng N'%{0}%' để hỗ trợ tìm tiếng Việt có dấu
            string sTruyVan = string.Format("SELECT * FROM NhaCungCap WHERE TenNCC LIKE N'%{0}%'", ten);
            SqlConnection con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            List<NhaCungCap_DTO> lstNhaCungCap = new List<NhaCungCap_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                NhaCungCap_DTO ncc = new NhaCungCap_DTO();
                ncc.SMaNCC = dt.Rows[i]["MaNCC"].ToString();
                ncc.STenNCC = dt.Rows[i]["TenNCC"].ToString();
                ncc.SDiaChi = dt.Rows[i]["DiaChi"].ToString();
                ncc.SSDT = dt.Rows[i]["SDT"].ToString();

                lstNhaCungCap.Add(ncc);
            }
            DataProvider.DongKetNoi(con);
            return lstNhaCungCap;
        }

    }  

}
