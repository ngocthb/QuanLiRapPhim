using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Xuatchieu
{
    public string MaXuatChieu { get; set; } = null!;

    public string? MaPhim { get; set; }

    public string? PhongChieu { get; set; }

    public TimeOnly? XuatChieu1 { get; set; }

    public virtual ICollection<Chitietxuatchieu> Chitietxuatchieus { get; set; } = new List<Chitietxuatchieu>();

    public virtual Phim? MaPhimNavigation { get; set; }

    public virtual Phongchieu? PhongChieuNavigation { get; set; }
}
