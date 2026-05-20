using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;

namespace quanlirapphim.Services.Interfaces
{
    public interface IVoucherService
    {
        Task<ResultResponse<object>> CreateVoucher(List<VoucherRequest> vouchers);

        Task<ResultResponse<List<VoucherResponse>>> GetAllVoucher(int limit, int page, string search);

        Task<ResultResponse<object>> UpdateVoucher(VoucherRequest vouchers, string voucherId);

        Task<ResultResponse<object>> DeleteVoucher(string voucherId);

        Task<ResultResponse<VoucherResponse>> GetVoucherDetails(string voucherId);

    }
}
