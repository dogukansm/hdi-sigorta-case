using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Entity.Dto.Auth; 
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HDI.Services.Api.Controllers
{
    [ApiController]
    [ApiExplorerSettings(GroupName = "Auth")]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
        {
            var result = await _authService.LoginAsync(model);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto model)
        {
            var result = await _authService.RegisterAsync(model);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto model)
        {
            var result = await _authService.RefreshTokenAsync(model.RefreshToken);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("revoke")]
        [Authorize]
        public async Task<IActionResult> Revoke([FromBody] RefreshTokenRequestDto model)
        {
            var result = await _authService.RevokeTokenAsync(model.RefreshToken);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto model)
        {
            var userIdString = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? 
                               User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;
            
            if (!Guid.TryParse(userIdString, out Guid userId))
                return Unauthorized();

            var result = await _authService.ChangePasswordAsync(userId, model);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("update-profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestDto model)
        {
            var userIdString = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? 
                               User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;
            
            if (!Guid.TryParse(userIdString, out Guid userId))
                return Unauthorized();

            var result = await _authService.UpdateProfileAsync(userId, model);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
