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
    public partial class ThanhToan : Form
    {
        public string MaKH_GiuCho = "KH01";
        public ThanhToan()
        {
            InitializeComponent();
        }
        // Hàm này dùng để nhận dữ liệu từ Form Hóa Đơn truyền sang
        public void NhanDuLieu(DataGridView dgvNguon)
        {
            // Bước 1: Xóa sạch hoàn toàn để chuẩn bị nhận dữ liệu mới
            dgvXacNhanGioHang.Columns.Clear();
            dgvXacNhanGioHang.Rows.Clear();

            // Bước 2: Tạo cột dựa theo dgvNguon từ Form Hóa đơn
            foreach (DataGridViewColumn col in dgvNguon.Columns)
            {
                dgvXacNhanGioHang.Columns.Add(col.Name, col.HeaderText);
            }

            // Bước 3: Chép dữ liệu từng dòng
            foreach (DataGridViewRow row in dgvNguon.Rows)
            {
                if (!row.IsNewRow)
                {
                    int n = dgvXacNhanGioHang.Rows.Add();
                    for (int i = 0; i < dgvNguon.ColumnCount; i++)
                    {
                        dgvXacNhanGioHang.Rows[n].Cells[i].Value = row.Cells[i].Value;
                    }
                }
            }

            // Bước 4: Chỉnh giao diện cho đẹp
            dgvXacNhanGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXacNhanGioHang.AllowUserToAddRows = false;
        }

            private void txtSoTienKhachDua_TextChanged(object sender, EventArgs e)
            {
            // Ngắt sự kiện để tránh vòng lặp vô hạn
            txtSoTienKhachDua.TextChanged -= txtSoTienKhachDua_TextChanged;

            try
            {
                // 1. Lấy số thuần túy từ ô Khách đưa (Chỉ giữ lại các con số)
                string rawKhachDua = new string(txtSoTienKhachDua.Text.Where(char.IsDigit).ToArray());

                if (decimal.TryParse(rawKhachDua, out decimal soKhachDua))
                {
                    // Tự động chấm theo kiểu VN và đưa con trỏ về cuối
                    txtSoTienKhachDua.Text = soKhachDua.ToString("N0").Replace(",", ".");
                    txtSoTienKhachDua.SelectionStart = txtSoTienKhachDua.Text.Length;

                    // 2. Lấy số thuần túy từ ô Phải trả
                    string rawPhaiTra = new string(txtSoTienPhaiTra.Text.Where(char.IsDigit).ToArray());

                    if (decimal.TryParse(rawPhaiTra, out decimal soPhaiTra))
                    {
                        decimal traLai = soKhachDua - soPhaiTra;

                        // 3. Hiển thị kết quả trả lại
                        if (traLai < 0)
                        {
                            txtSoTienTraLai.Text = "Khách đưa không đủ " + Math.Abs(traLai).ToString("N0").Replace(",", ".") + " VND";
                            txtSoTienTraLai.ForeColor = Color.Red; // Đổi màu đỏ nếu thiếu tiền
                        }
                        else
                        {
                            txtSoTienTraLai.Text = traLai.ToString("N0").Replace(",", ".") + " VND";
                            txtSoTienTraLai.ForeColor = Color.Green; // Đổi màu xanh nếu đủ/thừa tiền
                        }
                    }
                }
                else
                {
                    txtSoTienTraLai.Text = "0 VND";
                    if (string.IsNullOrEmpty(rawKhachDua)) txtSoTienKhachDua.Text = "";
                }
            }
            catch
            {
                txtSoTienTraLai.Text = "Lỗi tính toán";
            }
            finally
            {
                // Gắn lại sự kiện
                txtSoTienKhachDua.TextChanged += txtSoTienKhachDua_TextChanged;
            }
        }

        private void txtSoTienKhachDua_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Cho phép: số, phím xóa (backspace), dấu phẩy (,) và dấu chấm (.)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != ','))
            {
                e.Handled = true;
            }

            // Chỉ cho phép nhập 1 dấu chấm/phẩy duy nhất (nếu là số thập phân)
            if ((e.KeyChar == '.' || e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf('.') > -1 || (sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (txtSoTienTraLai.Text.Contains("không đủ") || string.IsNullOrEmpty(txtSoTienKhachDua.Text))
            {
                MessageBox.Show("Khách chưa thanh toán đủ tiền!");
                return;
            }

            try
            {
                string maHD = txtMaHD.Text.Trim();
                string rawTongTien = new string(txtSoTienPhaiTra.Text.Where(char.IsDigit).ToArray());
                double tongTien = double.Parse(rawTongTien);

                // Lấy MaKH từ biến giữ chỗ (mặc định KH01 nếu trống) và MaNV (mặc định NV01)
                string maKH = string.IsNullOrEmpty(MaKH_GiuCho) ? "KH01" : MaKH_GiuCho;
                string maNV = "NV01";

                // 1. Lưu Hóa Đơn (Bảng cha)
                // GUI gọi BUS (Đã khớp 5 tham số)
                bool kqHD = BUS.HoaDon_BUS.LuuHoaDon(maHD, DateTime.Now, maKH, "NV01", tongTien);

                if (kqHD)
                {
                    // 2. Lưu Chi Tiết Hóa Đơn (Bảng con)
                    foreach (DataGridViewRow row in dgvXacNhanGioHang.Rows)
                    {
                        if (row.Cells["MaCT"].Value != null)
                        {
                            string maCT = row.Cells["MaCT"].Value.ToString();
                            int sl = int.Parse(row.Cells["SoLuong"].Value.ToString());

                            // Lọc sạch giá trước khi parse (tránh lỗi dấu chấm/phẩy)
                            string rawGia = new string(row.Cells["DonGia"].Value.ToString().Where(char.IsDigit).ToArray());
                            double gia = double.Parse(rawGia);

                            // Lưu vào DB
                            BUS.ChiTietHoaDon_BUS.LuuChiTiet(maHD, maCT, sl, gia);

                            // Cập nhật kho
                            BUS.ChiTietSanPham_BUS.TruTonKho(maCT, sl);
                        }
                    }

                    MessageBox.Show("Thanh toán thành công! ");
                    this.DialogResult = DialogResult.OK; // Gửi tín hiệu về Form HoaDon để làm mới GridView
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Lỗi: Không thể tạo hóa đơn. Kiểm tra mã trùng hoặc dữ liệu khách hàng.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        private void btnLuuHD_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu và dọn dẹp chuỗi
            string maHD = txtMaHD.Text.Trim();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Mã hóa đơn không được để trống!");
                return;
            }

            // 2. Kiểm tra tiền khách đưa (Tránh lỗi FormatException)
            if (txtSoTienTraLai.Text.Contains("không đủ") || string.IsNullOrEmpty(txtSoTienKhachDua.Text))
            {
                MessageBox.Show("Khách chưa thanh toán đủ tiền!");
                return;
            }

            try
            {
                // 3. Lấy các thông tin cần thiết
                string maKH = string.IsNullOrEmpty(MaKH_GiuCho) ? "KH01" : MaKH_GiuCho;
                string maNV = "NV01";

                // Lọc sạch số tổng tiền
                string rawTongTien = new string(txtSoTienPhaiTra.Text.Where(char.IsDigit).ToArray());
                double tongTien = double.TryParse(rawTongTien, out double res) ? res : 0;

                // --- QUAN TRỌNG: KIỂM TRA TRÙNG MÃ TRƯỚC KHI LƯU ---
                // Giả sử bạn có hàm KiemTraTrungMa trong BUS
                // if (BUS.HoaDon_BUS.KiemTraTrungMa(maHD)) { 
                //    MessageBox.Show("Mã hóa đơn này đã tồn tại! Vui lòng đổi mã khác."); 
                //    return; 
                // }

                // 4. TIẾN HÀNH LƯU (Sử dụng Transaction ngầm)
                bool kqHoaDon = BUS.HoaDon_BUS.LuuHoaDon(maHD, DateTime.Now, maKH, maNV, tongTien);

                if (kqHoaDon)
                {
                    int dongThanhCong = 0;
                    foreach (DataGridViewRow row in dgvXacNhanGioHang.Rows)
                    {
                        if (row.Cells["MaCT"].Value != null)
                        {
                            string maCT = row.Cells["MaCT"].Value.ToString();
                            int sl = int.Parse(row.Cells["SoLuong"].Value.ToString());

                            // Lọc đơn giá an toàn
                            string rawGia = new string(row.Cells["DonGia"].Value.ToString().Where(char.IsDigit).ToArray());
                            double gia = double.Parse(rawGia);

                            // Lưu chi tiết và trừ tồn kho
                            BUS.ChiTietHoaDon_BUS.LuuChiTiet(maHD, maCT, sl, gia);
                            BUS.ChiTietSanPham_BUS.TruTonKho(maCT, sl);
                            dongThanhCong++;
                        }
                    }

                    MessageBox.Show($"Thanh toán thành công hóa đơn {maHD}!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Lỗi này thường do trùng PK (Mã HD) trong Database
                    MessageBox.Show("Lỗi: Mã hóa đơn đã tồn tại hoặc vi phạm ràng buộc dữ liệu.\nVui lòng kiểm tra lại mã HD_xx.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }
    }
    
}
