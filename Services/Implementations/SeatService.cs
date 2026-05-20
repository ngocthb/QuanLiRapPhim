using Microsoft.EntityFrameworkCore;
using quanlirapphim.Data;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Models;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Services.Implementations
{
    public class SeatService : ISeatService
    {
        private readonly AppDbContext db;
        public SeatService(AppDbContext context)
        {
            db = context;
        }

        public async Task<List<string>> ChangeSeatStatus(List<string> seatIds)
        {
            List<Chitietxuatchieu> seatDetails = await db.Chitietxuatchieus
                .Where(x => seatIds.Contains(x.MaGhe))
                .ToListAsync();

            foreach (Chitietxuatchieu seat in seatDetails)
            {
                if (seat.TrangThai == false)
                {
                    return null;
                }
                seat.TrangThai = false;
            }

            await db.SaveChangesAsync();

            List<string> result = seatDetails
                .Select(x => x.MaChiTietXuatChieu)
                .ToList();

            return result;
        }

        public async Task<ResultResponse<object>> CreateSeat(SeatRequest seat)
        {
            ResultResponse<object> result = new ResultResponse<object>();

            for (int i = 0; i < seat.row; i++)
            {
                for (int j = 0; j < seat.column; j++)
                {

                    Ghe newSeat = new Ghe
                    {

                        MaPhong = seat.roomId,
                        HangGhe = ((char)('A' + i)).ToString(),
                        CotGhe = (j + 1).ToString(),
                        Giaghe = seat.price,
                        LoaiGhe = 1,
                    };
                    db.Ghes.Add(newSeat);
                }
            }
            await db.SaveChangesAsync();
            result.success = true;
            result.message = "Tạo ghế thành công";
            return result;
        }

        public async Task<ResultResponse<object>> CreateSeatDetail(string roomId, string slotId)
        {
            ResultResponse<object> result = new ResultResponse<object>();
            List<Ghe> seats = await db.Ghes.Where(g => g.MaPhong == roomId).ToListAsync();
            foreach (Ghe seat in seats)
            {
                Chitietxuatchieu seatDetail = new Chitietxuatchieu
                {
                    MaGhe = seat.MaGhe,
                    MaXuatChieu = slotId,
                    TrangThai = false,
                };
                db.Chitietxuatchieus.Add(seatDetail);
            }
            await db.SaveChangesAsync();
            result.success = true;
            result.message = "Tạo chi tiết ghế thành công";
            return result;
        }

        public Task<ResultResponse<object>> DeleteSeatByRoomId(string roomId)
        {
            ResultResponse<object> result = new ResultResponse<object>();
            IQueryable<Ghe> seatsToDelete = db.Ghes.Where(g => g.MaPhong == roomId);
            db.Ghes.RemoveRange(seatsToDelete);
            db.SaveChanges();
            result.success = true;
            result.message = "Xóa ghế thành công";
            return Task.FromResult(result);
        }

        public async Task<decimal> GetTotalSeatPrice(List<string> seats)
        {
            decimal total = await db.Ghes
                .Where(s => seats.Contains(s.MaGhe))
                .SumAsync(s => s.Giaghe.Value);

            return total;
        }

        public async Task<ResultResponse<object>> UpdateSeat(string seatId, UpdateSeatRequest seat)
        {
            ResultResponse<object> result = new ResultResponse<object>();
            Ghe? existingSeat = await db.Ghes.FindAsync(seatId);
            if (existingSeat == null)
            {
                result.success = false;
                result.message = "Ghế không tồn tại";
                return result;
            }
            existingSeat.Giaghe = seat.price;
            existingSeat.LoaiGhe = seat.type;
            await db.SaveChangesAsync();
            result.success = true;
            result.message = "Cập nhật ghế thành công";
            return result;
        }



    }
}

