using FluentValidation;
using Shared.Dtos.Auth;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Shared.Validators.Auth;

public class ForgotPasswordDtoValidator
    : AbstractValidator<ForgetPasswordRequest>
{
    public ForgotPasswordDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(100);
    }
}