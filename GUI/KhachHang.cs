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
    public partial class KhachHang : Form
    {
        public KhachHang()
        {
            InitializeComponent();
        }

        private void HienThiDSKhachHangLenDatagrid()
        {
            List<KhachHang_DTO> lstKhachHang = KhachHang_BUS.LayDSKhachHang();
            dvgKhachHang.DataSource = lstKhachHang;
            dvgKhachHang.Columns["SMaKH"].HeaderText = "Mã số";
            dvgKhachHang.Columns["STenKH"].HeaderText = "Tên";
            dvgKhachHang.Columns["SSDT"].HeaderText = "Số điện thoại";
            dvgKhachHang.Columns["SDiaChi"].HeaderText = "Địa chỉ";
        }

        private void KhachHang_Load(object sender, EventArgs e)
        {
            HienThiDSKhachHangLenDatagrid();
        }

        private void dvgKhachHang_Click(object sender, EventArgs e)
        {
            DataGridViewRow r = new DataGridViewRow();
            r = dvgKhachHang.SelectedRows[0];
            txtMaKhachHang.Text = r.Cells["SMaKH"].Value.ToString();
            txtTenKhachHang.Text = r.Cells["STenKH"].Value.ToString();
            txtSoDienThoai.Text = r.Cells["SSDT"].Value.ToString();
            txtDiaChi.Text = r.Cells["SDiaChi"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {



            try
            {
                if (txtMaKhachHang.Text == "" || txtTenKhachHang.Text == "" || txtSoDienThoai.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!");
                    return;
                }
                if (txtMaKhachHang.Text.Length > 10)
                {
                    MessageBox.Show("Mã khách hàng không được quá 10 ký tự!");
                    return;
                }
                if (KhachHang_BUS.TimKhachHangTheoTen(txtMaKhachHang.Text) != null)
                {
                    MessageBox.Show("Tên khách hàng đã tồn tại!");
                    return;
                }
                KhachHang_DTO kh = new KhachHang_DTO();
                kh.SMaKH = txtMaKhachHang.Text;
                kh.STenKH = txtTenKhachHang.Text;
                kh.SSDT = txtSoDienThoai.Text;
                kh.SDiaChi=txtDiaChi.Text;

                

                KhachHang_BUS.ThemKhachHang(kh);
                MessageBox.Show("Thêm thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


            HienThiDSKhachHangLenDatagrid();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtMaKhachHang.Text == "" || txtTenKhachHang.Text == "" || txtSoDienThoai.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!");
                    return;
                }
                if (txtMaKhachHang.Text.Length > 10)
                {
                    MessageBox.Show("Mã khách hàng không được quá 10 ký tự!");
                    return;
                }

               KhachHang_DTO kh = new KhachHang_DTO();
                kh.SMaKH = txtMaKhachHang.Text;
                kh.STenKH = txtTenKhachHang.Text;
                kh.SSDT = txtSoDienThoai.Text;
                kh.SDiaChi = txtDiaChi.Text;
                

                string Mess;
                KhachHang_BUS.SuaKhachHang(kh, out Mess);
                MessageBox.Show("Sửa thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


            HienThiDSKhachHangLenDatagrid();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            KhachHang_DTO kh = new KhachHang_DTO();
            kh.SMaKH = txtMaKhachHang.Text;
            if (KhachHang_BUS.XoaKhachHang(kh.SMaKH) == false)
            {
                MessageBox.Show("Không xóa được khách hàng có mã " + kh.SMaKH);
                return;
            }
            else
            {
                HienThiDSKhachHangLenDatagrid();
                MessageBox.Show("Xóa khách hàng thành công!");
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string ten = txtTenKhachHang.Text;
            List<KhachHang_DTO> lstKhachHang = KhachHang_BUS.TimKhachHangTheoTen(ten);
            if (lstKhachHang == null)
            {
                MessageBox.Show("Không tìm thấy khách hàng nào có tên" + ten);
                return;
            }
            dvgKhachHang.DataSource = lstKhachHang;
        }

        private void dvgKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
