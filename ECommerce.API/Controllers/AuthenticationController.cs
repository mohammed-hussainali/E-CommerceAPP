using System.Security.Claims;
using ECommerce.Application.DTOs.UserDto;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AuthenticationController(IAuthenticationServices authenticationServices) : ControllerBase
    {
        [HttpPost("create")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto userDto)
        {
            var result = await authenticationServices.CreateUser(userDto);
            return result.Success
                ? StatusCode(StatusCodes.Status201Created, result)
                : BadRequest(result);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginUser([FromBody] LoginUserDto userDto)
        {
            var result = await authenticationServices.LoginUser(userDto);
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        [HttpPost("refreshToken")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto request)
        {
            var result = await authenticationServices.RetriveToken(request.RefreshToken);
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenDto request)
        {
            await authenticationServices.Logout(request.RefreshToken);
            return NoContent();
        }

        [HttpPost("changePassword")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await authenticationServices.ChangePassword(userId, request);
            return result.Success ? NoContent() : BadRequest(result);
        }
    }
}
