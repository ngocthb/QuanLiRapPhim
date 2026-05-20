using Microsoft.AspNetCore.Mvc;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _accountService;
        public AuthController(IAuthService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest account)
        {
            ResultResponse<object> response = await _accountService.Register(account);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest account)
        {
            ResultResponse<LoginResponse> response = await _accountService.Login(
               account
                );
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
    }
}
