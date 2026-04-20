using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietPhieuNhap_DTO
    {
        private string sMaPN;
        public string SMaPN
        {
            get { return sMaPN; }
            set { sMaPN = value; }
        }

        //private string sMaCTSP;
        /*public string SMaCTSP
        {
            get { return sMaCTSP; }
            set { sMaCTSP = value; }
        }*/

        private int iSoLuongNhap;
        public int ISoLuongNhap
        {
            get { return iSoLuongNhap; }
            set { iSoLuongNhap = value; }
        }

        private decimal dGiaNhap;
        public decimal DGiaNhap
        {
            get { return dGiaNhap; }
            set { dGiaNhap = value; }
        }

        public ChiTietPhieuNhap_DTO() { }

        public ChiTietPhieuNhap_DTO(string maPN, string maCTSP, int soLuong, decimal giaNhap)
        {
            this.sMaPN = maPN;
            //this.sMaCTSP = maCTSP;
            this.iSoLuongNhap = soLuong;
            this.dGiaNhap = giaNhap;
        }
        public string SMaSP { get; set; } // Thêm dòng này để lưu Mã sản phẩm
        public string STenSP { get; set; } // Thêm dòng này để lưu Mã sản phẩm
    }
}
