using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class PhieuNhap_DAO
    {
        static SqlConnection con;

        public static List<PhieuNhap_DTO> LayDSPhieuNhap()
        {
            string sTruyVan = "select * from PhieuNhap";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);

            if (dt == null || dt.Rows.Count == 0)
            {
                return null;
            }

            List<PhieuNhap_DTO> lstPhieuNhap = new List<PhieuNhap_DTO>();
            foreach (DataRow dr in dt.Rows)
            {
                PhieuNhap_DTO pn = new PhieuNhap_DTO();
                pn.SMaPN = dr["MaPN"].ToString();
                pn.DtNgayNhap = DateTime.Parse(dr["NgayNhap"].ToString());
                pn.SMaNCC = dr["MaNCC"].ToString();
                pn.SMaNV = dr["MaNV"].ToString();
                // Dùng decimal.Parse an toàn hơn cho tiền tệ
                pn.DTongTien = decimal.Parse(dr["TongTien"].ToString());

                lstPhieuNhap.Add(pn);
            }
            DataProvider.DongKetNoi(con);
            return lstPhieuNhap;
        }

        public static bool ThemPhieuNhap(PhieuNhap_DTO pn)
        {
            try
            {
                // Lưu ý: Thứ tự các cột trong Database phải đúng: MaPN, NgayNhap, MaNCC, MaNV, TongTien
                string sTruyVan = string.Format(@"insert into PhieuNhap values
                        ('{0}', '{1}', '{2}', '{3}', {4})",
                        pn.SMaPN,
                        pn.DtNgayNhap.ToString("yyyy-MM-dd"),
                        pn.SMaNCC,
                        pn.SMaNV,
                        pn.DTongTien.ToString().Replace(",", ".")); // Chuyển dấu phẩy thành dấu chấm cho SQL

                con = DataProvider.MoKetNoi();
                bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
                DataProvider.DongKetNoi(con);
                return kq;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool XoaPhieuNhap(string ma)
        {
            string sTruyVan = string.Format("delete from PhieuNhap where MaPN='{0}'", ma);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool SuaPhieuNhap(PhieuNhap_DTO pn)
        {
            try
            {
                // LỖI CŨ: Bạn thừa một dấu phẩy trước chữ "where" và gán MaPN sai chỗ
                // SỬA LẠI:
                string sTruyVan = string.Format(@"update PhieuNhap set NgayNhap='{0}', MaNCC='{1}', MaNV='{2}', TongTien={3} where MaPN='{4}'",
                                    pn.DtNgayNhap.ToString("yyyy-MM-dd"),
                                    pn.SMaNCC,
                                    pn.SMaNV,
                                    pn.DTongTien.ToString().Replace(",", "."),
                                    pn.SMaPN);

                con = DataProvider.MoKetNoi();
                bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
                DataProvider.DongKetNoi(con);
                return kq;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}