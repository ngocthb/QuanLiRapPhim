using Microsoft.EntityFrameworkCore;
using quanlirapphim.Data;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Models;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Services.Implementations
{
    public class StaffService : IStaffService
    {
        private readonly AppDbContext db;
        public StaffService(AppDbContext context)
        {
            db = context;
        }
        public async Task<ResultResponse<object>> CreateStaff(RegisterStaffRequest account)
        {
            ResultResponse<object> response = new ResultResponse<object>();
            Thanhvien existingStaff = await db.Thanhviens.FirstOrDefaultAsync(s => s.TaiKhoan == account.TaiKhoan);
            if (existingStaff != null)
            {
                response.success = false;
                response.message = "Tài khoản đã tồn tại.";
                return response;
            }

            account.MatKhau = BCrypt.Net.BCrypt.HashPassword(account.MatKhau);

            Thanhvien staff = new Thanhvien
            {
                TaiKhoan = account.TaiKhoan,
                MatKhau = account.MatKhau,
                AnhDaiDien = account.AnhDaiDien,
                HoTen = account.HoTen,
                CapDo = 2
            };
            await db.Thanhviens.AddAsync(staff);
            await db.SaveChangesAsync();
            response.success = true;
            response.message = "Tạo nhân viên thành công.";
            return response;
        }

        public async Task<ResultResponse<object>> DeleteStaff(string staffId)
        {
            ResultResponse<object> response = new ResultResponse<object>
            {
                success = false,
                message = "Xóa nhân viên thất bại."
            };
            Thanhvien staff = await db.Thanhviens.FirstOrDefaultAsync(s => s.MaThanhVien == staffId && s.CapDo == 2);
            if (staff == null)
            {
                response.message = "Không tìm thấy nhân viên với ID đã cho.";
                return response;
            }
            db.Thanhviens.Remove(staff);
            await db.SaveChangesAsync();
            response.success = true;
            response.message = "Xóa nhân viên thành công.";
            return response;
        }

        public async Task<ResultResponse<List<StaffResponse>>> GetAllStaff(int limit, int page, string search)
        {
            ResultResponse<List<StaffResponse>> response = new ResultResponse<List<StaffResponse>>
            {
                success = false,
                message = "Lấy danh sách nhân viên thất bại."
            };
            IQueryable<Thanhvien> query = db.Thanhviens.Where(s => s.CapDo == 2);
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.HoTen.Contains(search));
            }
            int totalItems = await query.CountAsync();
            List<Thanhvien> staffList = await query.Skip((page - 1) * limit).Take(limit).ToListAsync();
            List<StaffResponse> staffResponses = staffList.Select(s => new StaffResponse
            {
                Id = s.MaThanhVien,
                TaiKhoan = s.TaiKhoan,
                MatKhau = s.MatKhau,
                AnhDaiDien = s.AnhDaiDien,
                HoTen = s.HoTen
            }).ToList();
            response.Data = staffResponses;
            response.success = true;
            response.message = "Lấy danh sách nhân viên thành công.";
            return response;
        }

        public async Task<ResultResponse<StaffResponse>> GetStaffDetails(string staffId)
        {
            ResultResponse<StaffResponse> response = new ResultResponse<StaffResponse>
            {
                success = false,
                message = "Lấy thông tin nhân viên thất bại."
            };
            Thanhvien staff = await db.Thanhviens.FirstOrDefaultAsync(s => s.MaThanhVien == staffId && s.CapDo == 2);
            if (staff == null)
            {
                response.message = "Không tìm thấy nhân viên với ID đã cho.";
                return response;
            }
            response.success = true;
            response.message = "Lấy thông tin nhân viên thành công.";
            response.Data = new StaffResponse
            {
                Id = staff.MaThanhVien,
                TaiKhoan = staff.TaiKhoan,
                MatKhau = staff.MatKhau,
                AnhDaiDien = staff.AnhDaiDien,
                HoTen = staff.HoTen
            };
            return response;
        }

        public async Task<ResultResponse<object>> UpdateStaff(string staffId, RegisterStaffRequest account)
        {
            ResultResponse<object> response = new ResultResponse<object>
            {
                success = false,
                message = "Cập nhật nhân viên thất bại."
            };
            Thanhvien staff = await db.Thanhviens.FirstOrDefaultAsync(s => s.MaThanhVien == staffId && s.CapDo == 2);

            if (staff == null)
            {
                response.message = "Không tìm thấy nhân viên với ID đã cho.";
                return response;
            }
            account.MatKhau = BCrypt.Net.BCrypt.HashPassword(account.MatKhau);

            staff.AnhDaiDien = account.AnhDaiDien;
            staff.HoTen = account.HoTen;
            staff.TaiKhoan = account.TaiKhoan;
            staff.MatKhau = account.MatKhau;

            await db.SaveChangesAsync();
            response.success = true;
            return response;
        }
    }
}
