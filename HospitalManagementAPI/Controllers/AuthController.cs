
using HospitalManagementAPI.Interfaces.IManager;
using HospitalManagementAPI.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthManager _authManager;

        public AuthController(IAuthManager authManager)
        {
            _authManager = authManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Register registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authManager.RegisterAsync(registerDto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authManager.LoginAsync(loginDto);
            return result.Success ? Ok(result) : Unauthorized(result);
        }
        [HttpPost("signout/{userId}")]
        [Authorize] // Any authenticated user can sign out
        public async Task<IActionResult> SignOut(string userId)
        {
            var result = await _authManager.SignOut(userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
