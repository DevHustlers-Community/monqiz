using FluentValidation;
using Shared.Dtos.User;

namespace Shared.Validators.User
{
    public class UserFilterValidator : AbstractValidator<UserFilter>
    {
        public UserFilterValidator()
        {
            RuleFor(x => x.Search)
                .MaximumLength(100)
                .When(x => !string.IsNullOrEmpty(x.Search));

            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue);

            RuleFor(x => x.BloodType)
                .IsInEnum()
                .When(x => x.BloodType.HasValue);

            RuleFor(x => x.PageIndex)
                .GreaterThan(0)
                .WithMessage("PageIndex must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50)
                .WithMessage("PageSize must be between 1 and 50.");
        }
    }
}
