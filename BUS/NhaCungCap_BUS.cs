using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class NhaCungCap_BUS
    {
      
        
            public static List<NhaCungCap_DTO> LayDSNhaCungCap()
            {
                return NhaCungCap_DAO.LayDSNhaCungCap();
            }

            public static bool ThemNhaCungCap(NhaCungCap_DTO ncc)
            {
                // Có thể thêm kiểm tra mã nhà cung cấp không được để trống ở đây
                return NhaCungCap_DAO.ThemNhaCungCap(ncc);
            }

            public static bool XoaNhaCungCap(string maNCC)
            {
                return NhaCungCap_DAO.XoaNhaCungCap(maNCC);
            }

        public static bool SuaNhaCungCap(NhaCungCap_DTO ncc, out string Mess)
        {
            // Kiểm tra logic nếu cần
            if (string.IsNullOrEmpty(ncc.STenNCC))
            {
                Mess = "Tên nhà cung cấp không được để trống!";
                return false;
            }

            // Gọi xuống DAO
            bool kq = NhaCungCap_DAO.SuaNhaCungCap(ncc);
            if (kq)
            {
                Mess = "Cập nhật nhà cung cấp thành công!";
                return true;
            }
            else
            {
                Mess = "Cập nhật thất bại!";
                return false;
            }
        }
        public static List<NhaCungCap_DTO> TimNhaCungCapTheoTen(string ten)
        {
            return NhaCungCap_DAO.TimNhaCungCapTheoTen(ten);
        }
    }
    }

