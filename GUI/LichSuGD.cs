using BUS;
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
    public partial class LichSuGD : Form
    {
        public LichSuGD()
        {
            InitializeComponent();
        }

        // Tạo hàm riêng để dễ bảo trì và gọi lại
        public void HienThiLichSu()
        {
            try
            {
                DataTable dt = BUS.ChiTietHoaDon_BUS.LayLichSu();

                // Luôn gán DataSource kể cả khi dt trống để xóa dữ liệu cũ nếu có
                dgvLichSu.DataSource = dt;

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Đặt tên tiêu đề (Chú ý: Tên cột trong ngoặc vuông [] phải khớp 100% với SQL SELECT ở trên)
                    dgvLichSu.Columns["MaHD"].HeaderText = "Mã Hóa Đơn";
                    dgvLichSu.Columns["NgayLap"].HeaderText = "Ngày Mua";
                    dgvLichSu.Columns["TenGiay"].HeaderText = "Tên Sản Phẩm";
                    dgvLichSu.Columns["Size"].HeaderText = "Size";
                    dgvLichSu.Columns["SoLuong"].HeaderText = "Số Lượng";
                    dgvLichSu.Columns["DonGia"].HeaderText = "Đơn Giá";
                    dgvLichSu.Columns["ThanhTien"].HeaderText = "Thành Tiền";

                    // Định dạng số cho đẹp
                    dgvLichSu.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                    dgvLichSu.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                    dgvLichSu.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                    dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                else
                {
                    // Nếu không có dữ liệu, có thể thông báo hoặc để bảng trống
                    // MessageBox.Show("Chưa có giao dịch nào được lưu!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị dữ liệu: " + ex.Message, "Thông báo");
            }
        }

        private void LichSuGD_Load(object sender, EventArgs e)
        {
            HienThiLichSu();
        }
        public void LoadData()
        {
            try
            {
                DataTable dt = BUS.ChiTietHoaDon_BUS.LayLichSuDayDu();
                dgvLichSu.DataSource = dt;

                // Định dạng tiêu đề cột
                dgvLichSu.Columns["MaHD"].HeaderText = "Mã HĐ";
                dgvLichSu.Columns["NgayLap"].HeaderText = "Ngày Bán";
                dgvLichSu.Columns["TenGiay"].HeaderText = "Tên Sản Phẩm";
                dgvLichSu.Columns["ThanhTien"].HeaderText = "Thành Tiền";

                // Định dạng số tiền cho dễ nhìn
                dgvLichSu.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvLichSu.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị danh sách: " + ex.Message);
            }
        }

        private void dgvLichSu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLichSu.Rows[e.RowIndex];

                // Dùng số thứ tự cột để tránh lỗi không tìm thấy tên
                txtMaHD.Text = row.Cells[0].Value.ToString();

                if (row.Cells[1].Value != null)
                {
                    dtpNgay.Value = Convert.ToDateTime(row.Cells[1].Value);
                }

                txtTenSP.Text = row.Cells[2].Value.ToString();
                txtSize.Text = row.Cells[3].Value.ToString();
                txtSoLuong.Text = row.Cells[4].Value.ToString(); // Cột số lượng
                txtDonGia.Text = row.Cells[5].Value.ToString();  // Cột đơn giá
                txtThanhTien.Text = row.Cells[6].Value.ToString(); // Cột thành tiền
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaHD.Text; // Lấy mã từ TextBox đã đổ dữ liệu

            if (!string.IsNullOrEmpty(ma))
            {
                // Gọi qua BUS để xóa
                if (BUS.HoaDon_BUS.XoaHoaDon(ma))
                {
                    MessageBox.Show("Xóa thành công!");
                    // Gọi hàm load lại bảng để cập nhật giao diện
                    HienThiLichSu();
                }
            }
        }

        
        
    }
    
}