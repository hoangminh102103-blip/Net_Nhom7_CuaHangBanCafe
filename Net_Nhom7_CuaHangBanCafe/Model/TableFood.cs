using System;
using System.Collections.Generic;

namespace Net_Nhom7_CuaHangBanCafe.Model;

public partial class TableFood
{
    public int Id { get; set; }

    public string TenBan { get; set; } = null!;

    public string? TrangThai { get; set; }

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
}
