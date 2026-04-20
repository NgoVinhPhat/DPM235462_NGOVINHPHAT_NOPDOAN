using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietHoaDon_DTO
    {
        private string sMaHD;
        private string sMaCTSP;
        private int iSoLuong;
        private decimal dDonGia;

        public string SMaHD { get { return sMaHD; } set { sMaHD = value; } }
        public string SMaCTSP { get { return sMaCTSP; } set { sMaCTSP = value; } }
        public int ISoLuong { get { return iSoLuong; } set { iSoLuong = value; } }
        public decimal DDonGia
        {
            get { return dDonGia; }
            set { dDonGia = value; }
        }
    }
}
