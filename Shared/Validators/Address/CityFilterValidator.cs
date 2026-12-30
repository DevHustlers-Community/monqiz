using FluentValidation;
using Shared.Dtos.Address;

namespace Shared.Validators.Address
{
    public class CityFilterValidator : AbstractValidator<CityFilter>
    {
        public CityFilterValidator()
        {
            RuleFor(x => x.Governorate)
                .MaximumLength(50)
                .WithMessage("Governorate cannot exceed 50 characters.")
                .When(x => !string.IsNullOrEmpty(x.Governorate));

            RuleFor(x => x.PageIndex)
                .GreaterThan(0)
                .WithMessage("PageIndex must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50)
                .WithMessage("PageSize must be between 1 and 50.");
        }
    }
}
