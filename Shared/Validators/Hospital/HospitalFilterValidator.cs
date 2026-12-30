using FluentValidation;
using Shared.Dtos.Hospital;

namespace Shared.Validators.Hospital
{
    public class HospitalFilterValidator : AbstractValidator<HospitalFilter>
    {
        public HospitalFilterValidator()
        {
            RuleFor(x => x.Governorate)
                .MaximumLength(50)
                .WithMessage("Governorate cannot exceed 50 characters.")
                .When(x => !string.IsNullOrEmpty(x.Governorate));

            RuleFor(x => x.City)
                .MaximumLength(50)
                .WithMessage("City cannot exceed 50 characters.")
                .When(x => !string.IsNullOrEmpty(x.City));

            RuleFor(x => x.PageIndex)
                .GreaterThan(0)
                .WithMessage("PageIndex must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 10)
                .WithMessage("PageSize must be between 1 and 10.");
        }
    }
}