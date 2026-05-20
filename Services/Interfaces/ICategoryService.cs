using quanlirapphim.DTOs.Response;

namespace quanlirapphim.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<ResultResponse<object>> CreateCategory(List<string> categories);
        Task<ResultResponse<List<CategoryResponse>>> GetAllCategory(int limit, int page, string search);
        Task<ResultResponse<CategoryResponse>> GetCategoryDetail(string categoryId);
        Task<ResultResponse<object>> UpdateCategory(string categoryId, string categoryName);

        Task<ResultResponse<object>> DeleteCategory(string categoryId);

    }
}
