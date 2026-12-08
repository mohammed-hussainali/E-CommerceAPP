using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.Interfaces;
using FluentValidation;

namespace ECommerce.Infrastructure.Identity;

public class ValidationServices : IValidationServices
{
    public async Task<ResponsDTO> ValidationAsync<T>(T model, IValidator<T> validator)
    {
        var validationResult = await validator.ValidateAsync(model);

        if (!validationResult.IsValid)
        {
            List<string> errors = validationResult.Errors.Select(error => error.ErrorMessage).ToList();
            var message = string.Join("، ", errors);


            return new ResponsDTO(success: false, message: message);
        }
        return new ResponsDTO(success: true);
    }
}
