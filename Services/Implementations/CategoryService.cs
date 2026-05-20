using Microsoft.EntityFrameworkCore;
using quanlirapphim.Data;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Models;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext db;

        public CategoryService(AppDbContext context)
        {
            db = context;
        }
        public async Task<ResultResponse<object>> CreateCategory(List<string> categories)
        {
            ResultResponse<object> response = new ResultResponse<object>();

            foreach (string category in categories)
            {
                Theloai newCategory = new Theloai { TenTheLoai = category };
                await db.Theloais.AddAsync(newCategory);
            }
            await db.SaveChangesAsync();
            response.success = true;
            response.message = "Categories created successfully.";


            return response;
        }

        public async Task<ResultResponse<object>> DeleteCategory(string categoryId)
        {
            ResultResponse<object> response = new ResultResponse<object>
            {
                success = false,
                message = "Xóa thể loại thất bại."
            };
            Theloai? category = db.Theloais.FirstOrDefault(c => c.MaTheLoai == categoryId);
            if (category != null)
            {
                db.Theloais.Remove(category);
                await db.SaveChangesAsync();
                response.success = true;
                response.message = "Xóa thể loại thành công.";
            }
            return response;
        }

        public async Task<ResultResponse<List<CategoryResponse>>> GetAllCategory(int limit, int page, string search)
        {
            ResultResponse<List<CategoryResponse>> response = new ResultResponse<List<CategoryResponse>>
            {
                success = false,
                message = "Không tìm thấy thể loại nào."
            };
            IQueryable<Theloai> query = db.Theloais.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.TenTheLoai != null && c.TenTheLoai.Contains(search));
            }

            List<CategoryResponse> categories = await query.Skip((page - 1) * limit).Take(limit).Select(c => new CategoryResponse
            {
                id = c.MaTheLoai,
                name = c.TenTheLoai
            }).ToListAsync();
            if (categories.Any())
            {
                response.success = true;
                response.message = "Thể loại tìm thấy.";
                response.Data = categories;
            }

            return response;
        }

        public async Task<ResultResponse<CategoryResponse>> GetCategoryDetail(string categoryId)
        {
            ResultResponse<CategoryResponse> response = new ResultResponse<CategoryResponse>
            {
                success = false,
                message = "Không tìm thấy thể loại."
            };
            Theloai? category = db.Theloais.FirstOrDefault(c => c.MaTheLoai == categoryId);
            if (category != null)
            {
                response.success = true;
                response.message = "Thể loại tìm thấy.";
                response.Data = new CategoryResponse
                {
                    id = category.MaTheLoai,
                    name = category.TenTheLoai
                };
            }
            return response;
        }

        public async Task<ResultResponse<object>> UpdateCategory(string categoryId, string categoryName)
        {
            ResultResponse<object> response = new ResultResponse<object>
            {
                success = false,
                message = "Cập nhật thể loại thất bại."
            };
            Theloai? category = db.Theloais.FirstOrDefault(c => c.MaTheLoai == categoryId);
            if (category != null)
            {
                category.TenTheLoai = categoryName;
                await db.SaveChangesAsync();
                response.success = true;
                response.message = "Cập nhật thể loại thành công.";
            }
            return response;
        }
    }
}
