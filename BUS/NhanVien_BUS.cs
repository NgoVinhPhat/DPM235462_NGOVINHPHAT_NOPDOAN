using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class NhanVien_BUS
    {
        //Lấy DS nhân viên
        public static List<NhanVien_DTO> LayDSNhanVien()
        {
            return NhanVien_DAO.LayDSNhanVien();
        }
        public static bool ThemNhanVien(NhanVien_DTO nv)
        {
            try
            {
                return NhanVien_DAO.ThemNhanVien(nv);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public static List<NhanVien_DTO> TimNhanVienTheoTen(string ten)
        {
            return NhanVien_DAO.TimNhanVienTheoTen(ten);
        }
        public static bool XoaNhanVien(string ma)
        {
            return NhanVien_DAO.XoaNhanVien(ma);
        }
        public static bool SuaNhanVien(NhanVien_DTO nv, out string Mess)
        {
            if (nv.SHoLot == "" || nv.STen == "" || nv.SMaNV == "")
            {
                Mess = "Mã không được bỏ trống";
                return false;
            }
            if (NhanVien_DAO.SuaNhanVien(nv))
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
