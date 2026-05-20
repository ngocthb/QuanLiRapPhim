using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Chitietxuatchieu
{
    public string MaChiTietXuatChieu { get; set; } = null!;

    public string? MaXuatChieu { get; set; }

    public string? MaGhe { get; set; }

    public bool? TrangThai { get; set; }

    public virtual ICollection<Chitietbanve> Chitietbanves { get; set; } = new List<Chitietbanve>();

    public virtual Ghe? MaGheNavigation { get; set; }

    public virtual Xuatchieu? MaXuatChieuNavigation { get; set; }
}
