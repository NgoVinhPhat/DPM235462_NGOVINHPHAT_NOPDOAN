using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class ChiTietPhieuNhap_DAO
    {
        static SqlConnection con;

        // 1. Lấy toàn bộ danh sách chi tiết phiếu nhập
        public static List<ChiTietPhieuNhap_DTO> LayDSChiTietPhieuNhap()
        {
            string sTruyVan = "SELECT * FROM ChiTietPhieuNhap";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);

            if (dt == null || dt.Rows.Count == 0) return null;

            List<ChiTietPhieuNhap_DTO> lst = new List<ChiTietPhieuNhap_DTO>();
            foreach (DataRow dr in dt.Rows)
            {
                lst.Add(new ChiTietPhieuNhap_DTO
                {
                    SMaPN = dr["MaPN"].ToString(),
                    //SMaCTSP = dr["MaCTSP"].ToString(),
                    ISoLuongNhap = int.Parse(dr["SoLuongNhap"].ToString()),
                    DGiaNhap = decimal.Parse(dr["GiaNhap"].ToString())
                });
            }
            DataProvider.DongKetNoi(con);
            return lst;
        }

        // 2. Lấy danh sách chi tiết theo MÃ PHIẾU (Dùng để hiển thị lên GridView form con)
        public static List<ChiTietPhieuNhap_DTO> LayDSChiTietTheoMa(string maPN)
        {
            // Truy vấn lọc theo MaPN khớp với Database QLCH của bạn
            string sTruyVan = string.Format("SELECT * FROM ChiTietPhieuNhap WHERE MaPN = '{0}'", maPN);
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);

            if (dt == null || dt.Rows.Count == 0)
            {
                DataProvider.DongKetNoi(con);
                return null;
            }

            List<ChiTietPhieuNhap_DTO> lst = new List<ChiTietPhieuNhap_DTO>();
            foreach (DataRow dr in dt.Rows)
            {
                ChiTietPhieuNhap_DTO ctpn = new ChiTietPhieuNhap_DTO();
                ctpn.SMaPN = dr["MaPN"].ToString();
                //ctpn.SMaCTSP = dr["MaCTSP"].ToString();
                ctpn.ISoLuongNhap = int.Parse(dr["SoLuongNhap"].ToString());
                ctpn.DGiaNhap = decimal.Parse(dr["GiaNhap"].ToString());
                lst.Add(ctpn);
            }
            DataProvider.DongKetNoi(con);
            return lst;
        }

        // 3. Lưu chi tiết phiếu nhập mới vào Database
        public static bool LuuChiTietPhieuNhap(ChiTietPhieuNhap_DTO ctpn)
        {
            try
            {
                // Xử lý định dạng số thập phân để SQL không lỗi (thay dấu , thành dấu .)
                string giaNhapStr = ctpn.DGiaNhap.ToString().Replace(",", ".");

                // Câu lệnh INSERT vào bảng ChiTietPhieuNhap (MaPN, MaCTSP, SoLuongNhap, GiaNhap)
                string sTruyVan = string.Format(@"INSERT INTO ChiTietPhieuNhap VALUES ('{0}', '{1}', {2},{3})",
                        ctpn.SMaPN,ctpn.STenSP,  ctpn.ISoLuongNhap, giaNhapStr);

                con = DataProvider.MoKetNoi();
                bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
                DataProvider.DongKetNoi(con);
                return kq;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open) DataProvider.DongKetNoi(con);
                return false;
            }
        }
    }
}