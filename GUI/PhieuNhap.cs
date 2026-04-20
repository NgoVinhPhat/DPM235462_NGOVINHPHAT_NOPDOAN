using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GUI
{
    public partial class PhieuNhap : Form
    {
        public PhieuNhap()
        {
            InitializeComponent();
            // Đảm bảo sự kiện DoubleClick được đăng ký bằng code (nếu trong Designer chưa chọn)
            dgvPhieuNhap.CellDoubleClick += dgvPhieuNhap_CellDoubleClick;
        }

        private void HienThiDSPhieuNhapLenDatagrid()
        {
            List<PhieuNhap_DTO> lstPhieuNhap = PhieuNhap_BUS.LayDSPhieuNhap();
            dgvPhieuNhap.DataSource = null;

            if (lstPhieuNhap != null)
            {
                dgvPhieuNhap.DataSource = lstPhieuNhap;

                dgvPhieuNhap.Columns["SMaPN"].HeaderText = "Mã Phiếu Nhập";
                dgvPhieuNhap.Columns["DtNgayNhap"].HeaderText = "Ngày Nhập";
                dgvPhieuNhap.Columns["SMaNCC"].HeaderText = "Mã Nhà Cung Cấp";
                dgvPhieuNhap.Columns["SMaNV"].HeaderText = "Mã Nhân Viên";
                dgvPhieuNhap.Columns["DTongTien"].HeaderText = "Tổng Tiền";

                dgvPhieuNhap.Columns["DTongTien"].DefaultCellStyle.Format = "N0";
            }
        }

        private void PhieuNhap_Load(object sender, EventArgs e)
        {
            HienThiDSPhieuNhapLenDatagrid();
        }

        // Sự kiện DoubleClick để mở Form Chi Tiết
        

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaPhieuNhap.Text))
                {
                    MessageBox.Show("Vui lòng nhập Mã phiếu!");
                    return;
                }

                PhieuNhap_DTO pn = new PhieuNhap_DTO();
                pn.SMaPN = txtMaPhieuNhap.Text;
                pn.DtNgayNhap = dtpNgayNhap.Value;
                pn.SMaNCC = txtMaNhaCungCap.Text;
                pn.SMaNV = txtMaNhanVien.Text;

                decimal tongTien = 0;
                decimal.TryParse(txtTongTien.Text, out tongTien);
                pn.DTongTien = tongTien;

                string mess;
                if (PhieuNhap_BUS.ThemPhieuNhap(pn, out mess))
                {
                    MessageBox.Show(mess, "Thông báo");
                    HienThiDSPhieuNhapLenDatagrid();
                }
                else
                {
                    MessageBox.Show(mess, "Lỗi");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void dgvPhieuNhap_Click(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.SelectedRows.Count > 0)
            {
                DataGridViewRow r = dgvPhieuNhap.SelectedRows[0];
                txtMaPhieuNhap.Text = r.Cells["SMaPN"].Value?.ToString();
                dtpNgayNhap.Value = Convert.ToDateTime(r.Cells["DtNgayNhap"].Value);
                txtMaNhaCungCap.Text = r.Cells["SMaNCC"].Value?.ToString();
                txtMaNhanVien.Text = r.Cells["SMaNV"].Value?.ToString();
                txtTongTien.Text = r.Cells["DTongTien"].Value?.ToString();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaNhaCungCap.Clear();
            txtMaNhanVien.Clear();
            txtMaPhieuNhap.Clear();
            txtTongTien.Clear();
        }

        private void dgvPhieuNhap_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Chỉ chạy khi click vào dòng dữ liệu (RowIndex >= 0), không phải tiêu đề
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhieuNhap.Rows[e.RowIndex];

                PhieuNhap_DTO pnSelected = new PhieuNhap_DTO();
                pnSelected.SMaPN = row.Cells["SMaPN"].Value.ToString();
                pnSelected.DtNgayNhap = Convert.ToDateTime(row.Cells["DtNgayNhap"].Value);
                pnSelected.SMaNCC = row.Cells["SMaNCC"].Value.ToString();
                pnSelected.SMaNV = row.Cells["SMaNV"].Value.ToString();
                pnSelected.DTongTien = Convert.ToDecimal(row.Cells["DTongTien"].Value);

                // Sử dụng using để đảm bảo Form được giải phóng hoàn toàn sau khi đóng
                using (ChiTietPhieuNhap f = new ChiTietPhieuNhap(pnSelected))
                {
                    f.ShowDialog();
                }

                // Load lại bảng
                HienThiDSPhieuNhapLenDatagrid();
            }
        }

        // ... Các nút Xóa, Sửa giữ nguyên logic cũ của bạn ...
    }
}