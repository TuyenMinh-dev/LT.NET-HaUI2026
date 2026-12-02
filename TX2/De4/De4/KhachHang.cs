using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace De4
{
    public class KhachHang
    {
        public string MaKH { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgayMua { get; set; }
        public string KhuVuc { get; set; } = "";
        public int SLBan { get; set; }

        public int HoaHong
        {
            get
            {
                if (SLBan < 100) return 1000;
                else return 2000;
            }
        }
    }
}
