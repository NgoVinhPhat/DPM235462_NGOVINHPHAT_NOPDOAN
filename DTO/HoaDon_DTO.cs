using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HoaDon_DTO
    {
        private string sMaHD;
        private DateTime dNgayLap;
        private string sMaKH;
        private string sMaNV;
        private decimal dTongTien;

        public string SMaHD { get { return sMaHD; } set { sMaHD = value; } }
        public DateTime DNgayLap { get { return dNgayLap; } set { dNgayLap = value; } }
        public string SMaKH { get { return sMaKH; } set { sMaKH = value; } }
        public string SMaNV { get { return sMaNV; } set { sMaNV = value; } }
        public decimal DTongTien { get { return dTongTien; } set { dTongTien = value; } }
    }
}
