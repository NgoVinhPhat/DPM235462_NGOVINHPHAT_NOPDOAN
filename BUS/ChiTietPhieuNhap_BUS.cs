using DAO;
using DTO;
using System;
using System.Collections.Generic;

namespace BUS
{
    public class ChiTietPhieuNhap_BUS
    {
        // 1. Lấy toàn bộ danh sách chi tiết (Dùng cho các mục đích thống kê chung)
        public static List<ChiTietPhieuNhap_DTO> LayDSChiTietPhieuNhap()
        {
            return ChiTietPhieuNhap_DAO.LayDSChiTietPhieuNhap();
        }

        // 2. QUAN TRỌNG: Lấy chi tiết theo Mã Phiếu Nhập
        // Hàm này sẽ giúp DataGridView trên Form ChiTietPhieuNhap hiển thị đúng mặt hàng của PN01, PN02...
        public static List<ChiTietPhieuNhap_DTO> LayDSChiTietTheoMa(string maPN)
        {
            return ChiTietPhieuNhap_DAO.LayDSChiTietTheoMa(maPN);
        }

        // 3. Lưu chi tiết phiếu nhập (Có kiểm tra logic cơ bản)
        public static bool LuuChiTietPhieuNhap(ChiTietPhieuNhap_DTO ctpn, out string mess)
        {
            // Kiểm tra rỗng mã chi tiết sản phẩm
            /*if (string.IsNullOrWhiteSpace(ctpn.SMaCTSP))
            {
                mess = "Mã chi tiết sản phẩm không được để trống!";
                return false;
            }*/

            // Kiểm tra số lượng
            if (ctpn.ISoLuongNhap <= 0)
            {
                mess = "Số lượng nhập phải lớn hơn 0!";
                return false;
            }

            // Kiểm tra giá nhập
            if (ctpn.DGiaNhap < 0)
            {
                mess = "Giá nhập không được là số âm!";
                return false;
            }

            // Gọi xuống tầng DAO để thực thi lệnh INSERT vào SQL
            if (ChiTietPhieuNhap_DAO.LuuChiTietPhieuNhap(ctpn))
            {
                mess = "Thêm chi tiết phiếu nhập thất bại!";
                return true;
            }
            else
            {
                mess = "Thêm thành công vào danh mục sản phẩm.";
                return false;
            }
        }
    }
}