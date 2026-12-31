using FluentValidation;
using Shared.Dtos.Request;
using Shared.Enums;

namespace Shared.Validators.Request
{
    public class RequestFilterValidator : AbstractValidator<RequestFilter>
    {
        public RequestFilterValidator()
        {
            RuleFor(x => x.BloodType)
                .Must(bt => bt != BloodType.Unknown)
                .WithMessage("Invalid blood type.")
                .When(x => x.BloodType != null);

            RuleFor(x => x.PageIndex)
                .GreaterThan(0)
                .WithMessage("PageIndex must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 10)
                .WithMessage("PageSize must be between 1 and 10.");
        }
    }
}