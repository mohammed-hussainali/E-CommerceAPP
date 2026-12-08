using ECommerce.Application.DTOs.UserDto;
using FluentValidation;

namespace ECommerce.Application.Validation;

public class LoginUserValidator : AbstractValidator<LoginUserDto>
{
    public LoginUserValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email is Required")
            .EmailAddress().WithMessage("Invalid Email Format");

        RuleFor(x => x.PassWord)
            .NotEmpty().WithMessage("Password is Required");
    }
}
