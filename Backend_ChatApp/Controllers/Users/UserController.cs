using Api_Layer.Controllers.Users;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
           var result =  await _userService.AddUserAsync(dto.Username,dto.Email,dto.Password,dto.Icon);
            if (!result.Success) { return BadRequest(result.Message); };
            return Ok(result.Message);
        }
        [HttpPatch("update-email")]
        public async Task<IActionResult> UpdateEmail([FromBody] UpdateEmailDto dto)
        {
            var result = await _userService.UpdateEmailAsync(dto.Id, dto.Password, dto.NewEmail);
            if (!result.Success) { return BadRequest(result.Message); };
            return Ok(result.Message);
        }
        [HttpPatch("update-password")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordDto dto)
        {
            var result = await _userService.UpdatePasswordAsync(dto.Id, dto.OldPassword,dto.NewPassword);
            if (!result.Success) { return BadRequest(result.Message); };
            return Ok(result.Message);
        }
        [HttpPatch("update-username")]
        public async Task<IActionResult> UpdateUsername([FromBody] UpdateUsernameDto dto)
        {
            var result = await _userService.UpdateUsernameAsync(dto.Id,dto.Password, dto.NewUsername);
            if (!result.Success) { return BadRequest(result.Message); };
            return Ok(result.Message);
        }
        [HttpPatch("update-icon")]
        public async Task<IActionResult> UpdateIcon([FromBody] UpdateIconDto dto)
        {
            var result = await _userService.UpdateIconAsync(dto.Id,dto.Icon);
            if (!result.Success) { return BadRequest(result.Message); }  ;
            return Ok(result.Message);
        }
        [HttpPost("login")]
        public async Task<IActionResult> ValidateLogin([FromBody] LoginDto dto)
        {
            var user = await _userService.ValidateLoginAsync(dto.Username,dto.Password);
            if (user == null) return Unauthorized("Invalid username or password");
            return Ok(new { user.Id, user.Username, user.Email, user.Icon });
        }

    }
}
