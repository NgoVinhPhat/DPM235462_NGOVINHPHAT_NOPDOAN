using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAO.NhanVien_DAO;
using DTO;

namespace DAO
{
    public class NhanVien_DAO
    {
        static SqlConnection con;
        // Lấy danh sách tất cả nhân viên
        public static List<NhanVien_DTO> LayDSNhanVien()
        {

            string sTruyVan = "select * from NhanVien";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            List<NhanVien_DTO> lstNhanVien = new List<DTO.NhanVien_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                NhanVien_DTO nv = new NhanVien_DTO();
                nv.SMaNV = dt.Rows[i]["MaNV"].ToString(); // Dùng đúng tên cột trong DB
                nv.SHoLot = dt.Rows[i]["HoLot"].ToString();
                nv.STen = dt.Rows[i]["Ten"].ToString();
                nv.SSDT = dt.Rows[i]["SDT"].ToString();
                nv.SQueQuan = dt.Rows[i]["QueQuan"].ToString();
                nv.DtNgaySinh = DateTime.Parse(dt.Rows[i]["NgaySinh"].ToString());
                lstNhanVien.Add(nv);
            }
            DataProvider.DongKetNoi(con);
            return lstNhanVien;
        }


        public static bool ThemNhanVien(NhanVien_DTO nv)
        {
            try
            {
                string sTruyVan = string.Format(@"insert into NhanVien values
                        ('{0}', N'{1}', N'{2}', '{3}', '{4}','{5}')", nv.SMaNV, nv.SHoLot, nv.STen, nv.DtNgaySinh.ToString("yyyy-MM-dd"), nv.SSDT, nv.SQueQuan);
                con = DataProvider.MoKetNoi();
                bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
                DataProvider.DongKetNoi(con);
                return kq;
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public static bool XoaNhanVien(string ma)
        {
            string sTruyVan = string.Format("delete from NhanVien where manv='{0}'", ma);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        public static bool SuaNhanVien(NhanVien_DTO nv)
        {
            string sTruyVan = string.Format(@"update NhanVien set HoLot=N'{0}', Ten=N'{1}', QueQuan='{2}', SDT='{3}',NgaySinh='{4}'  where MaNV='{5}'", nv.SHoLot, nv.STen, nv.SQueQuan, nv.SSDT, nv.DtNgaySinh.ToString("yyyy-MM-dd"), nv.SMaNV);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        public static List<NhanVien_DTO> TimNhanVienTheoTen(string ten)
        {
            string sTruyVan = string.Format("select * from NhanVien where Ten like N'%{0}%'", ten);
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            List<NhanVien_DTO> lstNhanVien = new List<NhanVien_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                NhanVien_DTO nv = new NhanVien_DTO();
                nv.SMaNV = dt.Rows[i]["MaNV"].ToString(); // Dùng đúng tên cột trong DB
                nv.SHoLot = dt.Rows[i]["HoLot"].ToString();
                nv.STen = dt.Rows[i]["Ten"].ToString();
                nv.SSDT = dt.Rows[i]["SDT"].ToString();
                nv.SQueQuan = dt.Rows[i]["QueQuan"].ToString();
                nv.DtNgaySinh = DateTime.Parse(dt.Rows[i]["NgaySinh"].ToString());

                lstNhanVien.Add(nv);
            }
            DataProvider.DongKetNoi(con);
            return lstNhanVien;
        }
    }
}
