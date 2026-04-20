using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SanPham_DTO
    {
        private string sMaSP;
        private string sTenSP;
        private string sPhanLoai;
        private decimal dGiaBan;
        private string sMoTa;

        public string SMaSP
        {
            get { return sMaSP; }
            set { sMaSP = value; }
        }

        public string STenSP
        {
            get { return sTenSP; }
            set { sTenSP = value; }
        }

        public string SPhanLoai
        {
            get { return sPhanLoai; }
            set { sPhanLoai = value; }
        }

        public decimal DGiaBan
        {
            get { return dGiaBan; }
            set { dGiaBan = value; }
        }

        public string SMoTa
        {
            get { return sMoTa; }
            set { sMoTa = value; }
        }
    }
}
