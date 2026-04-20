using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietSanPham_DTO
    {
        private string sMaCTSP;
        private string sMaSP;
        private int iSize;
        private string sMauSac;
        private int iSoLuongTon;

        public string SMaCTSP { get { return sMaCTSP; } set { sMaCTSP = value; } }
        public string SMaSP { get { return sMaSP; } set { sMaSP = value; } }
        public int ISize { get { return iSize; } set { iSize = value; } }
        public string SMauSac { get { return sMauSac; } set { sMauSac = value; } }
        public int ISoLuongTon { get { return iSoLuongTon; } set { iSoLuongTon = value; } }

    }
}
