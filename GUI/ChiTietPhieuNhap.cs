using BUS;
using DTO;
using System;
using System.Windows.Forms;
using DAO; // Bắt buộc phải có dòng này để GUI hiểu được SanPham_DAO
namespace GUI
{
    public partial class ChiTietPhieuNhap : Form
    {
        private PhieuNhap_DTO _phieuSelected;

        public ChiTietPhieuNhap(PhieuNhap_DTO pn)
        {
            InitializeComponent();
            this._phieuSelected = pn;
        }

        private void ChiTietPhieuNhap_Load(object sender, EventArgs e)
        {
            txtMaPhieuNhap.Text = _phieuSelected.SMaPN;
            txtMaPhieuNhap.ReadOnly = true;
            HienThiThongTinPhieuChon();
        }

        private void HienThiThongTinPhieuChon()
        {
            dgvChiTietPhieuNhap.Columns.Clear();
            dgvChiTietPhieuNhap.Columns.Add("SMaPN", "Mã Phiếu Nhập");
            dgvChiTietPhieuNhap.Columns.Add("DtNgayNhap", "Ngày Nhập");
            dgvChiTietPhieuNhap.Columns.Add("SMaNCC", "Mã NCC");
            dgvChiTietPhieuNhap.Columns.Add("SMaNV", "Mã NV");
            dgvChiTietPhieuNhap.Columns.Add("ISoLuong", "Số Lượng");
            dgvChiTietPhieuNhap.Columns.Add("DGia", "Giá Nhập");
            dgvChiTietPhieuNhap.Columns.Add("SMaSP", "Mã sản phẩm");
            dgvChiTietPhieuNhap.Columns.Add("STenSP", "Tên sản phẩm");

            dgvChiTietPhieuNhap.Rows.Add(
                _phieuSelected.SMaPN,
                _phieuSelected.DtNgayNhap.ToString("dd/MM/yyyy"),
                _phieuSelected.SMaNCC,
                _phieuSelected.SMaNV,
                "0", "", "", ""
            );

            dgvChiTietPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string mess = "";
            string maSP = txtMaSP.Text.Trim();
            string tenSP = txtTenSP.Text.Trim();

            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(maSP) || string.IsNullOrEmpty(tenSP))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên sản phẩm!");
                return;
            }

            // 2. KHẮC PHỤC LỖI KHÓA NGOẠI: Kiểm tra và thêm nhanh sản phẩm nếu chưa có
            if (!SanPham_DAO.KiemTraSanPhamTonTai(maSP))
            {
                if (!SanPham_DAO.ThemNhanhSanPham(maSP, tenSP))
                {
                    MessageBox.Show("Lỗi...khi khởi tạo sản phẩm mới vào danh mục!");
                    return;
                }
            }

            // 3. KHẮC PHỤC LỖI FORMAT: Dùng TryParse để không bị văng khi để trống ô số
            int soLuong;
            decimal giaNhap;
            if (!int.TryParse(txtSoLuongNhap.Text, out soLuong)) soLuong = 0;
            if (!decimal.TryParse(txtGiaNhap.Text, out giaNhap)) giaNhap = 0;

            // 4. Đóng gói DTO
            ChiTietPhieuNhap_DTO ctpn = new ChiTietPhieuNhap_DTO
            {
                SMaPN = _phieuSelected.SMaPN,
                SMaSP = maSP, 
                ISoLuongNhap = soLuong,
                DGiaNhap = giaNhap
            };

            // 5. Lưu chi tiết (Truyền đủ 2 tham số: ctpn và out mess)
            if (ChiTietPhieuNhap_BUS.LuuChiTietPhieuNhap(ctpn, out mess))
            {
                MessageBox.Show("Đã lưu chi tiết phiếu nhập thành công!");

                // Mở form Sản phẩm và đổ dữ liệu sang để hoàn thiện nốt (Phân loại, Mô tả...)
                SanPham fSP = new SanPham(maSP, tenSP);
                fSP.Show();
            }
            else
            {
                MessageBox.Show(mess, "Lỗi");
            }
        }
    


        // Cập nhật GridView theo thời gian thực khi đang gõ
        private void txtSoLuongNhap_TextChanged(object sender, EventArgs e) => dgvChiTietPhieuNhap.Rows[0].Cells["ISoLuong"].Value = txtSoLuongNhap.Text;
        private void txtGiaNhap_TextChanged(object sender, EventArgs e) => dgvChiTietPhieuNhap.Rows[0].Cells["DGia"].Value = txtGiaNhap.Text;
        private void txtMaSP_TextChanged(object sender, EventArgs e) => dgvChiTietPhieuNhap.Rows[0].Cells["SMaSP"].Value = txtMaSP.Text;
        private void txtTenSP_TextChanged(object sender, EventArgs e) => dgvChiTietPhieuNhap.Rows[0].Cells["STenSP"].Value = txtTenSP.Text;

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo đối tượng form Sản phẩm
            // (Đảm bảo tên class Form của bạn là SanPham như trong image_ab48ab.png)
            SanPham fSP = new SanPham();

            // 2. Hiển thị form lên
            fSP.Show();

            // Lưu ý: Nếu muốn người dùng phải đóng form SP mới quay lại được form Chi tiết, 
            // bạn hãy dùng: fSP.ShowDialog()
        }
    }
}