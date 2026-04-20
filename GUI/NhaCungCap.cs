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
    public partial class NhaCungCap : Form
    {
        public NhaCungCap()
        {
            InitializeComponent();
        }

        private void HienThiDSNhaCungCapLenDatagrid()
        {
            List<NhaCungCap_DTO> lst = NhaCungCap_BUS.LayDSNhaCungCap();
            dgvNhaCungCap.DataSource = null; // Xóa dữ liệu cũ
            if (lst != null)
            {
                dgvNhaCungCap.DataSource = lst;
                // Đặt lại tên cột cho đẹp
                dgvNhaCungCap.Columns["SMaNCC"].HeaderText = "Mã NCC";
                dgvNhaCungCap.Columns["STenNCC"].HeaderText = "Tên nhà cung cấp";
                dgvNhaCungCap.Columns["SSDT"].HeaderText = "Số điện thoại";
                dgvNhaCungCap.Columns["SDiaChi"].HeaderText = "Địa chỉ";
            }
        }

        private void NhaCungCap_Load(object sender, EventArgs e)
        {
            HienThiDSNhaCungCapLenDatagrid();
        }

        private void dgvNhaCungCap_Click(object sender, EventArgs e)
        {
            DataGridViewRow r = new DataGridViewRow();
            r = dgvNhaCungCap.SelectedRows[0];
            txtMaNhaCungCap.Text = r.Cells["SMaNCC"].Value.ToString();
            txtTenNhaCungCap.Text = r.Cells["STenNCC"].Value.ToString();
            txtDiaChi.Text = r.Cells["SDiaChi"].Value.ToString();
            txtSoDienThoai.Text = r.Cells["SSDT"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtMaNhaCungCap.Text))
            {
                MessageBox.Show("Mã NCC không được để trống!");
                return;
            }

            NhaCungCap_DTO ncc = new NhaCungCap_DTO();
            ncc.SMaNCC = txtMaNhaCungCap.Text;
            ncc.STenNCC = txtTenNhaCungCap.Text;
            ncc.SSDT = txtSoDienThoai.Text;
            ncc.SDiaChi = txtDiaChi.Text;

            if (NhaCungCap_BUS.ThemNhaCungCap(ncc))
            {
                MessageBox.Show("Thêm thành công!");
                HienThiDSNhaCungCapLenDatagrid();
            }
            else MessageBox.Show("Thêm thất bại!");


            HienThiDSNhaCungCapLenDatagrid();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            NhaCungCap_DTO ncc = new NhaCungCap_DTO();
            ncc.SMaNCC = txtMaNhaCungCap.Text;
            if (NhaCungCap_BUS.XoaNhaCungCap(ncc.SMaNCC) == false)
            {
                MessageBox.Show("Không xóa được nhà cung cấp có mã " + ncc.SMaNCC);
                return;
            }
            else
            {
                HienThiDSNhaCungCapLenDatagrid();
                MessageBox.Show("Xóa nhà cung cấp thành công!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtMaNhaCungCap.Text == "" || txtTenNhaCungCap.Text == "" || txtDiaChi.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhà cung cấp!");
                    return;
                }
                if (txtMaNhaCungCap.Text.Length > 10)
                {
                    MessageBox.Show("Mã nhà cung cấp không được quá 10 ký tự!");
                    return;
                }

                NhaCungCap_DTO ncc = new NhaCungCap_DTO();
                ncc.SMaNCC = txtMaNhaCungCap.Text;
                ncc.STenNCC = txtTenNhaCungCap.Text;
                ncc.SDiaChi = txtDiaChi.Text;
                ncc.SSDT = txtSoDienThoai.Text;

                string Mess;
                NhaCungCap_BUS.SuaNhaCungCap(ncc, out Mess);
                MessageBox.Show("Sửa thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


            HienThiDSNhaCungCapLenDatagrid();
        }


        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string ten = txtTenNhaCungCap.Text; // Lấy tên từ ô nhập liệu
            List<NhaCungCap_DTO> lstNhaCungCap = NhaCungCap_BUS.TimNhaCungCapTheoTen(ten);

            if (lstNhaCungCap == null)
            {
                MessageBox.Show("Không tìm thấy nhà cung cấp nào có tên: " + ten);
                return;
            }

            // Đổ dữ liệu vào GridView của Nhà cung cấp
            dgvNhaCungCap.DataSource = lstNhaCungCap;
        }

        
    }
}
