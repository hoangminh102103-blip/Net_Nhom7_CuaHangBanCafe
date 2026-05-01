using System;
using System.Collections.Generic;

namespace Net_Nhom7_CuaHangBanCafe.Model;

public partial class NguyenLieu
{
    public int Id { get; set; }

    public string TenNguyenLieu { get; set; } = null!;

    public double? SoLuongTon { get; set; }

    public string? DonViTinh { get; set; }

    public int? IdNcc { get; set; }

    public virtual NhaCungCap? IdNccNavigation { get; set; }
}
