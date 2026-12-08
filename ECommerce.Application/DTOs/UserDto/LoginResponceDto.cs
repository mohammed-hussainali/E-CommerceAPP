namespace ECommerce.Application.DTOs.UserDto;

public class LoginResponceDto
{
    public LoginResponceDto(bool success = false, string? message = "", string? token = "", string? refreshToken = "")
    {
        Success = success;
        Message = message;
        Token = token;
        RefreshToken = refreshToken;
    }

    public bool Success { get; set; }
    public string? Message { get; set; }
    public string? Token { get; set; }
    public string? RefreshToken { get; set; }



}
