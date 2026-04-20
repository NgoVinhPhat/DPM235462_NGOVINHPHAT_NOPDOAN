using DTO;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class DangNhap_DAO
    {
        public static DangNhap_DTO KiemTraDangNhap(string user, string pass)
        {
            // 1. ĐÃ SỬA: Dùng lệnh JOIN để lấy cột TenQuyen (chứa chữ Admin, Staff)
            string sTruyVan = string.Format(
                "SELECT tk.*, qh.TenQuyen " +
                "FROM TaiKhoan tk " +
                "JOIN QuyenHan qh ON tk.MaQuyen = qh.MaQuyen " +
                "WHERE tk.TenDangNhap = '{0}' AND tk.MatKhau = '{1}' AND tk.TrangThai = N'Hoạt động'",
                user, pass);

            SqlConnection con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);

            if (dt != null && dt.Rows.Count > 0)
            {
                DangNhap_DTO tk = new DangNhap_DTO();
                tk.TenDangNhap = dt.Rows[0]["TenDangNhap"].ToString();
                tk.MatKhau = dt.Rows[0]["MatKhau"].ToString();

                // 2. ĐÃ SỬA: Lấy TenQuyen (Chữ Admin/Staff) thay vì MaQuyen (số 1/2)
                tk.Quyen = dt.Rows[0]["TenQuyen"].ToString();
                tk.MaNV = dt.Rows[0]["MaNV"].ToString();

                DataProvider.DongKetNoi(con);
                return tk;
            }

            DataProvider.DongKetNoi(con);
            return null;
        }

        public static bool DoiMatKhau(string tenDN, string mkCu, string mkMoi)
        {
            // 3. ĐÃ SỬA: Cột trong CSDL của bạn tên là TenDangNhap, không phải TenDN
            string sTruyVan = string.Format(
                "UPDATE TaiKhoan SET MatKhau = '{0}' WHERE TenDangNhap = '{1}' AND MatKhau = '{2}'",
                mkMoi, tenDN, mkCu);

            SqlConnection con = DataProvider.MoKetNoi();
            try
            {
                bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
                DataProvider.DongKetNoi(con);
                return kq;
            }
            catch (Exception)
            {
                DataProvider.DongKetNoi(con);
                return false;
            }
        }
    }
}