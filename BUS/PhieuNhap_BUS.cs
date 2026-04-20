using DAO;
using DTO;
using System;
using System.Collections.Generic;

namespace BUS
{
    public class PhieuNhap_BUS
    {
        // 1. Lấy danh sách phiếu nhập
        public static List<PhieuNhap_DTO> LayDSPhieuNhap()
        {
            return PhieuNhap_DAO.LayDSPhieuNhap();
        }

        // 2. Thêm phiếu nhập (Bổ sung kiểm tra mã trống và trùng mã)
        public static bool ThemPhieuNhap(PhieuNhap_DTO pn, out string Mess)
        {
            // Kiểm tra rỗng
            if (string.IsNullOrEmpty(pn.SMaPN) || string.IsNullOrEmpty(pn.SMaNCC))
            {
                Mess = "Mã phiếu nhập và Mã nhà cung cấp không được để trống!";
                return false;
            }

            // Kiểm tra trùng mã (Nếu cần) - Bạn có thể viết thêm hàm KiemTraTrung bên DAO
            // Ở đây tạm thời gọi trực tiếp hàm Them từ DAO
            if (PhieuNhap_DAO.ThemPhieuNhap(pn))
            {
                Mess = "Thêm phiếu nhập thành công!";
                return true;
            }
            else
            {
                Mess = "Thêm thất bại! Có thể trùng mã phiếu nhập.";
                return false;
            }
        }

        // 3. Xóa phiếu nhập
        public static bool XoaPhieuNhap(string ma, out string Mess)
        {
            if (PhieuNhap_DAO.XoaPhieuNhap(ma))
            {
                Mess = "Xóa thành công!";
                return true;
            }
            else
            {
                Mess = "Xóa thất bại!";
                return false;
            }
        }

        // 4. Sửa phiếu nhập (Đã sửa lại logic Mess của bạn cho chuẩn)
        public static bool SuaPhieuNhap(PhieuNhap_DTO pn, out string Mess)
        {
            if (string.IsNullOrEmpty(pn.SMaPN))
            {
                Mess = "Mã phiếu nhập không được bỏ trống";
                return false;
            }

            if (PhieuNhap_DAO.SuaPhieuNhap(pn))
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