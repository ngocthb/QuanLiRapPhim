using Microsoft.EntityFrameworkCore;
using quanlirapphim.Data;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Models;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext db;
        private readonly ISeatService _seatService;

        public BookingService(AppDbContext context, ISeatService seatService)
        {
            db = context;
            _seatService = seatService;
        }

        public async Task<ResultResponse<object>> CreateBooking(BookingRequest booking)
        {
            ResultResponse<object> result = new ResultResponse<object>
            {
                success = false,
                message = "Tạo booking thất bại"
            };

            Khuyenmai? voucher = await db.Khuyenmais
             .FirstOrDefaultAsync(x => x.MaKhuyenMai == booking.voucherId);

            decimal seatTotal = await _seatService.GetTotalSeatPrice(booking.seatId);

            decimal discount = voucher?.GiamGiaVe ?? 0;

            decimal total = seatTotal - discount;
            Hoadonbanve hoadon = new Hoadonbanve
            {
                SoLuongVe = booking.seatId.Count,
                TongTien = total,
                MaThanhVien = booking.userId,
                MaNhanVien = booking.staffId,
                MaKhuyenMai = booking.voucherId,

            };
            db.Hoadonbanves.Add(hoadon);
            await db.SaveChangesAsync();
            List<string> listId = await _seatService.ChangeSeatStatus(booking.seatId);
            if (listId == null)
            {
                result.message = "Ghế không khả dụng";
                result.success = false;
                return result;
            }
            foreach (string list in listId)
            {
                Chitietbanve chiTietBanVe = new Chitietbanve
                {
                    MaHoaDon = hoadon.MaHoaDon,
                    MaChiTietXuatChieu = list,

                };
                db.Chitietbanves.Add(chiTietBanVe);
                await db.SaveChangesAsync();
            }


            result.message = "Tạo đặt phim thành công";
            result.success = true;


            return result;

        }


    }
}
