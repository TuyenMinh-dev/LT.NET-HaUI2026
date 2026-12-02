using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace De3
{
    public class DonHang
    {
        public string MaDon { get; set; } = "";
        public string TenSP { get; set; } = "";
        public DateTime NgayBan { get; set; }
        public string LoaiKhach { get; set; } = "";
        public string DanhMuc { get; set; } = "";
        public int SoLuong { get; set; }
        public double DonGia { get; set; }

        public double ThanhTien
        {
            get
            {
                if (LoaiKhach == "VIP")
                    return SoLuong * DonGia * 0.9;
                else

                    return SoLuong * DonGia;

            }
        }
        

        
    }
}
