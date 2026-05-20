using System;
using System.Collections.Generic;

namespace quanlirapphim.Models;

public partial class Thanhvien
{
    public string MaThanhVien { get; set; } = null!;

    public string? TaiKhoan { get; set; }

    public string? MatKhau { get; set; }

    public string? AnhDaiDien { get; set; }

    public DateTime? NgayThamGia { get; set; }

    public string? HoTen { get; set; }

    public DateTime? NgaySinh { get; set; }

    public bool? GioiTinh { get; set; }

    public string? Cmnd { get; set; }

    public string? Email { get; set; }

    public string? Sdt { get; set; }

    public string? DiaChi { get; set; }

    public bool? TrangThai { get; set; }

    public decimal? DiemTichLuy { get; set; }

    public int? CapDo { get; set; }

    public virtual ICollection<Hoadonbanve> HoadonbanveMaNhanVienNavigations { get; set; } = new List<Hoadonbanve>();

    public virtual ICollection<Hoadonbanve> HoadonbanveMaThanhVienNavigations { get; set; } = new List<Hoadonbanve>();
}
