using FluentValidation;
using Shared.Dtos.Auth;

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