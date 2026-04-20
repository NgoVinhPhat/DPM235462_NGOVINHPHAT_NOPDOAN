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
    public partial class ChiTietSanPham : Form
    {
        // Thêm biến để lưu mã sản phẩm được truyền sang
        private string _maSPDuocChon = "";
        public ChiTietSanPham()
        {
            InitializeComponent();
        }
        // Constructor mới có tham số để nhận mã SP từ Form SanPham
        public ChiTietSanPham(string maSP)
        {
            InitializeComponent();
            _maSPDuocChon = maSP;
        }

        private void ChiTietSanPham_Load(object sender, EventArgs e)
        {
            LoadComboBoxSanPham();
            LoadDataGridView();

            // Nếu có mã SP truyền sang, tự động chọn nó trong ComboBox
            if (!string.IsNullOrEmpty(_maSPDuocChon))
            {
                cboSanPham.SelectedValue = _maSPDuocChon;
                // Nếu muốn lọc bảng chỉ hiện SP này, bạn có thể gọi hàm Tìm kiếm tại đây
            }
        }

        // Hàm đổ danh sách tên giày vào ComboBox
        private void LoadComboBoxSanPham()
        {
            List<SanPham_DTO> ds = SanPham_BUS.LayDSSanPham();

            // Phải viết hoa và có chữ S đầu tiên cho đúng với DTO bạn vừa gửi
            cboSanPham.DisplayMember = "STenSP";
            cboSanPham.ValueMember = "SMaSP";

            cboSanPham.DataSource = ds;
            cboSanPham.SelectedIndex = -1;
        }

        // Hàm đổ dữ liệu vào bảng
        private void LoadDataGridView()
        {
            dgvChiTietSanPham.DataSource = ChiTietSanPham_BUS.LayDSChiTietSP();

            // Nên dùng Name của cột (tên trong Database) thay vì số index 0, 1, 2
            if (dgvChiTietSanPham.Columns.Count > 0)
            {
                dgvChiTietSanPham.Columns["MaCTSP"].HeaderText = "Mã Chi Tiết";
                dgvChiTietSanPham.Columns["MaSP"].HeaderText = "Mã SP";
                dgvChiTietSanPham.Columns["Size"].HeaderText = "Size";
                dgvChiTietSanPham.Columns["MauSac"].HeaderText = "Màu Sắc";
                dgvChiTietSanPham.Columns["SoLuongTon"].HeaderText = "Số Lượng Tồn";
            }

            dgvChiTietSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        bool dangThem = false; // Biến dùng chung cho toàn Form
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangThem == false)
            {
                dangThem = true;
                btnThem.Text = "Hủy thêm";
                btnThem.BackColor = Color.LightCoral;

                // Vô hiệu hóa nút Sửa/Xóa khi đang chuẩn bị thêm mới
                btnSua.Enabled = false;
                btnXoa.Enabled = false;

                // Xóa trắng và lấy mã tự động
                txtMauSac.Clear();
                numSize.Value = 35;
                numSoLuongTon.Value = 0;
                txtMaChiTiet.Text = ChiTietSanPham_BUS.GetMaMoi();

                txtMaChiTiet.Enabled = false; // Mã tự sinh không cho sửa
                cboSanPham.Focus();
            }
            else
            {
                ThoatCheDoThem();
            }
        }
            private void ThoatCheDoThem()
            {
                dangThem = false;
                btnThem.Text = "Thêm";
                btnThem.BackColor = SystemColors.Control; // Trả về màu mặc định

                btnSua.Enabled = true;
                btnXoa.Enabled = true;

                // Xóa trắng các ô nhập liệu
                txtMaChiTiet.Clear();
                txtMauSac.Clear();
                numSoLuongTon.Value = 0;
                // Tải lại dữ liệu để đảm bảo mọi thứ bình thường
                 LoadDataGridView();
            }
        
    
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaChiTiet.Text)) return;

            if (MessageBox.Show("Xác nhận xóa chi tiết này?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (ChiTietSanPham_BUS.Xoa(txtMaChiTiet.Text))
                {
                    MessageBox.Show("Đã xóa!");
                    LoadDataGridView();
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaChiTiet.Text)) return;

            if (ChiTietSanPham_BUS.Sua(txtMaChiTiet.Text, cboSanPham.SelectedValue.ToString(),
                (int)numSize.Value, txtMauSac.Text, (int)numSoLuongTon.Value))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadDataGridView();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra tính hợp lệ
            if (cboSanPham.SelectedIndex == -1 || string.IsNullOrEmpty(txtMauSac.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm và nhập màu sắc!");
                return;
            }

            // Lấy thông tin (Lưu ý: Dùng đúng thuộc tính SMaSP của DTO)
            string maCT = txtMaChiTiet.Text;
            string maSP = cboSanPham.SelectedValue.ToString();
            int size = (int)numSize.Value;
            string mau = txtMauSac.Text;
            int ton = (int)numSoLuongTon.Value;

            if (ChiTietSanPham_BUS.Them(maCT, maSP, size, mau, ton))
            {
                MessageBox.Show("Thêm mới thành công!");
                ThoatCheDoThem();
            }
            else
            {
                MessageBox.Show("Lỗi: Không thể thêm dữ liệu. Kiểm tra lại mã trùng!");
            }
        }

        private void dgvChiTietSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dangThem == false)
            {
                DataGridViewRow r = dgvChiTietSanPham.Rows[e.RowIndex];
                txtMaChiTiet.Text = r.Cells[0].Value.ToString();
                cboSanPham.SelectedValue = r.Cells[1].Value.ToString();
                numSize.Value = Convert.ToInt32(r.Cells[2].Value);
                txtMauSac.Text = r.Cells[3].Value.ToString();
                numSoLuongTon.Value = Convert.ToInt32(r.Cells[4].Value);
            }
        }
    }
}
