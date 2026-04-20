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
    public partial class HoaDon : Form
    {
        public HoaDon()
        { 
            InitializeComponent();
        }
        // Khai báo 2 biến này ở đầu class HoaDon để dùng chung
        string maDangChon = "";
        string tenDangChon = "";
        decimal giaDangChon = 0;
        private void dgvKhoHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhoHang.Rows[e.RowIndex];

                // Lưu giá trị vào biến chứ không cần TextBox
                maDangChon = row.Cells[0].Value.ToString();  // MaCTSP
                tenDangChon = row.Cells[1].Value.ToString(); // TenSP
                giaDangChon = Convert.ToDecimal(row.Cells[4].Value); // GiaBan

                // Thông báo nhẹ để biết đã chọn (Tùy chọn)
                // MessageBox.Show("Đã chọn: " + tenDangChon);
            }
        }
        private void HoaDon_Load(object sender, EventArgs e)
        {
            
            // Đổ dữ liệu vào bảng bên trái
            dgvKhoHang.DataSource = ChiTietSanPham_BUS.LayDS();

            // Tùy chỉnh hiển thị cho đẹp (Tiếng Việt)
            dgvKhoHang.Columns["MaCTSP"].HeaderText = "Mã CT";
            dgvKhoHang.Columns["TenSP"].HeaderText = "Tên Giày";
            dgvKhoHang.Columns["Size"].HeaderText = "Size";
            dgvKhoHang.Columns["MauSac"].HeaderText = "Màu";
            dgvKhoHang.Columns["GiaBan"].HeaderText = "Giá Bán";
            dgvKhoHang.Columns["SoLuongTon"].HeaderText = "Tồn kho";

            // Ẩn cột MaCTSP nếu bạn không muốn khách nhìn thấy mã chi tiết
            // dgvKhoHang.Columns["MaCTSP"].Visible = false;
            // Dán cái này vào trong hàm HoaDon_Load
            dgvGioHang.Columns.Clear();
            dgvGioHang.ColumnCount = 6; // Tăng lên 6 cột

            dgvGioHang.Columns[0].Name = "MaCT";
            dgvGioHang.Columns[0].HeaderText = "Mã CT";

            dgvGioHang.Columns[1].Name = "TenSP";
            dgvGioHang.Columns[1].HeaderText = "Tên Giày";

            dgvGioHang.Columns[2].Name = "Size"; // Thêm cột Size vào vị trí số 2
            dgvGioHang.Columns[2].HeaderText = "Size";

            dgvGioHang.Columns[3].Name = "SoLuong";
            dgvGioHang.Columns[3].HeaderText = "Số Lượng";

            dgvGioHang.Columns[4].Name = "DonGia";
            dgvGioHang.Columns[4].HeaderText = "Đơn Giá";

            dgvGioHang.Columns[5].Name = "ThanhTien";
            dgvGioHang.Columns[5].HeaderText = "Thành Tiền";

            // Tạo mã hóa đơn tự động: HD20260410_2200 (Ngày 10/04/2026 lúc 22:00)
            // Thay thế dòng tạo mã cũ bằng dòng này:
            txtMahd.Text = HoaDon_BUS.SinhMaTuDong();
            txtMahd.ReadOnly = true;

            // Giả sử bạn đã có KhachHang_BUS
            cboKhachHang.DataSource = KhachHang_BUS.LayDSKhachHang();
            cboKhachHang.DisplayMember = "STenKH"; // Hiển thị tên khách hàng
            cboKhachHang.ValueMember = "SMaKH";    // Giá trị ngầm là mã khách hàng

            // Để mặc định là khách đầu tiên hoặc để trống
            cboKhachHang.SelectedIndex = -1;



            
        }
        // Viết hàm này bên ngoài HoaDon_Load

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra xem người dùng đã chọn dòng nào bên bảng Kho chưa
                if (dgvKhoHang.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một sản phẩm trong kho!");
                    return;
                }

                // 2. Lấy dữ liệu từ dòng đang chọn (Dùng Index để không lo sai tên cột DB)
                // Lưu ý: Kiểm tra số thứ tự cột trong dgvKhoHang của bạn (bắt đầu từ 0)
                string ma = dgvKhoHang.CurrentRow.Cells[0].Value.ToString(); // Cột Mã CT
                string ten = dgvKhoHang.CurrentRow.Cells[1].Value.ToString(); // Cột Tên Giày
                string size = dgvKhoHang.CurrentRow.Cells[2].Value.ToString(); // Cột Size
                double gia = Convert.ToDouble(dgvKhoHang.CurrentRow.Cells[4].Value); // Cột Giá Bán
                int ton = Convert.ToInt32(dgvKhoHang.CurrentRow.Cells[5].Value); // Cột Tồn Kho

                // 3. Lấy số lượng mua từ TextBox
                if (int.TryParse(txtSoLuong.Text, out int slMua))
                {
                    // Kiểm tra tính hợp lệ
                    if (slMua <= 0)
                    {
                        MessageBox.Show("Số lượng mua phải lớn hơn 0!");
                        return;
                    }
                    if (slMua > ton)
                    {
                        MessageBox.Show("Số lượng tồn kho không đủ!");
                        return;
                    }

                    // 4. Đổ dữ liệu vào bảng Giỏ hàng (dgvGioHang)
                    double thanhTien = slMua * gia;
                    dgvGioHang.Rows.Add(ma, ten, size, slMua, gia, thanhTien);

                    TinhTongTien();

                    // 5. Tính lại tổng tiền (Hàm bạn đã viết)
                    // TinhTongTien(); 

                    // 6. Xóa ô nhập để nhập tiếp
                    txtSoLuong.Clear();
                    txtSoLuong.Focus();
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập số lượng mua là con số!");
                }
            }
            catch (Exception ex)
            {
                // Nếu có lỗi, nó sẽ hiện ra thông báo chính xác tại đây
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1.Kiểm tra xem người dùng đã chọn dòng nào trong giỏ hàng chưa
            if (dgvGioHang.CurrentRow == null || dgvGioHang.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn món hàng trong giỏ cần xóa!");
                return;
            }

            // 2. Hỏi xác nhận trước khi xóa (tránh bấm nhầm)
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa món này khỏi giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                // 3. Xóa dòng đang chọn
                dgvGioHang.Rows.Remove(dgvGioHang.CurrentRow);

                // 4. Cập nhật lại Tổng tiền sau khi xóa
                TinhTongTien();

                MessageBox.Show("Đã xóa món hàng!");
            }
        }
        
        public double TinhTongTien() // Thay void bằng double
        {
            double tong = 0;
            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null)
                {
                    tong += Convert.ToDouble(row.Cells["ThanhTien"].Value);
                }
            }
            return tong; // Bắt buộc phải có dòng return này
        }
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!");
                return;
            }

            // Khởi tạo Form Thanh toán
            ThanhToan f = new ThanhToan();

            // Truyền dữ liệu
            f.txtMaHD.Text = this.txtMahd.Text;
            f.NhanDuLieu(dgvGioHang);
            f.txtSoTienPhaiTra.Text = TinhTongTien().ToString("N0");
            f.MaKH_GiuCho = cboKhachHang.SelectedValue?.ToString() ?? "KH01";

            // Kiểm tra nếu bấm Lưu thành công ở Form con
            if (f.ShowDialog() == DialogResult.OK)
            {
                // 1. Xóa sạch giỏ hàng cũ để bán đơn mới
                dgvGioHang.Rows.Clear();

                // 2. Cập nhật lại tổng tiền hiển thị về 0
                txtTongTien.Text = "0";

                // 3. SINH MÃ MỚI NGAY LẬP TỨC (Đây là bước giải quyết vấn đề HD_06)
                txtMahd.Text = HoaDon_BUS.SinhMaTuDong();

                MessageBox.Show("Đã sẵn sàng cho hóa đơn tiếp theo. ");
            }
            
        }




        private void btnTim_Click(object sender, EventArgs e)
        {

            // 1. Kiểm tra nếu người dùng chưa nhập gì hoặc chỉ nhập khoảng trắng
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm muốn tìm");
                txtTimKiem.Focus(); // Đưa con trỏ chuột quay lại ô nhập liệu
                return; // Thoát hàm, không thực hiện các lệnh bên dưới nữa
            }

            // 2. Lấy nội dung người dùng gõ
            string tuKhoa = txtTimKiem.Text.Trim();

            // 3. Gọi lớp BUS để thực hiện tìm kiếm
            DataTable dt = ChiTietSanPham_BUS.TimKiem(tuKhoa);

            // 4. Hiển thị kết quả lên bảng bên trái
            dgvKhoHang.DataSource = dt;

            // 5. Thông báo nếu không thấy
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy sản phẩm!");
            }
        }
        

        private void btnTimSize_Click(object sender, EventArgs e)
        {
            string sizeCanTim = txtSize.Text.Trim();

            if (string.IsNullOrEmpty(sizeCanTim))
            {
                // Nếu ô nhập trống, hiển thị lại toàn bộ danh sách
                (dgvKhoHang.DataSource as DataTable).DefaultView.RowFilter = "";
            }
            else
            {
                try
                {
                    // Lọc cột "Size" (Lưu ý: Tên cột phải trùng với tên trong Database/DataTable)
                    // Nếu cột Size là kiểu số:
                    (dgvKhoHang.DataSource as DataTable).DefaultView.RowFilter = string.Format("Size = {0}", sizeCanTim);

                    // Nếu không tìm thấy kết quả
                    if (dgvKhoHang.Rows.Count == 0)
                    {
                        MessageBox.Show("Không có sản phẩm nào có size " + sizeCanTim);
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Vui lòng nhập số size hợp lệ!");
                }
            }
        }

        private void btnBoTim_Click(object sender, EventArgs e)
        {
            // 1. Xóa nội dung trong các ô tìm kiếm
            txtTimKiem.Text = ""; // Giả sử đây là ô "Nhập tên sản phẩm"
            txtSize.Text = "";  // Giả sử đây là ô "Nhập size"

            // 2. Tải lại đầy đủ danh sách sản phẩm lên DataGridView
            // Sử dụng hàm LayDS() từ BUS mà bạn đã viết để lấy đầy đủ thông tin
            dgvKhoHang.DataSource = ChiTietSanPham_BUS.LayDS();

            // 3. Đưa con trỏ chuột về ô nhập tên để sẵn sàng tìm kiếm mới
            txtTimKiem.Focus();
        }

        private void btnLichsu_Click(object sender, EventArgs e)
        {
            LichSuGD f = new LichSuGD();
            f.ShowDialog(); // Mở form lịch sử lên
        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {

        }

       
    }

}
