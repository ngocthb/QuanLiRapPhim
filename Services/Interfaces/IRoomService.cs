using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;

namespace quanlirapphim.Services.Interfaces
{
    public interface IRoomService
    {
        Task<ResultResponse<object>> CreateRoom(RoomRequest room);
        Task<ResultResponse<List<RoomResponse>>> GetAllRoom(int limit, int page, string search);
        Task<ResultResponse<RoomResponse>> GetDetails(string roomId);

        Task<ResultResponse<RoomSeatResponse>> GetAllSeat(string roomId, string slotId);
        Task<ResultResponse<object>> UpdateRoom(string roomId, RoomRequest room);
        Task<ResultResponse<object>> DeleteRoom(string roomId);


    }
}
