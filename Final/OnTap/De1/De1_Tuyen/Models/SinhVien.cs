using System;
using System.Collections.Generic;

namespace De1_Tuyen.Models;

public partial class SinhVien
{
    public int MaSv { get; set; }

    public string? HoTen { get; set; }

    public int? SoLanXs { get; set; }

    public double? TienThuong { get; set; }

    public int? MaKhoa { get; set; }

    public virtual KhoaTt? MaKhoaNavigation { get; set; }
}
