using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class PhieuNhap_DTO
    {
        private string sMaPN;
        public string SMaPN
        {
            get { return sMaPN; }
            set { sMaPN = value; }
        }

        private DateTime dtNgayNhap;
        public DateTime DtNgayNhap
        {
            get { return dtNgayNhap; }
            set { dtNgayNhap = value; }
        }

        private string sMaNCC;
        public string SMaNCC
        {
            get { return sMaNCC; }
            set { sMaNCC = value; }
        }

        private string sMaNV;
        public string SMaNV
        {
            get { return sMaNV; }
            set { sMaNV = value; }
        }

        private decimal dTongTien;
        public decimal DTongTien
        {
            get { return dTongTien; }
            set { dTongTien = value; }
        }
    }
}
