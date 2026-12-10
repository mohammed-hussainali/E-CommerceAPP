using ECommerce.Application.DTOs.UserDto;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleConstants.AdminRole)]
    public class UserAdminController(IUserManagment userManagment) : ControllerBase
    {

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            IEnumerable<UserResponceDto> users = await userManagment.GetAll();

            return Ok(users);
        }
        
         [HttpGet("id/{id}")]
         [Authorize(Roles = RoleConstants.AdminRole)]
        public async Task<ActionResult> GetUserById(string id)
        {
            var  result = await userManagment.GetByID(id);

            if (!result.Success)
                return NotFound(result);


            return Ok(result);
        }
        
         [HttpGet("{email}")]
         [Authorize(Roles = RoleConstants.AdminRole)]

        public async Task<ActionResult> GetUserByEmail([FromQuery]string email)
        {
            var result = await userManagment.GetByEmail(email);
            
            if (!result.Success)
                return NotFound(result);


            return Ok(result);
        }
    }
}
