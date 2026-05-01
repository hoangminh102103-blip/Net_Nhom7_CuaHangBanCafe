using System;
using System.Collections.Generic;

namespace Net_Nhom7_CuaHangBanCafe.Model;

public partial class NhaCungCap
{
    public int Id { get; set; }

    public string TenNcc { get; set; } = null!;

    public string? Sdt { get; set; }

    public string? DiaChi { get; set; }

    public virtual ICollection<NguyenLieu> NguyenLieus { get; set; } = new List<NguyenLieu>();
}
