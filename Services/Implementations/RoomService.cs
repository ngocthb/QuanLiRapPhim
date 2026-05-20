using Microsoft.EntityFrameworkCore;
using quanlirapphim.Data;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Models;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Services.Implementations
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext db;
        private readonly ISeatService _seatService;
        public RoomService(AppDbContext context, ISeatService seatService)
        {
            db = context;
            _seatService = seatService;
        }
        public async Task<ResultResponse<object>> CreateRoom(RoomRequest room)
        {
            ResultResponse<object> response = new ResultResponse<object>
            {
                success = true,
                message = "Tạo phòng chiếu thành công",

            };
            Phongchieu newRoom = new Phongchieu
            {
                TenPhong = room.name,
                TongSoGhe = room.column * room.row,
            };
            await db.Phongchieus.AddAsync(newRoom);
            await db.SaveChangesAsync();
            string roomId = newRoom.MaPhong;
            await _seatService.CreateSeat(new SeatRequest { roomId = roomId, row = room.row, column = room.column, price = room.price });

            return response;
        }

        public async Task<ResultResponse<object>> DeleteRoom(string roomId)
        {
            ResultResponse<object> response = new ResultResponse<object>
            {
                success = true,
                message = "Xóa phòng chiếu thành công",
            };
            Phongchieu? room = await db.Phongchieus.FindAsync(roomId);
            if (room == null)
            {
                response.success = false;
                response.message = "Không tìm thấy phòng chiếu";
                return response;
            }
            db.Phongchieus.Remove(room);
            await db.SaveChangesAsync();
            return response;

        }

        public async Task<ResultResponse<List<RoomResponse>>> GetAllRoom(int limit, int page, string search)
        {
            ResultResponse<List<RoomResponse>> response = new ResultResponse<List<RoomResponse>>
            {
                success = true,
                message = "Lấy danh sách phòng chiếu thành công",

            };

            IQueryable<Phongchieu> query = db.Phongchieus.AsQueryable();


            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.TenPhong.Contains(search));
            }

            List<Phongchieu> rooms = await query.Skip((page - 1) * limit).Take(limit).ToListAsync();
            response.Data = rooms.Select(x => new RoomResponse
            {
                id = x.MaPhong,
                name = x.TenPhong,
                totalSeat = x.TongSoGhe ?? 0
            }).ToList();
            return response;
        }

        public async Task<ResultResponse<RoomSeatResponse>> GetAllSeat(string roomId, string slotId)
        {
            ResultResponse<RoomSeatResponse> response = new ResultResponse<RoomSeatResponse>
            {
                success = true,
                message = "Lấy danh sách ghế trong phòng chiếu thành công",
            };
            RoomSeatResponse? roomSeat = await db.Phongchieus
                             .Include(x => x.Ghes)
                              .Include(x => x.Xuatchieus)
                              .ThenInclude(x => x.Chitietxuatchieus)
                                .Where(x => x.MaPhong == roomId
                                     && x.Xuatchieus.Any(y => y.MaXuatChieu == slotId))
                                  .Select(x => new RoomSeatResponse
                                  {

                                      name = x.TenPhong,
                                      totalSeat = x.TongSoGhe ?? 0,

                                      seats = x.Ghes.Select(g => new SeatResponse
                                      {
                                          id = g.MaGhe,
                                          row = g.HangGhe,
                                          column = g.CotGhe,
                                          type = g.LoaiGhe.Value,
                                          price = g.Giaghe.Value,
                                          status = x.Xuatchieus
                                      .Where(s => s.MaXuatChieu == slotId)
                                      .SelectMany(s => s.Chitietxuatchieus)
                                      .Any(ct => ct.MaGhe == g.MaGhe && ct.TrangThai == true)

                                      }).ToList()

                                  })
      .FirstOrDefaultAsync();

            if (roomSeat == null)
            {
                response.success = false;
                response.message = "Không tìm thấy phòng chiếu";
                return response;
            }

            response.Data = roomSeat;
            return response;
        }

        public async Task<ResultResponse<RoomResponse>> GetDetails(string roomId)
        {
            ResultResponse<RoomResponse> response = new ResultResponse<RoomResponse>
            {
                success = true,
                message = "Lấy chi tiết phòng chiếu thành công",
            };
            Phongchieu? room = await db.Phongchieus.FindAsync(roomId);
            if (room == null)
            {
                response.success = false;
                response.message = "Không tìm thấy phòng chiếu";
                return response;
            }
            RoomResponse roomResponse = new RoomResponse
            {
                name = room.TenPhong,
                totalSeat = room.TongSoGhe ?? 0
            };
            response.Data = roomResponse;
            return response;
        }

        public async Task<ResultResponse<object>> UpdateRoom(string roomId, RoomRequest room)
        {
            ResultResponse<object> response = new ResultResponse<object>
            {
                success = true,
                message = "Cập nhật phòng chiếu thành công",
            };
            Phongchieu? existingRoom = await db.Phongchieus.FindAsync(roomId);
            if (existingRoom == null)
            {
                response.success = false;
                response.message = "Không tìm thấy phòng chiếu";
                return response;
            }

            existingRoom.TenPhong = room.name;
            existingRoom.TongSoGhe = room.row * room.column;

            await _seatService.DeleteSeatByRoomId(roomId);
            await _seatService.CreateSeat(new SeatRequest { roomId = roomId, row = room.row, column = room.column, price = room.price });

            await db.SaveChangesAsync();
            return response;
        }
    }
}
