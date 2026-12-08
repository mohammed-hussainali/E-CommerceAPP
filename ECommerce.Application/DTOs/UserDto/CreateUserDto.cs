using System.Buffers.Text;

namespace ECommerce.Application.DTOs.UserDto;

public class CreateUserDto:BaseUser
{
    public string FullName { get; set; }
    public string ConfirmPassword { get; set; }

}
