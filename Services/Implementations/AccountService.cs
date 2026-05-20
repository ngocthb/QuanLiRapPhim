using Microsoft.EntityFrameworkCore;
using quanlirapphim.Data;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Enums;
using quanlirapphim.Models;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly AppDbContext db;

        public AccountService(AppDbContext context)
        {
            db = context;
        }

        public async Task<ResultResponse<object>> ActiveAccount(string userId)
        {
            ResultResponse<object> result = new ResultResponse<object>
            {
                success = false,
                message = "Kích hoạt tài khoản thất bại"
            };

            if (string.IsNullOrEmpty(userId))
            {
                result.message = "Id thành viên không được để trống";
                return result;
            }

            Thanhvien existUser = await db.Thanhviens.FirstOrDefaultAsync(x => x.MaThanhVien == userId);
            if (existUser == null)
            {
                result.message = "Id thành viên chưa tồn tại";
                return result;
            }

            existUser.TrangThai = true;
            await db.SaveChangesAsync();
            result.success = true;
            result.message = "Kích hoạt tài khoản thành công";
            return result;
        }

        public async Task<ResultResponse<object>> BanAccount(string userId)
        {
            ResultResponse<object> result = new ResultResponse<object>
            {
                success = false,
                message = "Khóa tài khoản thất bại"
            };

            if (string.IsNullOrEmpty(userId))
            {
                result.message = "Id thành viên không được để trống";
                return result;
            }

            Thanhvien existUser = await db.Thanhviens.FirstOrDefaultAsync(x => x.MaThanhVien == userId);
            if (existUser == null)
            {
                result.message = "Id thành viên chưa tồn tại";
                return result;
            }

            existUser.TrangThai = false;
            await db.SaveChangesAsync();
            result.success = true;
            result.message = "Khóa tài khoản thành công";
            return result;
        }

        public async Task<ResultResponse<List<Thanhvien>>> GetAllAccout(int limit, int page, string search, AccountType type)
        {
            ResultResponse<List<Thanhvien>> result = new ResultResponse<List<Thanhvien>>
            {
                success = false,
                message = "Lấy danh sách thành viên thất bại"
            };

            IQueryable<Thanhvien> query = db.Thanhviens.AsQueryable();

            if (type != AccountType.All)
            {
                query = query.Where(x => x.CapDo == (int)type);
            }
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.HoTen.Contains(search) ||
                    x.TaiKhoan.Contains(search));
            }

            List<Thanhvien> members = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();

            result.Data = members;
            result.success = true;
            result.message = "Lấy danh sách thành viên thành công";

            return result;
        }
        public async Task<ResultResponse<Thanhvien>> GetProfile(string userId)
        {
            ResultResponse<Thanhvien> result = new ResultResponse<Thanhvien>
            {
                success = false,
                message = "Lấy thông tin thành viên thất bại"
            };
            if (string.IsNullOrEmpty(userId))
            {
                result.message = "Id thành viên không được để trống";
                return result;
            }

            Thanhvien existUser = await db.Thanhviens.FirstOrDefaultAsync(x => x.MaThanhVien == userId);
            if (existUser == null)
            {
                result.message = "Id thành viên chưa tồn tại";
                return result;
            }

            result.Data = existUser;
            result.success = true;
            result.message = "Lấy thông tin thành viên thành công";
            return result;
        }

        public async Task<ResultResponse<object>> UpdateAccount(AccountRequest account, string userId)
        {
            ResultResponse<object> result = new ResultResponse<object>
            {
                success = false,
                message = "Cập nhật thông tin thành viên thất bại"
            };
            if (string.IsNullOrEmpty(userId))
            {
                result.message = "Id thành viên không được để trống";
                return result;
            }
            Thanhvien existUser = await db.Thanhviens.FirstOrDefaultAsync(x => x.MaThanhVien == userId);
            if (existUser == null)
            {
                result.message = "Id thành viên chưa tồn tại";
                return result;
            }
            existUser.HoTen = account.HoTen;
            existUser.NgaySinh = account.NgaySinh;
            existUser.GioiTinh = account.GioiTinh;
            existUser.Cmnd = account.CMND;
            existUser.Email = account.Email;
            existUser.DiaChi = account.DiaChi;
            existUser.Sdt = account.SDT;
            existUser.AnhDaiDien = account.AnhDaiDien;
            await db.SaveChangesAsync();
            result.success = true;
            result.message = "Cập nhật thông tin thành viên thành công";
            return result;
        }
    }
}
