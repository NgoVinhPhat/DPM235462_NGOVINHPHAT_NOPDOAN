using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace DAO
{
    public class DataProvider
    {
        
        
            // 1. Singleton cho các lớp DAO mới (TaiKhoan_DAO)
            private static DataProvider instance;
            public static DataProvider Instance
            {
                get { if (instance == null) instance = new DataProvider(); return DataProvider.instance; }
                private set { DataProvider.instance = value; }
            }

            private DataProvider() { }

            static string connectionSTR = @"Data Source=.\SQLEXPRESS;Initial Catalog=QLCH;Integrated Security=True";

            // 2. Thêm lại các hàm STATIC để fix lỗi cho KhachHang_DAO (image_0b9885.jpg)
            public static SqlConnection MoKetNoi()
            {
                SqlConnection conn = new SqlConnection(connectionSTR);
                conn.Open();
                return conn;
            }

            public static void DongKetNoi(SqlConnection conn)
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }

            // Fix lỗi 'TruyVanLayDuLieu' bị gạch đỏ trong hình của bạn
            public static DataTable TruyVanLayDuLieu(string sql, SqlConnection conn)
            {
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
                return dt;
            }

            // Dành cho các lệnh Thêm, Sửa, Xóa của code cũ
            public static bool TruyVanKhongLayDuLieu(string sql, SqlConnection conn)
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }

        // 3. Hàm ExecuteQuery cho các lớp dùng Instance
        
        public DataTable ExecuteQuery(string query, object[] parameter = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);

                if (parameter != null)
                {
                    // Sử dụng Regex tìm các biến @tenDN, @mk...
                    MatchCollection matches = Regex.Matches(query, @"@\w+");

                    for (int i = 0; i < matches.Count; i++)
                    {
                        if (i < parameter.Length)
                        {
                            string paramName = matches[i].Value;
                            object val = parameter[i];

                            // --- ĐOẠN "RỬA DỮ LIỆU" QUYẾT ĐỊNH ---
                            // Nếu lỡ truyền vào nguyên cái TextBox hoặc SqlParameter lạ
                            // nó sẽ tự lấy giá trị bên trong hoặc ép về String.
                            if (val is System.Data.SqlClient.SqlParameter sqlParam)
                                command.Parameters.AddWithValue(paramName, sqlParam.Value);
                            else if (val != null)
                                command.Parameters.AddWithValue(paramName, val.ToString());
                            else
                                command.Parameters.AddWithValue(paramName, DBNull.Value);
                        }
                    }
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(data);
                connection.Close();
            }
            return data;
        }

        public int ExecuteNonQuery(string query, object[] parameter = null)
        {
            int data = 0;
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            // Quan trọng nhất là chỗ [i] này để lấy từng món trong thùng
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }
                data = command.ExecuteNonQuery();
            }
            return data;
        }


    }
}
