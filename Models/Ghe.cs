using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Ghe
{
    public string MaGhe { get; set; } = null!;

    public string? HangGhe { get; set; }

    public string? CotGhe { get; set; }

    public int? SoGhe { get; set; }

    public int? LoaiGhe { get; set; }

    public decimal? Giaghe { get; set; }

    public string? MaPhong { get; set; }

    public virtual ICollection<Chitietxuatchieu> Chitietxuatchieus { get; set; } = new List<Chitietxuatchieu>();

    public virtual Phongchieu? MaPhongNavigation { get; set; }
}
