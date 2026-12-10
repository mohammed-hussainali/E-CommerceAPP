using ECommerce.Application.DTOs.UserDto;
using FluentValidation;

namespace ECommerce.Application.Validation;

public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is Required")
            .Length(8, 100).WithMessage("the length of Email should be between 8 and 100")
            .EmailAddress().WithMessage("Invalid Email Format");

        RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name  is Required")
                .Length(8, 100).WithMessage("the length should be between 8 and 100");
        RuleFor(x => x.PassWord)
              .NotEmpty().WithMessage("PassWord  is Required")
              .MinimumLength(8).WithMessage("PassWord Should at least is 8 char")
              .Matches(@"[A-Z]").WithMessage("PassWord Must contains at least one Upper letter")
              .Matches(@"[a-z]").WithMessage("PassWord Must contains at least one lower letter")
              .Matches(@"\d").WithMessage("PassWord Must contains at least one digit")
              .Matches(@"[^\w]").WithMessage("PassWord Must contains at least one special character");

        RuleFor(x => x.ConfirmPassword)
             .NotEmpty().WithMessage("ConfirmPassword  is Required")
             .Equal(x => x.PassWord).WithMessage("ConfirmPassword  not equals Password");


    }
}
