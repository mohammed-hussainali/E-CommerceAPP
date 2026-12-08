using ECommerce.Application.DTOs.UserDto;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AuthenticationController(IAuthenticationServices authenticationServices) : ControllerBase
    {
        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto userDto)
        {
            var result = await authenticationServices.CreateUser(userDto);
            return result.Success
                ? StatusCode(StatusCodes.Status201Created, result)
                : BadRequest(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUser([FromBody] LoginUserDto userDto)
        {
            var result = await authenticationServices.LoginUser(userDto);
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        [HttpPost("refreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto request)
        {
            var result = await authenticationServices.RetriveToken(request.RefreshToken);
            return result.Success ? Ok(result) : Unauthorized(result);
        }
    }
}
