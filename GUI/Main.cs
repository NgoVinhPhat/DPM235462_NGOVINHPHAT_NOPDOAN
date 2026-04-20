using System;
using System.Windows.Forms;

namespace GUI
{
    public partial class Main : Form
    {
        // 1. Chỉ giữ lại các biến toàn cục cần thiết, đặt tên thống nhất
        private string quyenHan = "";
        private string tenDangNhap = "";
        private string maNV = ""; // Giữ lại nếu sau này bạn cần dùng để truy xuất thông tin

        private Form currentFormChild;

        // 2. Sửa lại Constructor để gán đúng biến
        public Main(string quyen, string tenDN)
        {
            InitializeComponent();

            // Gán dữ liệu truyền vào cho các biến toàn cục ở trên
            this.quyenHan = quyen;
            this.tenDangNhap = tenDN;
        }

        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            // Hiển thị lời chào lên thanh tiêu đề cho chuyên nghiệp (Tùy chọn)
            this.Text = $"Hệ thống Quản lý Cửa hàng | Xin chào: {tenDangNhap} - Quyền: {quyenHan}";

            PhanQuyenGiaoDien();
        }

        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }

            currentFormChild = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        private void PhanQuyenGiaoDien()
        {
            // Dùng Trim() đề phòng chữ "Staff" của bạn bị dính khoảng trắng lúc lấy từ SQL
            if (quyenHan.Trim() == "Staff")
            {
                btnQuanlynhanvien.Visible = false;
                btnQuanlykhachhang.Visible = true;
                btnQuanlysanpham.Visible = false;

                btnNhacungcap.Visible = false;
                btnPhieunhap.Visible = false;
                btnHoadon.Visible = true;
                btnLSGD.Visible = true;
                btnBaocao.Visible = false;
            }
            else if (quyenHan.Trim() == "Admin")
            {
                btnQuanlynhanvien.Visible = true;
                btnQuanlykhachhang.Visible = true;
                btnQuanlysanpham.Visible = true;
                btnNhacungcap.Visible = true;
                btnPhieunhap.Visible = true;
                btnHoadon.Visible = true;
                btnLSGD.Visible = true;
                btnBaocao.Visible = true;
            }
        }

        private void btnQuanlynhanvien_Click(object sender, EventArgs e)
        {
            // Bây giờ this.quyenHan đã có giá trị chính xác
            OpenChildForm(new NhanVien(this.quyenHan));
        }

        private void btnQuanlykhachhang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new KhachHang());
        }

        private void btnQuanlysanpham_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SanPham());
        }

        private void btnNhacungcap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NhaCungCap());
        }

        private void btnPhieunhap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new PhieuNhap());
        }

        private void btnHoadon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HoaDon());
        }

        private void btnLSGD_Click(object sender, EventArgs e)
        {
            OpenChildForm(new LichSuGD());
        }

        private void btnBaocao_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BaoCao());
        }

        private void btnDangxuat_Click(object sender, EventArgs e)
        {
            DialogResult tb = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (tb == DialogResult.Yes)
            {
                this.Close(); // Đóng Form Main -> Kích hoạt this.Show() bên Form Đăng nhập
            }
        }
    }
}