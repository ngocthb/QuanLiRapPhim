using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Controllers
{
    [Authorize(Roles = "admin")]
    [Route("api/room")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] RoomRequest room)
        {
            ResultResponse<object> result = await _roomService.CreateRoom(room);
            if (result.success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoom([FromQuery] int limit = 10,
                [FromQuery] int page = 1,
                [FromQuery] string? search = null)
        {
            ResultResponse<List<RoomResponse>> result = await _roomService.GetAllRoom(limit, page, search);
            if (result.success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomDetails(string id)
        {
            ResultResponse<RoomResponse> result = await _roomService.GetDetails(id);
            if (result.success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("seats")]
        public async Task<IActionResult> GetAllSeat(string roomId, string slotId)
        {
            ResultResponse<RoomSeatResponse> result = await _roomService.GetAllSeat(roomId, slotId);
            if (result.success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(string id, [FromBody] RoomRequest room)
        {
            ResultResponse<object> result = await _roomService.UpdateRoom(id, room);
            if (result.success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(string id)
        {
            ResultResponse<object> result = await _roomService.DeleteRoom(id);
            if (result.success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}
