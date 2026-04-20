using BUS;
using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text.Trim();

            // 1. Kiểm tra đầu vào cơ bản
            if (user == "" || pass == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Gọi tầng BUS để kiểm tra (Trả về đối tượng DangNhap_DTO)
            DangNhap_DTO tk = DangNhap_BUS.KiemTraDangNhap(user, pass);

            if (tk != null)
            {
                MessageBox.Show($"Đăng nhập thành công với quyền: {tk.Quyen}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 3. Mở Form chính (Giả sử tên form của bạn là Main)
                // Lưu ý: Form Main phải có một constructor nhận tham số là string để nhận quyền
                Main f = new Main(tk.Quyen, user);

                this.Hide(); // Ẩn form đăng nhập đi
                f.ShowDialog(); // Hiển thị Form Main. Code sẽ tạm dừng ở dòng này cho đến khi Form Main bị đóng.

                // 4. Các lệnh dưới đây sẽ chạy khi Form Main đóng (Chức năng Đăng xuất)
                this.Show(); // Hiện lại form đăng nhập
                txtMatKhau.Clear(); // Xóa pass cũ
                txtTenDangNhap.Focus(); // Đưa con trỏ nhấp nháy về lại ô Tài khoản
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult tb = MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (tb == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        
    }
}
