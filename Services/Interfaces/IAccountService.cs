using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Enums;
using quanlirapphim.Models;

namespace quanlirapphim.Services.Interfaces
{
    public interface IAccountService
    {
        Task<ResultResponse<Thanhvien>> GetProfile(string userId);

        Task<ResultResponse<List<Thanhvien>>> GetAllAccout(int limit, int page, string search, AccountType type);

        Task<ResultResponse<object>> UpdateAccount(AccountRequest account, string userId);
        Task<ResultResponse<object>> BanAccount(string userId);
        Task<ResultResponse<object>> ActiveAccount(string userId);
    }
}
