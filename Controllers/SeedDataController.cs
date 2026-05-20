using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using quanlirapphim.Data;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Models;
using System.Text.Json;

namespace quanlirapphim.Controllers
{

    [Route("api/seed")]
    [ApiController]
    public class SeedDataController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public SeedDataController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpPost]
        public async Task<IActionResult> Seed([FromQuery] bool force = false)
        {
            try
            {
                string filePath = Path.Combine(_env.ContentRootPath, "SeedData", "seedData.json");
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound(new ResultResponse<object>
                    {
                        success = false,
                        message = $"Không tìm thấy file seed: {filePath}"
                    });
                }

                string json = await System.IO.File.ReadAllTextAsync(filePath);
                SeedDataModel? seed = JsonSerializer.Deserialize<SeedDataModel>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (seed is null)
                {
                    return BadRequest(new ResultResponse<object>
                    {
                        success = false,
                        message = "Seed data rỗng/không hợp lệ"
                    });
                }

                int insertedCategories = 0;
                int insertedRooms = 0;
                int insertedMovies = 0;
                int insertedShowtimes = 0;
                int insertedShowtimeDetails = 0;
                int insertedVouchers = 0;
                int insertedAccounts = 0;

                await using IDbContextTransaction transaction = await _db.Database.BeginTransactionAsync();

                if (force)
                {
                    _db.Chitiettheloais.RemoveRange(_db.Chitiettheloais);
                    _db.Chitietxuatchieus.RemoveRange(_db.Chitietxuatchieus);
                    _db.Ghes.RemoveRange(_db.Ghes);
                    _db.Xuatchieus.RemoveRange(_db.Xuatchieus);
                    _db.Chitietbanves.RemoveRange(_db.Chitietbanves);
                    _db.Hoadonbanves.RemoveRange(_db.Hoadonbanves);
                    _db.Khuyenmais.RemoveRange(_db.Khuyenmais);
                    _db.Thanhviens.RemoveRange(_db.Thanhviens);
                    _db.Phims.RemoveRange(_db.Phims);
                    _db.Phongchieus.RemoveRange(_db.Phongchieus);
                    _db.Theloais.RemoveRange(_db.Theloais);
                    await _db.SaveChangesAsync();
                }

                if (seed.categories is not null)
                {
                    foreach (CategorySeedModel c in seed.categories)
                    {
                        if (string.IsNullOrWhiteSpace(c.MaTheLoai)) continue;

                        bool exists = await _db.Theloais.AnyAsync(x => x.MaTheLoai == c.MaTheLoai);
                        if (exists) continue;

                        _db.Theloais.Add(new Theloai
                        {
                            MaTheLoai = c.MaTheLoai,
                            TenTheLoai = c.TenTheLoai
                        });
                        insertedCategories++;
                    }
                }

                if (seed.vouchers is not null)
                {
                    foreach (VoucherSeedModel v in seed.vouchers)
                    {
                        if (string.IsNullOrWhiteSpace(v.MaKhuyenMai)) continue;

                        bool exists = await _db.Khuyenmais.AnyAsync(x => x.MaKhuyenMai == v.MaKhuyenMai);
                        if (exists) continue;

                        _db.Khuyenmais.Add(new Khuyenmai
                        {
                            MaKhuyenMai = v.MaKhuyenMai,
                            TenKhuyenMai = v.TenKhuyenMai,
                            HinhAnh = v.HinhAnh,
                            TuNgay = v.TuNgay,
                            DenNgay = v.DenNgay,
                            GiamGiaVe = v.GiamGiaVe,
                            NoiDung = v.NoiDung
                        });
                        insertedVouchers++;
                    }
                }

                if (seed.accounts is not null)
                {
                    foreach (AccountSeedModel a in seed.accounts)
                    {
                        if (string.IsNullOrWhiteSpace(a.TaiKhoan) || string.IsNullOrWhiteSpace(a.MatKhau)) continue;

                        bool exists = await _db.Thanhviens.AnyAsync(x => x.TaiKhoan == a.TaiKhoan);
                        if (exists) continue;

                        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(a.MatKhau);
                        Thanhvien tv = new Thanhvien
                        {
                            TaiKhoan = a.TaiKhoan,
                            MatKhau = hashedPassword,
                            HoTen = a.HoTen,
                            CapDo = a.CapDo,
                            TrangThai = a.TrangThai ?? true,
                            Email = a.Email,
                            Sdt = a.Sdt,
                            DiaChi = a.DiaChi
                        };

                        if (!string.IsNullOrWhiteSpace(a.MaThanhVien))
                        {
                            tv.MaThanhVien = a.MaThanhVien;
                        }

                        _db.Thanhviens.Add(tv);
                        insertedAccounts++;
                    }
                }

                if (seed.rooms is not null)
                {
                    foreach (RoomSeedModel r in seed.rooms)
                    {
                        if (string.IsNullOrWhiteSpace(r.MaPhong)) continue;

                        bool exists = await _db.Phongchieus.AnyAsync(x => x.MaPhong == r.MaPhong);
                        if (exists) continue;

                        _db.Phongchieus.Add(new Phongchieu
                        {
                            MaPhong = r.MaPhong,
                            TenPhong = r.TenPhong,
                            TongSoGhe = r.TongSoGhe
                        });
                        insertedRooms++;
                    }
                }

                if (seed.movies is not null)
                {
                    foreach (MovieSeedModel m in seed.movies)
                    {
                        if (string.IsNullOrWhiteSpace(m.MaPhim)) continue;

                        bool exists = await _db.Phims.AnyAsync(x => x.MaPhim == m.MaPhim);
                        if (exists) continue;

                        _db.Phims.Add(new Phim
                        {
                            MaPhim = m.MaPhim,
                            TenPhim = m.TenPhim,
                            HinhAnh = m.HinhAnh,
                            NgayDang = m.NgayDang,
                            TuNgay = m.TuNgay,
                            DenNgay = m.DenNgay,
                            DienVien = m.DienVien,
                            DaoDien = m.DaoDien,
                            Hang = m.Hang,
                            ThoiLuong = m.ThoiLuong,
                            PhienBan = m.PhienBan,
                            Trailer = m.Trailer,
                            NoiDung = m.NoiDung
                        });
                        insertedMovies++;
                    }
                }

                await _db.SaveChangesAsync();

                if (seed.showtimes is not null)
                {
                    foreach (var s in seed.showtimes)
                    {
                        if (string.IsNullOrWhiteSpace(s.MaXuatChieu)) continue;
                        if (string.IsNullOrWhiteSpace(s.MaPhim)) continue;
                        if (string.IsNullOrWhiteSpace(s.PhongChieu)) continue;
                        if (s.XuatChieu is null) continue;

                        bool exists = await _db.Xuatchieus.AnyAsync(x => x.MaXuatChieu == s.MaXuatChieu);
                        if (exists) continue;

                        bool movieExists = _db.Phims.Local.Any(x => x.MaPhim == s.MaPhim) || await _db.Phims.AnyAsync(x => x.MaPhim == s.MaPhim);
                        if (!movieExists) continue;

                        bool roomExists = _db.Phongchieus.Local.Any(x => x.MaPhong == s.PhongChieu) || await _db.Phongchieus.AnyAsync(x => x.MaPhong == s.PhongChieu);
                        if (!roomExists) continue;

                        _db.Xuatchieus.Add(new Xuatchieu
                        {
                            MaXuatChieu = s.MaXuatChieu,
                            MaPhim = s.MaPhim,
                            PhongChieu = s.PhongChieu,
                            XuatChieu1 = s.XuatChieu
                        });
                        insertedShowtimes++;
                    }
                }

                if (seed.rooms is not null)
                {
                    foreach (RoomSeedModel r in seed.rooms)
                    {
                        if (string.IsNullOrWhiteSpace(r.MaPhong)) continue;

                        int desiredSeatCount = r.TongSoGhe ?? 20;
                        desiredSeatCount = Math.Clamp(desiredSeatCount, 15, 20);

                        bool hasAnySeat = await _db.Ghes.AnyAsync(x => x.MaPhong == r.MaPhong);
                        if (hasAnySeat) continue;

                        (int rows, int cols) = GetSeatGrid(desiredSeatCount);

                        int created = 0;
                        for (int i = 0; i < rows && created < desiredSeatCount; i++)
                        {
                            for (int j = 0; j < cols && created < desiredSeatCount; j++)
                            {
                                Ghe newSeat = new Ghe
                                {
                                    MaPhong = r.MaPhong,
                                    HangGhe = ((char)('A' + i)).ToString(),
                                    CotGhe = (j + 1).ToString(),
                                    Giaghe = 50000m,
                                    LoaiGhe = 1,
                                };
                                _db.Ghes.Add(newSeat);
                                created++;
                            }
                        }
                    }
                }

                await _db.SaveChangesAsync();

                // Seed CHITIETXUATCHIEU: map every seat of the room into each seeded showtime (default TrangThai=true)
                if (seed.showtimes is not null)
                {
                    List<string> seededShowtimeIds = seed.showtimes
                        .Where(x => !string.IsNullOrWhiteSpace(x.MaXuatChieu))
                        .Select(x => x.MaXuatChieu!)
                        .Distinct()
                        .ToList();

                    if (seededShowtimeIds.Count > 0)
                    {
                        var showtimes = await _db.Xuatchieus
                            .Where(x => seededShowtimeIds.Contains(x.MaXuatChieu))
                            .Select(x => new { x.MaXuatChieu, x.PhongChieu })
                            .ToListAsync();

                        foreach (var st in showtimes)
                        {
                            if (string.IsNullOrWhiteSpace(st.PhongChieu))	continue;

                            List<string> seatIds = await _db.Ghes
                                .Where(g => g.MaPhong == st.PhongChieu)
                                .Select(g => g.MaGhe)
                                .ToListAsync();

                            List<string> existingSeatIdsList = await _db.Chitietxuatchieus
                                .Where(d => d.MaXuatChieu == st.MaXuatChieu)
                                .Select(d => d.MaGhe!)
                                .ToListAsync();

                            var existingSeatIds = new HashSet<string>(existingSeatIdsList);

                            foreach (string seatId in seatIds)
                            {
                                if (existingSeatIds.Contains(seatId)) continue;

                                _db.Chitietxuatchieus.Add(new Chitietxuatchieu
                                {
                                    MaXuatChieu = st.MaXuatChieu,
                                    MaGhe = seatId,
                                    TrangThai = true
                                });
                                insertedShowtimeDetails++;
                            }
                        }
                    }
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ResultResponse<object>
                {
                    success = true,
                    message = "Seed data thành công",
                    Data = new
                    {
                        insertedCategories,
                        insertedRooms,
                        insertedMovies,
                        insertedShowtimes,
                        insertedShowtimeDetails,
                        insertedVouchers,
                        insertedAccounts,
                        force
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResultResponse<object>
                {
                    success = false,
                    message = ex.Message
                });
            }

            static (int rows, int cols) GetSeatGrid(int seatCount)
            {
                (int rows, int cols) best = (3, 5);
                int bestExcess = int.MaxValue;

                for (int rows = 3; rows <= 6; rows++)
                {
                    for (int cols = 3; cols <= 10; cols++)
                    {
                        int total = rows * cols;
                        if (total < seatCount) continue;

                        int excess = total - seatCount;
                        if (excess < bestExcess)
                        {
                            best = (rows, cols);
                            bestExcess = excess;
                        }
                    }
                }

                return best;
            }
        }
    }
}
