namespace ECommerce.Application.DTOs.ResponseDTOs;

public class ResponsDTO
{
    public bool Success { get; set; }
    public string? Message { get; set; }

    public ResponsDTO(bool success = false, string? message = null)
    {
        Success = success;
        Message = message;
    }
}
public class ResponsDTO<T> : ResponsDTO
{
    public T? Data { get; set; }
    public ResponsDTO(bool success = false, string? message = null, T? data = default)
    : base(success, message)
    {
        Data = data;
    }
}
