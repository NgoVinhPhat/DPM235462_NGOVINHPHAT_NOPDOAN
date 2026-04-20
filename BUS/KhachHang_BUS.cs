using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class KhachHang_BUS
    {
        public static List<KhachHang_DTO> LayDSKhachHang()
        {
            return KhachHang_DAO.LayDSKhachHang();
        }
        public static bool ThemKhachHang(KhachHang_DTO kh)
        {
            return KhachHang_DAO.ThemKhachHang(kh);
        }
        public static List<KhachHang_DTO> TimKhachHangTheoTen(string ten)
        {
            return KhachHang_DAO.TimKhachHangTheoTen(ten);
        }
        public static bool XoaKhachHang(string ma)
        {
            return KhachHang_DAO.XoaKhachHang(ma);
        }
        public static bool SuaKhachHang(KhachHang_DTO kh, out string Mess)
        {
            if (kh.STenKH == "" || kh.SSDT == "" || kh.SMaKH == "")
            {
                Mess = "Mã không được bỏ trống";
                return false;
            }
            if (KhachHang_DAO.SuaKhachHang(kh))
            {
                Mess = "Sửa thành công";
                return true;
            }
            else
            {
                Mess = "Sửa thất bại";
                return false;
            }
        }

    }
}
