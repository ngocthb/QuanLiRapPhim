using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;

namespace quanlirapphim.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ResultResponse<Object>> Register(RegisterRequest account);
        Task<ResultResponse<LoginResponse>> Login(LoginRequest account);

    }
}
