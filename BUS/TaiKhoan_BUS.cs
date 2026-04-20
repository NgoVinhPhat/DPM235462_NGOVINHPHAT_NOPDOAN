using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class TaiKhoan_BUS
    {
        // Hàm này sẽ trả về đối tượng DTO chứa thông tin quyền
        public TaiKhoan_DTO KiemTraDangNhap(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                return null;

            DataTable dt = TaiKhoan_DAO.Instance.DangNhap(user, pass);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                TaiKhoan_DTO tk = new TaiKhoan_DTO();
                tk.STenDangNhap = row["TenDangNhap"].ToString();
                tk.IMaQuyen = int.Parse(row["MaQuyen"].ToString()); // Quan trọng để phân quyền
                tk.SMaNV = row["MaNV"].ToString();
                return tk;
            }
            return null;
        }
    }
}
