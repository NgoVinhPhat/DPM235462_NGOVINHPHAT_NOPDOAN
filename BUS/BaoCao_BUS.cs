using DAO;
using DTO;
using System;
using System.Data;
namespace BUS
{
    public class BaoCao_BUS
    {
        public static DataTable LayDuLieuBaoCao()
        {
            return BaoCao_DAO.LayDuLieuBaoCao();
        }
        public static DataTable LocBaoCaoTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            return BaoCao_DAO.LocBaoCaoTheoNgay(tuNgay, denNgay);
        }
    }
}