using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class SanPham_BUS
    {
        public static List<SanPham_DTO> LayDSSanPham()
    {
        // Phải gọi đến lớp DAO, không phải lớp DTO
        return SanPham_DAO.LayDSSanPham(); 
    }
        public static bool ThemSanPham(SanPham_DTO sp)
        {
            return SanPham_DAO.ThemSanPham(sp);
        }
        public static List<SanPham_DTO> TimSanPhamTheoTen(string ten)
        {
            return SanPham_DAO.TimSanPhamTheoTen(ten);
        }
        public static bool XoaSanPham(string ma)
        {
            return SanPham_DAO.XoaSanPham(ma);
        }
        public static bool SuaSanPham(SanPham_DTO sp, out string Mess)
        {
            if (sp.STenSP == "" || sp.SMaSP == "" )
            {
                Mess = "Mã không được bỏ trống";
                return false;
            }
            if (SanPham_DAO.SuaSanPham(sp))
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

