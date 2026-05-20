using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;

namespace quanlirapphim.Services.Interfaces
{
    public interface IBookingService
    {
        Task<ResultResponse<object>> CreateBooking(BookingRequest booking);



    }
}
