using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using quanlirapphim.Models;

namespace quanlirapphim.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Chitietbanve> Chitietbanves { get; set; }

    public virtual DbSet<Chitiettheloai> Chitiettheloais { get; set; }

    public virtual DbSet<Chitietxuatchieu> Chitietxuatchieus { get; set; }

    public virtual DbSet<Ghe> Ghes { get; set; }

    public virtual DbSet<Hoadonbanve> Hoadonbanves { get; set; }

    public virtual DbSet<Khuyenmai> Khuyenmais { get; set; }

    public virtual DbSet<Phim> Phims { get; set; }

    public virtual DbSet<Phongchieu> Phongchieus { get; set; }

    public virtual DbSet<Thanhvien> Thanhviens { get; set; }

    public virtual DbSet<Theloai> Theloais { get; set; }

    public virtual DbSet<Xuatchieu> Xuatchieus { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=LAPTOP-ALI8H9M4;Initial Catalog=QUANLIRAPCHIEUPHIM;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chitietbanve>(entity =>
        {
            entity.HasKey(e => e.MaChiTietBanVe).HasName("PK__CHITIETB__FF2353D2E7570EC3");

            entity.ToTable("CHITIETBANVE");

            entity.Property(e => e.MaChiTietBanVe)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.MaChiTietXuatChieu).HasMaxLength(50);
            entity.Property(e => e.MaHoaDon).HasMaxLength(50);

            entity.HasOne(d => d.MaChiTietXuatChieuNavigation).WithMany(p => p.Chitietbanves)
                .HasForeignKey(d => d.MaChiTietXuatChieu)
                .HasConstraintName("FK__CHITIETBA__MaChi__797309D9");

            entity.HasOne(d => d.MaHoaDonNavigation).WithMany(p => p.Chitietbanves)
                .HasForeignKey(d => d.MaHoaDon)
                .HasConstraintName("FK__CHITIETBA__MaHoa__7A672E12");
        });

        modelBuilder.Entity<Chitiettheloai>(entity =>
        {
            entity.HasKey(e => e.MaChiTietTheLoai).HasName("PK__CHITIETT__9B6E93C926F978CD");

            entity.ToTable("CHITIETTHELOAI");

            entity.Property(e => e.MaChiTietTheLoai)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.MaPhim).HasMaxLength(50);
            entity.Property(e => e.MaTheLoai).HasMaxLength(50);

            entity.HasOne(d => d.MaPhimNavigation).WithMany(p => p.Chitiettheloais)
                .HasForeignKey(d => d.MaPhim)
                .HasConstraintName("FK__CHITIETTH__MaPhi__6EF57B66");

            entity.HasOne(d => d.MaTheLoaiNavigation).WithMany(p => p.Chitiettheloais)
                .HasForeignKey(d => d.MaTheLoai)
                .HasConstraintName("FK__CHITIETTH__MaThe__6FE99F9F");
        });

        modelBuilder.Entity<Chitietxuatchieu>(entity =>
        {
            entity.HasKey(e => e.MaChiTietXuatChieu).HasName("PK__CHITIETX__7E89CBD5E8547106");

            entity.ToTable("CHITIETXUATCHIEU");

            entity.Property(e => e.MaChiTietXuatChieu)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.MaGhe).HasMaxLength(50);
            entity.Property(e => e.MaXuatChieu).HasMaxLength(50);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);

            entity.HasOne(d => d.MaGheNavigation).WithMany(p => p.Chitietxuatchieus)
                .HasForeignKey(d => d.MaGhe)
                .HasConstraintName("FK__CHITIETXU__MaGhe__75A278F5");

            entity.HasOne(d => d.MaXuatChieuNavigation).WithMany(p => p.Chitietxuatchieus)
                .HasForeignKey(d => d.MaXuatChieu)
                .HasConstraintName("FK__CHITIETXU__MaXua__74AE54BC");
        });

        modelBuilder.Entity<Ghe>(entity =>
        {
            entity.HasKey(e => e.MaGhe).HasName("PK__GHE__3CD3C67BBCA4E399");

            entity.ToTable("GHE");

            entity.Property(e => e.MaGhe)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.CotGhe).HasMaxLength(2);
            entity.Property(e => e.Giaghe).HasColumnType("numeric(10, 2)");
            entity.Property(e => e.HangGhe).HasMaxLength(2);
            entity.Property(e => e.MaPhong).HasMaxLength(50);

            entity.HasOne(d => d.MaPhongNavigation).WithMany(p => p.Ghes)
                .HasForeignKey(d => d.MaPhong)
                .HasConstraintName("FK__GHE__MaPhong__5535A963");
        });

        modelBuilder.Entity<Hoadonbanve>(entity =>
        {
            entity.HasKey(e => e.MaHoaDon).HasName("PK__HOADONBA__835ED13B21E690FD");

            entity.ToTable("HOADONBANVE");

            entity.Property(e => e.MaHoaDon)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.MaKhuyenMai).HasMaxLength(50);
            entity.Property(e => e.MaNhanVien).HasMaxLength(50);
            entity.Property(e => e.MaThanhVien).HasMaxLength(50);
            entity.Property(e => e.NgayLap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoLuongVe).HasDefaultValue(1);
            entity.Property(e => e.TongTien).HasColumnType("numeric(10, 2)");
            entity.Property(e => e.TrangThai).HasDefaultValue(true);

            entity.HasOne(d => d.MaKhuyenMaiNavigation).WithMany(p => p.Hoadonbanves)
                .HasForeignKey(d => d.MaKhuyenMai)
                .HasConstraintName("FK__HOADONBAN__MaKhu__66603565");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.HoadonbanveMaNhanVienNavigations)
                .HasForeignKey(d => d.MaNhanVien)
                .HasConstraintName("FK__HOADONBAN__MaNha__656C112C");

            entity.HasOne(d => d.MaThanhVienNavigation).WithMany(p => p.HoadonbanveMaThanhVienNavigations)
                .HasForeignKey(d => d.MaThanhVien)
                .HasConstraintName("FK__HOADONBAN__MaTha__6477ECF3");
        });

        modelBuilder.Entity<Khuyenmai>(entity =>
        {
            entity.HasKey(e => e.MaKhuyenMai).HasName("PK__KHUYENMA__6F56B3BD546C1677");

            entity.ToTable("KHUYENMAI");

            entity.Property(e => e.MaKhuyenMai)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.GiamGiaVe).HasColumnType("numeric(10, 2)");
            entity.Property(e => e.HinhAnh).HasMaxLength(50);
            entity.Property(e => e.NoiDung).HasMaxLength(500);
            entity.Property(e => e.TenKhuyenMai).HasMaxLength(50);
        });

        modelBuilder.Entity<Phim>(entity =>
        {
            entity.HasKey(e => e.MaPhim).HasName("PK__PHIM__4AC03DE31139F987");

            entity.ToTable("PHIM");

            entity.Property(e => e.MaPhim)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.DaoDien).HasMaxLength(50);
            entity.Property(e => e.DienVien).HasMaxLength(50);
            entity.Property(e => e.Hang).HasMaxLength(50);
            entity.Property(e => e.HinhAnh).HasMaxLength(50);
            entity.Property(e => e.NgayDang).HasColumnType("datetime");
            entity.Property(e => e.NoiDung).HasMaxLength(500);
            entity.Property(e => e.TenPhim).HasMaxLength(50);
            entity.Property(e => e.Trailer).HasMaxLength(50);
        });

        modelBuilder.Entity<Phongchieu>(entity =>
        {
            entity.HasKey(e => e.MaPhong).HasName("PK__PHONGCHI__20BD5E5BD1394DB5");

            entity.ToTable("PHONGCHIEU");

            entity.Property(e => e.MaPhong)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.TenPhong).HasMaxLength(20);
        });

        modelBuilder.Entity<Thanhvien>(entity =>
        {
            entity.HasKey(e => e.MaThanhVien).HasName("PK__THANHVIE__2BE0A0F029EBE671");

            entity.ToTable("THANHVIEN");

            entity.Property(e => e.MaThanhVien)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.AnhDaiDien).HasMaxLength(50);
            entity.Property(e => e.CapDo).HasDefaultValue(1);
            entity.Property(e => e.Cmnd)
                .HasMaxLength(15)
                .HasColumnName("CMND");
            entity.Property(e => e.DiaChi).HasMaxLength(50);
            entity.Property(e => e.DiemTichLuy).HasColumnType("numeric(10, 2)");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.GioiTinh).HasDefaultValue(true);
            entity.Property(e => e.HoTen).HasMaxLength(30);
            entity.Property(e => e.NgaySinh).HasColumnType("datetime");
            entity.Property(e => e.NgayThamGia)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Sdt)
                .HasMaxLength(11)
                .HasColumnName("SDT");
            entity.Property(e => e.TaiKhoan).HasMaxLength(20);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });

        modelBuilder.Entity<Theloai>(entity =>
        {
            entity.HasKey(e => e.MaTheLoai).HasName("PK__THELOAI__D73FF34AB14B797D");

            entity.ToTable("THELOAI");

            entity.Property(e => e.MaTheLoai)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.TenTheLoai).HasMaxLength(20);
        });

        modelBuilder.Entity<Xuatchieu>(entity =>
        {
            entity.HasKey(e => e.MaXuatChieu).HasName("PK__XUATCHIE__46080F55715746D8");

            entity.ToTable("XUATCHIEU");

            entity.Property(e => e.MaXuatChieu)
                .HasMaxLength(50)
                .HasDefaultValueSql("(CONVERT([nvarchar](50),newid()))");
            entity.Property(e => e.MaPhim).HasMaxLength(50);
            entity.Property(e => e.PhongChieu).HasMaxLength(50);
            entity.Property(e => e.XuatChieu1).HasColumnName("XuatChieu");

            entity.HasOne(d => d.MaPhimNavigation).WithMany(p => p.Xuatchieus)
                .HasForeignKey(d => d.MaPhim)
                .HasConstraintName("FK__XUATCHIEU__MaPhi__6A30C649");

            entity.HasOne(d => d.PhongChieuNavigation).WithMany(p => p.Xuatchieus)
                .HasForeignKey(d => d.PhongChieu)
                .HasConstraintName("FK__XUATCHIEU__Phong__6B24EA82");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
