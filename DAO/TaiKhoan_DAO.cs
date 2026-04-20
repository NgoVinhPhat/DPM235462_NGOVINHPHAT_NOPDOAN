using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class TaiKhoan_DAO
    {
        private static TaiKhoan_DAO instance;
        public static TaiKhoan_DAO Instance
        {
            get { if (instance == null) instance = new TaiKhoan_DAO(); return instance; }
            private set { instance = value; }
        }
        private TaiKhoan_DAO() { }

        public DataTable DangNhap(string user, string pass)
        {
            // Câu lệnh SQL lấy thông tin tài khoản và mã quyền
            string query = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @user AND MatKhau = @pass";
            object[] parameter = new object[] { user, pass };

            // Trả về DataTable để lớp BUS xử lý tiếp
            return DataProvider.Instance.ExecuteQuery(query, parameter);
        }
    }
}
