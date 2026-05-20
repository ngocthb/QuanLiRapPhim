using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Chitietbanve
{
    public string MaChiTietBanVe { get; set; } = null!;

    public string? MaHoaDon { get; set; }

    public string? MaChiTietXuatChieu { get; set; }

    public virtual Chitietxuatchieu? MaChiTietXuatChieuNavigation { get; set; }

    public virtual Hoadonbanve? MaHoaDonNavigation { get; set; }
}
