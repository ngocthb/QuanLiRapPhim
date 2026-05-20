using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Chitiettheloai
{
    public string MaChiTietTheLoai { get; set; } = null!;

    public string? MaPhim { get; set; }

    public string? MaTheLoai { get; set; }

    public virtual Phim? MaPhimNavigation { get; set; }

    public virtual Theloai? MaTheLoaiNavigation { get; set; }
}
