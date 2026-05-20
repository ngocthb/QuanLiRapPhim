using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Services.Interfaces;


namespace quanlirapphim.Controllers
{
    [Authorize(Roles = "admin")]
    [Route("api/staff")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _staffService;
        public StaffController(IStaffService staffService)
        {
            _staffService = staffService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateStaff([FromBody] RegisterStaffRequest request)
        {
            ResultResponse<object> response = await _staffService.CreateStaff(request);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }


        [HttpGet]
        public async Task<IActionResult> GetAllStaff([FromQuery] int limit = 10, [FromQuery] int page = 1, [FromQuery] string search = "")
        {
            ResultResponse<List<StaffResponse>> response = await _staffService.GetAllStaff(limit, page, search);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
        [HttpGet("{staffId}")]
        public async Task<IActionResult> GetStaffById(string staffId)
        {
            ResultResponse<StaffResponse> response = await _staffService.GetStaffDetails(staffId);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpPut("{staffId}")]
        public async Task<IActionResult> UpdateStaff(string staffId, [FromBody] RegisterStaffRequest request)
        {
            ResultResponse<object> response = await _staffService.UpdateStaff(staffId, request);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpDelete("{staffId}")]
        public async Task<IActionResult> DeleteStaff(string staffId)
        {
            ResultResponse<object> response = await _staffService.DeleteStaff(staffId);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);

        }
    }
}
