using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NhanVien_DTO
    {
        private string sMaNV;
        public string SMaNV
        {
            get { return sMaNV; }
            set { sMaNV = value; }
        }
        
        private string sHoLot;
        public string SHoLot
        {
            get { return sHoLot; }
            set { sHoLot = value; }
        }

        private string sTen;
        public string STen
        {
            get { return sTen; }
            set { sTen = value; }
        }
        private DateTime dtNgaySinh;
        public DateTime DtNgaySinh
        {
            get { return dtNgaySinh; }
            set { dtNgaySinh = value; }
        }
        private string sSDT;
        public string SSDT
        {
            get { return sSDT; }
            set { sSDT = value; }
        }
        private string sQueQuan;
        public string SQueQuan
        {
            get { return sQueQuan; }
            set { sQueQuan = value; }
        }

    }
    
}

