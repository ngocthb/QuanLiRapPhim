using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;

namespace quanlirapphim.Services.Interfaces
{
    public interface ISeatService
    {
        Task<ResultResponse<object>> CreateSeat(SeatRequest seat);

        Task<ResultResponse<object>> UpdateSeat(string seatId, UpdateSeatRequest seat);

        Task<ResultResponse<object>> DeleteSeatByRoomId(string roomId);

        Task<decimal> GetTotalSeatPrice(List<string> seats);

        Task<ResultResponse<object>> CreateSeatDetail(string roomId, string slotId);
        Task<List<string>> ChangeSeatStatus(List<string> seats);

    }
}
