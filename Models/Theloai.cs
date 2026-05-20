using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Theloai
{
    public string MaTheLoai { get; set; } = null!;

    public string? TenTheLoai { get; set; }

    public virtual ICollection<Chitiettheloai> Chitiettheloais { get; set; } = new List<Chitiettheloai>();
}
