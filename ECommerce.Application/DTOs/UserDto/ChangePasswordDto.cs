using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.UserDto;

public record ChangePasswordDto(
    [Required] string CurrentPassword,
    [Required] string NewPassword);
