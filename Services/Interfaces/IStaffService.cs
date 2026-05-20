using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;

namespace quanlirapphim.Services.Interfaces
{
    public interface IStaffService
    {
        Task<ResultResponse<Object>> CreateStaff(RegisterStaffRequest account);
        Task<ResultResponse<Object>> UpdateStaff(string staffId, RegisterStaffRequest account);

        Task<ResultResponse<Object>> DeleteStaff(string staffId);

        Task<ResultResponse<List<StaffResponse>>> GetAllStaff(int limit, int page, string search);

        Task<ResultResponse<StaffResponse>> GetStaffDetails(string staffId);

    }
}
