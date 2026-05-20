using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Khuyenmai
{
    public string MaKhuyenMai { get; set; } = null!;

    public string? TenKhuyenMai { get; set; }

    public string? HinhAnh { get; set; }

    public DateOnly? TuNgay { get; set; }

    public DateOnly? DenNgay { get; set; }

    public decimal? GiamGiaVe { get; set; }

    public string? NoiDung { get; set; }

    public virtual ICollection<Hoadonbanve> Hoadonbanves { get; set; } = new List<Hoadonbanve>();
}
