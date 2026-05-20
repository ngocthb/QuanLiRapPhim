using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Phongchieu
{
    public string MaPhong { get; set; } = null!;

    public string? TenPhong { get; set; }

    public int? TongSoGhe { get; set; }

    public virtual ICollection<Ghe> Ghes { get; set; } = new List<Ghe>();

    public virtual ICollection<Xuatchieu> Xuatchieus { get; set; } = new List<Xuatchieu>();
}
