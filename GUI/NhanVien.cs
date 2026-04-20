using BUS;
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
    public partial class NhanVien : Form
    {
        // 1. Khai báo biến để lưu quyền dùng cho toàn Form
        string quyenDN = "";

        // 2. Sửa hàm khởi tạo để nhận tham số 'quyen' từ Form Đăng nhập truyền qua
        public NhanVien(string quyen)
        {
            InitializeComponent();
            this.quyenDN = quyen; // Lưu quyền vào biến quyenDN
        }

        

        private void HienThiDSNhanVienLenDatagrid()
        {
            List<NhanVien_DTO> lstNhanVien = NhanVien_BUS.LayDSNhanVien();
            dvgNhanVien.DataSource = lstNhanVien;
            dvgNhanVien.Columns["SMaNV"].HeaderText = "Mã số";
            dvgNhanVien.Columns["SHoLot"].HeaderText = "Họ và lót";
            dvgNhanVien.Columns["STen"].HeaderText = "Tên";
            dvgNhanVien.Columns["DtNgaySinh"].HeaderText = "Ngày sinh";
            dvgNhanVien.Columns["SSDT"].HeaderText = "Số điện thoại";
            dvgNhanVien.Columns["SQueQuan"].HeaderText = "Quê quán";


           
        }

        private void NhanVien_Load_1(object sender, EventArgs e)
        {
            // Kiểm tra nếu là Staff thì ẩn hoặc khóa các chức năng Admin
            if (quyenDN == "Staff")
            {
                // Ví dụ: btnXoa.Enabled = false; 
                // Hoặc: menuQuanLyTaiKhoan.Visible = false;

                // Bạn có thể hiển thị thông báo để biết đang ở quyền nào
                this.Text = "Phần mềm quản lý - Quyền: Nhân viên";
            }
            else
            {
                this.Text = "Phần mềm quản lý - Quyền: Quản trị viên";
            }
            HienThiDSNhanVienLenDatagrid();
        }

        private void dvgNhanVien_Click(object sender, EventArgs e)
        {
            DataGridViewRow r = new DataGridViewRow();
            r = dvgNhanVien.SelectedRows[0];
            txtMaNV.Text = r.Cells["SMaNV"].Value.ToString();
            txtHoLot.Text = r.Cells["SHoLot"].Value.ToString();
            txtTen.Text = r.Cells["STen"].Value.ToString();
            dtpNgaySinh.Text = r.Cells["DtNgaySinh"].Value.ToString();
            txtSDT.Text = r.Cells["SSDT"].Value.ToString();
            txtQueQuan.Text = r.Cells["SQueQuan"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {

            try
            {
                if (txtMaNV.Text == "" || txtHoLot.Text == "" || txtTen.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!");
                    return;
                }
                if (txtMaNV.Text.Length > 10)
                {
                    MessageBox.Show("Mã nhân viên không được quá 10 ký tự!");
                    return;
                }
                if (NhanVien_BUS.TimNhanVienTheoTen(txtMaNV.Text) != null)
                {
                    MessageBox.Show("Tên nhân viên đã tồn tại!");
                    return;
                }
                NhanVien_DTO nv = new NhanVien_DTO();
                nv.SMaNV = txtMaNV.Text;
                nv.SHoLot = txtHoLot.Text;
                nv.STen = txtTen.Text;
                nv.DtNgaySinh = dtpNgaySinh.Value;
                nv.SSDT = txtSDT.Text;
                nv.SQueQuan = txtQueQuan.Text;

                NhanVien_BUS.ThemNhanVien(nv);
                MessageBox.Show("Thêm thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


            HienThiDSNhanVienLenDatagrid();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            NhanVien_DTO nv = new NhanVien_DTO();
            nv.SMaNV = txtMaNV.Text;
            if (NhanVien_BUS.XoaNhanVien(nv.SMaNV) == false)
            {
                MessageBox.Show("Không xóa được nhân viên có mã " + nv.SMaNV);
                return;
            }
            else
            {
                HienThiDSNhanVienLenDatagrid();
                MessageBox.Show("Xóa nhân viên thành công!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtMaNV.Text == "" || txtHoLot.Text == "" || txtTen.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!");
                    return;
                }
                if (txtMaNV.Text.Length > 10)
                {
                    MessageBox.Show("Mã nhân viên không được quá 10 ký tự!");
                    return;
                }
                
                NhanVien_DTO nv = new NhanVien_DTO();
                nv.SMaNV = txtMaNV.Text;
                nv.SHoLot = txtHoLot.Text;
                nv.STen = txtTen.Text;
                nv.DtNgaySinh = dtpNgaySinh.Value;
                nv.SSDT = txtSDT.Text;
                nv.SQueQuan = txtQueQuan.Text;

                string Mess;
                NhanVien_BUS.SuaNhanVien(nv, out Mess);
                MessageBox.Show("Sửa thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


            HienThiDSNhanVienLenDatagrid();
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string ten = txtTen.Text;
            List<NhanVien_DTO>lstNhanVien = NhanVien_BUS.TimNhanVienTheoTen(ten);
            if(lstNhanVien == null)
            {
                MessageBox.Show("Không tìm thấy nhân viên nào có tên" + ten);
                return;
            }
            dvgNhanVien.DataSource = lstNhanVien;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn có chắc muốn thoát không");
            this.Close();
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            txtMaNV.Clear();
            txtHoLot.Clear();
            txtQueQuan.Clear();
            txtSDT.Clear();
           

            // 1. Xóa nội dung ở ô tìm kiếm (ô txtTen) để người dùng biết là đã hủy lọc
            txtTen.Clear();

            // 2. Gọi lại hàm hiển thị để đổ lại toàn bộ danh sách nhân viên từ Database
            HienThiDSNhanVienLenDatagrid();

            // 3. (Tùy chọn) Đưa con trỏ chuột về ô Tên để nếu muốn tìm người khác thì gõ luôn
            txtTen.Focus();
        }
    }
   
    
}