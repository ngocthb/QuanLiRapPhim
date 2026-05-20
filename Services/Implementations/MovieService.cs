using Microsoft.EntityFrameworkCore;
using quanlirapphim.Data;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Models;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Services.Implementations
{
    public class MovieService : IMovieService
    {
        private readonly AppDbContext db;
        private readonly ISeatService _seatService;
        public MovieService(AppDbContext context, ISeatService seatService)
        {
            db = context;
            _seatService = seatService;
        }

        public async Task<ResultResponse<object>> CreateMovie(MovieRequest movie)
        {
            ResultResponse<object> result = new ResultResponse<object>
            {
                message = "Tạo phim mới thất bại",
                success = false,
            };
            Phim phimData = new Phim
            {
                TenPhim = movie.name,
                HinhAnh = movie.image,
                NgayDang = movie.date,
                TuNgay = movie.formDate,
                DenNgay = movie.toDate,
                DienVien = movie.actors,
                DaoDien = movie.author,
                Hang = movie.maker,
                ThoiLuong = movie.duration,
                PhienBan = movie.version,
                Trailer = movie.trailer,
                NoiDung = movie.content,
            };
            await db.Phims.AddRangeAsync(phimData);

            await db.SaveChangesAsync();
            string newMovieId = phimData.MaPhim;
            foreach (string category in movie.categories)
            {

                Chitiettheloai theLoai = new Chitiettheloai
                {
                    MaPhim = newMovieId,
                    MaTheLoai = category,
                };
                await db.Chitiettheloais.AddAsync(theLoai);
            }
            ;

            foreach (SlotRequest slot in movie.slots)
            {
                Xuatchieu xuatChieus = new Xuatchieu
                {
                    MaPhim = newMovieId,
                    PhongChieu = slot.room,
                    XuatChieu1 = slot.time,
                };
                db.Xuatchieus.Add(xuatChieus);
                await db.SaveChangesAsync();
                await _seatService.CreateSeatDetail(
                    slot.room,
                    xuatChieus.MaXuatChieu
                );
            }

            await db.SaveChangesAsync();
            result.success = true;
            result.message = "Thêm phim mới thành công";
            return result;
        }

        public async Task<ResultResponse<object>> DeleteMovie(string movieId)
        {
            ResultResponse<object> result = new ResultResponse<object>
            {
                message = "Xóa phim thất bại",
                success = false,
            };

            Phim existMovie = await db.Phims.FirstOrDefaultAsync(x => x.MaPhim == movieId);
            if (existMovie != null)
            {
                result.message = "Mã phim không tồn tại";
                return result;
            }
            db.Phims.Remove(existMovie);
            await db.SaveChangesAsync();
            return result;
        }

        public async Task<ResultResponse<List<MovieResponse>>> GetAllMovies(
          int limit,
          int page,
          string search)
        {
            ResultResponse<List<MovieResponse>> result =
                new ResultResponse<List<MovieResponse>>
                {
                    message = "Lấy thông tin thất bại",
                    success = false
                };

            IQueryable<Phim> query = db.Phims.AsQueryable();


            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.TenPhim.Contains(search));
            }


            List<MovieResponse> movies = await query
                .OrderByDescending(x => x.NgayDang)
                .Skip((page - 1) * limit)
                .Take(limit)
                .Select(x => new MovieResponse
                {
                    id = x.MaPhim,
                    name = x.TenPhim,
                    image = x.HinhAnh,
                    date = x.NgayDang.Value,
                    formDate = x.TuNgay.Value,
                    toDate = x.DenNgay.Value,
                    actors = x.DienVien,
                    author = x.DaoDien,
                    maker = x.Hang,
                    duration = x.ThoiLuong.Value,
                    version = x.PhienBan.Value,
                    trailer = x.Trailer,
                    content = x.NoiDung
                })
                .ToListAsync();

            result.success = true;
            result.message = "Lấy danh sách phim thành công";
            result.Data = movies;

            return result;
        }
        public async Task<ResultResponse<MovieResponse>> GetMovieDetails(string movieId)
        {
            ResultResponse<MovieResponse> result =
                new ResultResponse<MovieResponse>
                {
                    message = "Lấy thông tin phim thất bại",
                    success = false
                };
            List<SlotResponse> xuatChieu = await db.Xuatchieus
                .Include(s => s.PhongChieuNavigation)
                .Where(s => s.MaPhim == movieId)
                .Select(s => new SlotResponse
                {
                    id = s.MaXuatChieu,
                    roomName = s.PhongChieuNavigation.TenPhong,
                    room = s.PhongChieu,
                    time = s.XuatChieu1.Value
                })
                .ToListAsync();

            MovieResponse? movie = await db.Phims
                .Where(x => x.MaPhim == movieId)
                .Select(x => new MovieResponse
                {
                    id = x.MaPhim,
                    name = x.TenPhim,
                    image = x.HinhAnh,
                    date = x.NgayDang.Value,
                    formDate = x.TuNgay.Value,
                    toDate = x.DenNgay.Value,
                    actors = x.DienVien,
                    author = x.DaoDien,
                    maker = x.Hang,
                    duration = x.ThoiLuong.Value,
                    version = x.PhienBan.Value,
                    trailer = x.Trailer,
                    content = x.NoiDung,
                    slots = xuatChieu


                })
                .FirstOrDefaultAsync();

            if (movie == null)
            {
                result.message = "Phim không tồn tại";
                return result;
            }

            result.success = true;
            result.message = "Lấy chi tiết phim thành công";
            result.Data = movie;

            return result;
        }

        public async Task<ResultResponse<object>> UpdateMovie(
     string movieId,
     MovieRequest movie)
        {
            ResultResponse<object> result =
                new ResultResponse<object>
                {
                    message = "Cập nhật phim thất bại",
                    success = false
                };

            Phim? phimData = await db.Phims
                .FirstOrDefaultAsync(x => x.MaPhim == movieId);

            if (phimData == null)
            {
                result.message = "Phim không tồn tại";
                return result;
            }


            phimData.TenPhim = movie.name;
            phimData.HinhAnh = movie.image;
            phimData.NgayDang = movie.date;
            phimData.TuNgay = movie.formDate;
            phimData.DenNgay = movie.toDate;
            phimData.DienVien = movie.actors;
            phimData.DaoDien = movie.author;
            phimData.Hang = movie.maker;
            phimData.ThoiLuong = movie.duration;
            phimData.PhienBan = movie.version;
            phimData.Trailer = movie.trailer;
            phimData.NoiDung = movie.content;


            List<Chitiettheloai> oldCategories = await db.Chitiettheloais
                .Where(x => x.MaPhim == movieId)
                .ToListAsync();

            db.Chitiettheloais.RemoveRange(oldCategories);


            List<Chitiettheloai> newCategories = movie.categories
                .Select(categoryId => new Chitiettheloai
                {
                    MaPhim = movieId,
                    MaTheLoai = categoryId
                })
                .ToList();

            await db.Chitiettheloais.AddRangeAsync(newCategories);

            await db.SaveChangesAsync();

            result.success = true;
            result.message = "Cập nhật phim thành công";
            result.Data = movieId;

            return result;
        }
    }
}
