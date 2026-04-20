using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class TaiKhoan_DTO
    {
       
        private int iMaTK;
        private string sTenDangNhap;
        private string sMatKhau;
        private int iMaQuyen;
        private string sMaNV;
        private string sTrangThai;

        public int IMaTK { get => iMaTK; set => iMaTK = value; } 

        public string STenDangNhap { get => sTenDangNhap; set => sTenDangNhap = value; } 

        public string SMatKhau { get => sMatKhau; set => sMatKhau = value; }

        public int IMaQuyen { get => iMaQuyen; set => iMaQuyen = value; } 

        public string SMaNV { get => sMaNV; set => sMaNV = value; } 

        public string STrangThai { get => sTrangThai; set => sTrangThai = value; } 

        
        public TaiKhoan_DTO() { }
        public TaiKhoan_DTO(int maTK, string tenDangNhap, string matKhau, int maQuyen, string maNV, string trangThai)
        {
            this.IMaTK = maTK;
            this.STenDangNhap = tenDangNhap;
            this.SMatKhau = matKhau;
            this.IMaQuyen = maQuyen;
            this.SMaNV = maNV;
            this.STrangThai = trangThai;
        }
    }
}
