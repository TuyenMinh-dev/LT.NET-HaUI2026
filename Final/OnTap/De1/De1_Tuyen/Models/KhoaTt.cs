using System;
using System.Collections.Generic;

namespace De1_Tuyen.Models;

public partial class KhoaTt
{
    public int MaKhoa { get; set; }

    public string? TenKhoa { get; set; }

    public virtual ICollection<SinhVien> SinhViens { get; set; } = new List<SinhVien>();
}
