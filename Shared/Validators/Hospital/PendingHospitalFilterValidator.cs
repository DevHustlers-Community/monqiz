using FluentValidation;
using Shared.Dtos.Hospital;

namespace Shared.Validators.Hospital
{
    public class PendingHospitalFilterValidator : AbstractValidator<PendingHospitalFilter>
    {
        public PendingHospitalFilterValidator()
        {
            RuleFor(x => x.PageIndex)
                .GreaterThan(0)
                .WithMessage("PageIndex must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 10)
                .WithMessage("PageSize must be between 1 and 10.");
        }
    }
}