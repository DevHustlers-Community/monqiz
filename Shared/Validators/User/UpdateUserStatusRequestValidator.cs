using FluentValidation;
using Shared.Dtos.User;

namespace Shared.Validators.User
{
    public class UpdateUserStatusRequestValidator : AbstractValidator<UpdateUserStatusRequest>
    {
        public UpdateUserStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Invalid user status.");
        }
    }
}
