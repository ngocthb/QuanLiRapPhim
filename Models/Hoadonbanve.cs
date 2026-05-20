using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Hoadonbanve
{
    public string MaHoaDon { get; set; } = null!;

    public DateTime? NgayLap { get; set; }

    public int? SoLuongVe { get; set; }

    public decimal? TongTien { get; set; }

    public TimeOnly? XuatChieu { get; set; }

    public string? MaThanhVien { get; set; }

    public string? MaNhanVien { get; set; }

    public string? MaKhuyenMai { get; set; }

    public bool? TrangThai { get; set; }

    public virtual ICollection<Chitietbanve> Chitietbanves { get; set; } = new List<Chitietbanve>();

    public virtual Khuyenmai? MaKhuyenMaiNavigation { get; set; }

    public virtual Thanhvien? MaNhanVienNavigation { get; set; }

    public virtual Thanhvien? MaThanhVienNavigation { get; set; }
}
