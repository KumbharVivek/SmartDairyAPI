using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartDairy.DTO;
using SmartDairy.Interface;

namespace SmartDairy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [AllowAnonymous]
        [HttpPost("Register")]
        public async Task<IActionResult> Register(UserRegisterDTO dto)
        {
            var result = await _authService.Register(dto);

            if (result == "Email already exists.")
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = result
                });
            }

            return Ok(new
            {
                Success = true,
                Message = result
            });
        }


        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var token = await _authService.Login(dto);

            if (token == "Invalid Email or Password")
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = token
                });
            }

            return Ok(new
            {
                Success = true,
                Token = token
            });
        }
    }
}