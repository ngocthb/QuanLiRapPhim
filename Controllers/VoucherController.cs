using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Controllers
{
    [Authorize]
    [Route("api/voucher")]
    [ApiController]
    public class VoucherController : ControllerBase
    {
        private readonly IVoucherService _voucherService;

        public VoucherController(IVoucherService voucherService)
        {
            _voucherService = voucherService;
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> CreateNewVoucher([FromBody] List<VoucherRequest> vouchers)
        {
            ResultResponse<object> response = await _voucherService.CreateVoucher(vouchers);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllVoucher(
                [FromQuery] int limit = 10,
                [FromQuery] int page = 1,
                [FromQuery] string? search = null)
        {
            ResultResponse<List<VoucherResponse>> response =
                await _voucherService.GetAllVoucher(limit, page, search);

            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetVoucherDetails(string id)
        {
            ResultResponse<VoucherResponse> response =
                await _voucherService.GetVoucherDetails(id);

            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateVoucher([FromBody] VoucherRequest voucher, string id)
        {
            ResultResponse<object> response = await _voucherService.UpdateVoucher(voucher, id);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVoucher(string id)
        {
            ResultResponse<object> response = await _voucherService.DeleteVoucher(id);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

    }
}
