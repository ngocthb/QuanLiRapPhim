using Microsoft.EntityFrameworkCore;
using quanlirapphim.Data;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Helpers;
using quanlirapphim.Models;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration config;
        private readonly AppDbContext db;
        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            db = context;
            config = configuration;
        }

        public async Task<ResultResponse<LoginResponse>> Login(LoginRequest account)
        {
            ResultResponse<LoginResponse> result = new ResultResponse<LoginResponse>
            {
                success = false,
                message = "Đăng nhập thất bại"
            };

            if (string.IsNullOrEmpty(account.usename) || string.IsNullOrEmpty(account.password))
            {
                result.message = "Tên đăng nhập hoặc mật khẩu không được để trống";
                return result;
            }

            Thanhvien existUser = await db.Thanhviens.FirstOrDefaultAsync(x => x.TaiKhoan == account.usename);
            if (existUser == null)
            {
                result.message = "Tài khoản chưa tồn tại";
                return result;
            }

            if (existUser.TrangThai == false)
            {
                result.message = "Tài khoản đã bị cấm";
                return result;
            }

            bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(account.password, existUser.MatKhau);

            if (!isPasswordCorrect)
            {
                result.message = "Sai mật khẩu";
                return result;
            }

            string role = existUser.CapDo == 1 ? "user" : existUser.CapDo == 2 ? "staff" : "admin";

            string token = JwtHelper.GenerateJwtToken(existUser.MaThanhVien, role, config);
            result.success = true;
            result.message = "Đăng nhập thành công";
            result.Data = new LoginResponse { accessToken = token };
            return result;
        }

        public async Task<ResultResponse<object>> Register(RegisterRequest account)
        {
            ResultResponse<object> result = new ResultResponse<object>
            {
                success = false,
                message = "Đăng kí thất bại"
            };
            if (string.IsNullOrEmpty(account.TaiKhoan) ||
            string.IsNullOrEmpty(account.MatKhau) ||
            string.IsNullOrEmpty(account.CMND))
            {
                result.message = "Tài khoản hoặc mật khẩu không được để trống";
                return result;
            }

            Thanhvien existUser = await db.Thanhviens.FirstOrDefaultAsync(x => x.TaiKhoan == account.TaiKhoan);

            if (existUser != null)
            {
                result.message = "Tài khoản đã tồn tại";
                return result;
            }

            account.MatKhau = BCrypt.Net.BCrypt.HashPassword(account.MatKhau);

            Thanhvien newUser = new Thanhvien
            {
                TaiKhoan = account.TaiKhoan,
                MatKhau = account.MatKhau,
                AnhDaiDien = account.AnhDaiDien,
                HoTen = account.HoTen,
                NgaySinh = account.NgaySinh,
                GioiTinh = account.GioiTinh,
                Cmnd = account.CMND,
                Email = account.Email,
                Sdt = account.SDT,
                DiaChi = account.DiaChi
            };

            await db.Thanhviens.AddAsync(newUser);
            await db.SaveChangesAsync();

            result.success = true;
            result.message = "Đăng kí thành công";

            return result;
        }
    }
}
