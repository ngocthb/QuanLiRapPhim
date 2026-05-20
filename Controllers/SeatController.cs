using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Controllers
{
    [Authorize(Roles = "admin")]
    [Route("api/seat")]
    [ApiController]
    public class SeatController : ControllerBase
    {
        private readonly ISeatService _seatService;
        public SeatController(ISeatService seatService)
        {
            _seatService = seatService;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSeat(string id, [FromBody] UpdateSeatRequest seat)
        {
            ResultResponse<object> result = await _seatService.UpdateSeat(id, seat);
            if (result.success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

    }
}
