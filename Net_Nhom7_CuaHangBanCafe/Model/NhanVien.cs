using System;
using System.Collections.Generic;

namespace Net_Nhom7_CuaHangBanCafe.Model;

public partial class NhanVien
{
    public int Id { get; set; }

    public string TenNhanVien { get; set; } = null!;

    public string? Sdt { get; set; }

    public string? ChucVu { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? TrangThai { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
}
