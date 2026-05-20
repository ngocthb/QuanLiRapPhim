namespace quanlirapphim.DTOs.Request
{
    public class SeedDataModel
    {
        public List<CategorySeedModel>? categories { get; set; }
        public List<RoomSeedModel>? rooms { get; set; }
        public List<MovieSeedModel>? movies { get; set; }
        public List<ShowtimeSeedModel>? showtimes { get; set; }
       public List<VoucherSeedModel>? vouchers { get; set; }
        public List<AccountSeedModel>? accounts { get; set; }
    }

    public class CategorySeedModel
    {
        public string? MaTheLoai { get; set; }
        public string? TenTheLoai { get; set; }
    }

    public class RoomSeedModel
    {
        public string? MaPhong { get; set; }
        public string? TenPhong { get; set; }
        public int? TongSoGhe { get; set; }
    }

    public class MovieSeedModel
    {
        public string? MaPhim { get; set; }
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
    }

    public class ShowtimeSeedModel
    {
        public string? MaXuatChieu { get; set; }
        public string? MaPhim { get; set; }
        public string? PhongChieu { get; set; }
        public TimeOnly? XuatChieu { get; set; }
    }

    public class VoucherSeedModel
    {
        public string? MaKhuyenMai { get; set; }
        public string? TenKhuyenMai { get; set; }
        public string? HinhAnh { get; set; }
        public DateOnly? TuNgay { get; set; }
        public DateOnly? DenNgay { get; set; }
        public decimal? GiamGiaVe { get; set; }
        public string? NoiDung { get; set; }
    }

    public class AccountSeedModel
    {
        public string? MaThanhVien { get; set; }
        public string? TaiKhoan { get; set; }
        public string? MatKhau { get; set; }
        public string? HoTen { get; set; }
        public int? CapDo { get; set; }
        public bool? TrangThai { get; set; }
        public string? Email { get; set; }
        public string? Sdt { get; set; }
        public string? DiaChi { get; set; }
    }
}
