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
    public class HoaDon_BUS
    {
        public static DataTable LayDS() => HoaDon_DAO.LayDSHoaDon();

        public static bool Them(HoaDon_DTO hd)
        {
            return HoaDon_DAO.ThemHoaDon(hd);
        }
        public static bool LuuHoaDon(string maHD, DateTime ngay, string maKH, string maNV, double tong)
        {
            // Truyền tiếp 5 tham số xuống DAO
            return HoaDon_DAO.LuuHoaDon(maHD, ngay, maKH, maNV, tong);
        }
        public static string SinhMaTuDong()
        {
            string maCu = HoaDon_DAO.LayMaHDLonNhat();
            if (string.IsNullOrEmpty(maCu))
            {
                return "HD_01"; // Nếu chưa có hóa đơn nào thì bắt đầu từ 01
            }

            // Tách chuỗi "HD_02" lấy phần số "02"
            // maCu.Substring(3) sẽ lấy từ vị trí thứ 3 trở đi
            int soHienTai = int.Parse(maCu.Substring(3));
            int soMoi = soHienTai + 1;

            // Trả về định dạng HD_ kèm số đã tăng, "D2" giúp giữ định dạng 2 chữ số (01, 02...)
            return "HD_" + soMoi.ToString("D2");
        }
        public static bool XoaHoaDon(string maHD)
        {
            // BUS gọi sang DAO
            return DAO.HoaDon_DAO.XoaHoaDon(maHD);
        }
        public static DataTable TimKiemTheoKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            return DAO.HoaDon_DAO.TimKiemTheoKhoangNgay(tuNgay, denNgay);
        }
    }
}
