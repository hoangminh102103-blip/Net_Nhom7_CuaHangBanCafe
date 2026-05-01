using System;
using System.Collections.Generic;

namespace Net_Nhom7_CuaHangBanCafe.Model;

public partial class Account
{
    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int? IdNhanVien { get; set; }

    public string? PhanQuyen { get; set; }

    public virtual NhanVien? IdNhanVienNavigation { get; set; }
}
