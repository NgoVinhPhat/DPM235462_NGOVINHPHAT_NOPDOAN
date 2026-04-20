using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class ChiTietSanPham_BUS
    {
        // 1. Lấy danh sách đầy đủ Tên SP và Giá (Dùng cho Form Hóa Đơn - Bán hàng)
        public static DataTable LayDS()
        {
            return ChiTietSanPham_DAO.LayDSChiTietDeBan();
        }

        // 2. Lấy toàn bộ bảng Chi tiết (Dùng cho Form Chi Tiết Sản Phẩm - Quản lý)
        public static DataTable LayDSChiTietSP()
        {
            return ChiTietSanPham_DAO.LayDSChiTietSP();
        }

        // 3. Hàm tìm kiếm theo tên giày
        public static DataTable TimKiem(string ten)
        {
            return ChiTietSanPham_DAO.TimKiemTheoTen(ten);
        }

        // 4. Hàm trừ tồn kho khi bán hàng
        public static bool TruTonKho(string maCT, int slMua)
        {
            return ChiTietSanPham_DAO.TruTonKho(maCT, slMua);
        }

        // 5. Hàm Thêm mới biến thể (Kết nối nút Lưu trên Form Chi tiết)
        public static bool Them(string ma, string maSP, int size, string mau, int ton)
        {
            return ChiTietSanPham_DAO.ThemChiTietSP(ma, maSP, size, mau, ton);
        }

        // 6. Hàm Sửa thông tin biến thể
        public static bool Sua(string ma, string maSP, int size, string mau, int ton)
        {
            return ChiTietSanPham_DAO.SuaChiTietSP(ma, maSP, size, mau, ton);
        }

        // 7. Hàm Xóa biến thể
        public static bool Xoa(string ma)
        {
            return ChiTietSanPham_DAO.XoaChiTietSP(ma);
        }

        // 8. Hàm lấy mã mới tự động (VD: CT06)
        public static string GetMaMoi()
        {
            return ChiTietSanPham_DAO.TaoMaMoi();
        }

        // 9. Hàm cập nhật tồn kho (Dùng chung cho cộng/trừ nếu cần)
        public static bool CapNhatTon(string ma, int sl)
        {
            return ChiTietSanPham_DAO.CapNhatTonKho(ma, sl);
        }
    }
}
