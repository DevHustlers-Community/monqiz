using FluentValidation;
using Shared.Dtos.Auth;
using System.Text.RegularExpressions;

namespace Shared.Validators.Auth;

public class LoginDtoValidator : AbstractValidator<LoginRequest>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email)
           .NotEmpty()
           .EmailAddress()
           .MaximumLength(100);

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}