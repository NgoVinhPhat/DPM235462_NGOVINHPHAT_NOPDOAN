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
    public partial class SanPham : Form
    {
        public SanPham()
        {
            InitializeComponent();
        }
        // Constructor mới để nhận Mã SP và Tên SP
        public SanPham(string maSP, string tenSP)
        {
            InitializeComponent();

            // Điền dữ liệu vào các ô TextBox tương ứng trên Form Sản phẩm
            txtMaSP.Text = maSP;   // Giả sử tên control là txtMaSP
            txtTenSP.Text = tenSP; // Giả sử tên control là txtTenSP
        }
        private void HienThiDSSanPhamLenDatagrid()
        {
            List<SanPham_DTO> lstSanPham = SanPham_BUS.LayDSSanPham();
            dgvSanPham.DataSource = lstSanPham;
            dgvSanPham.Columns["SMaSP"].HeaderText = "Mã số";
            dgvSanPham.Columns["STenSP"].HeaderText = "Tên";
            dgvSanPham.Columns["SPhanLoai"].HeaderText = "Phân Loại";

            // Sửa dòng này: Đảm bảo tên cột khớp chính xác với thuộc tính trong SanPham_DTO
            dgvSanPham.Columns["DGiaBan"].HeaderText = "Giá bán";
            // Thêm dòng này để định dạng tiền tệ (VNĐ)
            dgvSanPham.Columns["DGiaBan"].DefaultCellStyle.Format = "N0";

            dgvSanPham.Columns["SMoTa"].HeaderText = "Mô tả";
        }

        private void SanPham_Load(object sender, EventArgs e)
        {
            HienThiDSSanPhamLenDatagrid();
        }
        private void dvgSanPham_Click(object sender, EventArgs e)
        {
            DataGridViewRow r = new DataGridViewRow();
            r = dgvSanPham.SelectedRows[0];
            txtMaSP.Text = r.Cells["SMaSP"].Value.ToString();
            txtTenSP.Text = r.Cells["STenSP"].Value.ToString();
            txtPhanLoai.Text = r.Cells["SPhanLoai"].Value.ToString();
            txtGiaBan.Text = r.Cells["DGiaBan"].Value.ToString();
            txtMoTa.Text = r.Cells["SMoTa"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtMaSP.Text == "" || txtTenSP.Text == "" || txtGiaBan.Text == "" )
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm!");
                    return;
                }
                if (txtMaSP.Text.Length > 10)
                {
                    MessageBox.Show("Mã sản phẩm không được quá 10 ký tự!");
                    return;
                }
                if (SanPham_BUS.TimSanPhamTheoTen(txtMaSP.Text) != null)
                {
                    MessageBox.Show("Tên sản phẩm đã tồn tại!");
                    return;
                }
                SanPham_DTO sp = new SanPham_DTO();
                sp.SMaSP = txtMaSP.Text;
                sp.STenSP = txtTenSP.Text;
                sp.SPhanLoai = txtPhanLoai.Text;

                // 3. Với giá bán (kiểu số), bạn phải ép kiểu từ chuỗi sang decimal
                sp.DGiaBan = decimal.Parse(txtGiaBan.Text);

                sp.SMoTa = txtMoTa.Text;

                SanPham_BUS.ThemSanPham(sp);
                MessageBox.Show("Thêm thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


            HienThiDSSanPhamLenDatagrid();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            SanPham_DTO sp = new SanPham_DTO();
            sp.SMaSP = txtMaSP.Text;
            if (SanPham_BUS.XoaSanPham(sp.SMaSP) == false)
            {
                MessageBox.Show("Không xóa được sản phẩm có mã " + sp.SMaSP);
                return;
            }
            else
            {
                HienThiDSSanPhamLenDatagrid();
                MessageBox.Show("Xóa sản phẩm thành công!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            
                try
                {
                    if (txtMaSP.Text == "" || txtTenSP.Text == "" || txtPhanLoai.Text == "")
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm!");
                        return;
                    }
                    if (txtMaSP.Text.Length > 10)
                    {
                        MessageBox.Show("Mã sản phẩm không được quá 10 ký tự!");
                        return;
                    }

                    SanPham_DTO sp = new SanPham_DTO();
                    sp.SMaSP = txtMaSP.Text;
                    sp.STenSP = txtTenSP.Text;
                    sp.SPhanLoai = txtPhanLoai.Text;
                    sp.DGiaBan = decimal.Parse(txtGiaBan.Text);
                    sp.SMoTa = txtMoTa.Text;

                    string Mess;
                    SanPham_BUS.SuaSanPham(sp, out Mess);
                    MessageBox.Show("Sửa thành công");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


                HienThiDSSanPhamLenDatagrid();
            
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tensp = txtTenSP.Text;
            List<SanPham_DTO> lstSanPham = SanPham_BUS.TimSanPhamTheoTen(tensp);
            if (lstSanPham == null)
            {
                MessageBox.Show("Không tìm thấy nhân viên nào có tên" + tensp);
                return;
            }
            dgvSanPham.DataSource = lstSanPham;
        }

        private void btnChuyen_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow != null)
            {
                // Lấy SMaSP của dòng đang chọn (Cột 0)
                string ma = dgvSanPham.CurrentRow.Cells[0].Value.ToString();

                // Khởi tạo và truyền mã sang
                ChiTietSanPham frm = new ChiTietSanPham(ma);
                frm.ShowDialog();
            }
        }
    }
}
