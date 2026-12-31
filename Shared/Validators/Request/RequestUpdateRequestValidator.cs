using FluentValidation;
using Shared.Dtos.Request;
using Shared.Enums;

namespace Shared.Validators.Request
{
    public class RequestUpdateRequestValidator : AbstractValidator<RequestUpdateRequest>
    {
        public RequestUpdateRequestValidator()
        {
            RuleFor(x => x.BloodType)
                .IsInEnum()
                .NotEqual(BloodType.Unknown)
                .WithMessage("Can not update request without blood type.");

            RuleFor(x => x.UnitsNeeded)
                .InclusiveBetween(1, 10)
                .WithMessage("Range is between 1 to 10.");

            RuleFor(x => x.RequiredDate)
                .Must(date => date!.Value >= DateTime.UtcNow)
                .When(x => x.RequiredDate.HasValue)
                .WithMessage("Can not update request with an old date.");

            RuleFor(x => x.Details)
                .MaximumLength(200);
        }
    }
}