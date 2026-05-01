using System;
using System.Collections.Generic;

namespace Net_Nhom7_CuaHangBanCafe.Model;

public partial class HoaDon
{
    public int Id { get; set; }

    public DateTime? NgayVao { get; set; }

    public DateTime? NgayRa { get; set; }

    public int? IdBan { get; set; }

    public int? IdNhanVien { get; set; }

    public double? TongTien { get; set; }

    public int? Status { get; set; }

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

    public virtual TableFood? IdBanNavigation { get; set; }

    public virtual NhanVien? IdNhanVienNavigation { get; set; }
}
