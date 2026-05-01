using System;
using System.Collections.Generic;

namespace Net_Nhom7_CuaHangBanCafe.Model;

public partial class SanPham
{
    public int Id { get; set; }

    public string TenSanPham { get; set; } = null!;

    public int? IdDanhMuc { get; set; }

    public double? Gia { get; set; }

    public string? HinhAnh { get; set; }

    public string? TrangThai { get; set; }

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

    public virtual DanhMuc? IdDanhMucNavigation { get; set; }
}
