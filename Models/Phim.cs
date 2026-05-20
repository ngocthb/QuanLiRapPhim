using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Phim
{
    public string MaPhim { get; set; } = null!;

    public string? TenPhim { get; set; }

    public string? HinhAnh { get; set; }

    public DateTime? NgayDang { get; set; }

    public DateOnly? TuNgay { get; set; }

    public DateOnly? DenNgay { get; set; }

    public string? DienVien { get; set; }

    public string? DaoDien { get; set; }

    public string? Hang { get; set; }

    public int? ThoiLuong { get; set; }

    public int? PhienBan { get; set; }

    public string? Trailer { get; set; }

    public string? NoiDung { get; set; }

    public virtual ICollection<Chitiettheloai> Chitiettheloais { get; set; } = new List<Chitiettheloai>();

    public virtual ICollection<Xuatchieu> Xuatchieus { get; set; } = new List<Xuatchieu>();
}
