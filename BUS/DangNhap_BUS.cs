using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class DangNhap_BUS // Chỉ để 1 class này thôi
    {
        public static DangNhap_DTO KiemTraDangNhap(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                return null;

            return DangNhap_DAO.KiemTraDangNhap(user, pass);
        }

    }

}
