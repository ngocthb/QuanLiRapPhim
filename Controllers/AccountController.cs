using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Enums;
using quanlirapphim.Models;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Controllers
{

    [Route("api/account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> Profile()
        {
            string? userId = User.FindFirst("UserId")?.Value;
            ResultResponse<Thanhvien> response = await _accountService.GetProfile(userId);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);

        }

        [HttpPut]
        public async Task<IActionResult> UpdateAccount([FromBody] AccountRequest account)
        {
            string? userId = User.FindFirst("UserId")?.Value;
            ResultResponse<object> response = await _accountService.UpdateAccount(account, userId);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [Authorize(Roles = "admin")]
        [HttpPut("ban/{userId}")]
        public async Task<IActionResult> BanAccount(string userId)
        {
            ResultResponse<object> response = await _accountService.BanAccount(userId);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }


        [Authorize(Roles = "admin")]
        [HttpPut("active/{userId}")]
        public async Task<IActionResult> ActiveAccount(string userId)
        {
            ResultResponse<object> response = await _accountService.ActiveAccount(userId);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllAccount([FromQuery] int limit = 10, [FromQuery] int page = 1, [FromQuery] string search = "", [FromQuery] AccountType role = AccountType.All)
        {
            ResultResponse<List<Thanhvien>> response = await _accountService.GetAllAccout(limit, page, search, role);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
    }
}
