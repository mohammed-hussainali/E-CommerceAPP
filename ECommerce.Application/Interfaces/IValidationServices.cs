using ECommerce.Application.DTOs.ResponseDTOs;
using FluentValidation;

namespace ECommerce.Application.Interfaces;

public interface IValidationServices
{
    Task<ResponsDTO> ValidationAsync<T>(T model, IValidator<T> validator);
}
