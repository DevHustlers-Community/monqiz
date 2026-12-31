using FluentValidation;
using Shared.Dtos.Request;
using Shared.Enums;

namespace Shared.Validators.Request
{
    public class RequestCreateRequestValidator : AbstractValidator<RequestCreateRequest>
    {
        public RequestCreateRequestValidator()
        {
            RuleFor(x => x.BloodType)
                .IsInEnum()
                .NotEqual(BloodType.Unknown)
                .WithMessage("Can not create request without blood type.");

            RuleFor(x => x.UnitsNeeded)
                .InclusiveBetween(1, 10)
                .WithMessage("Range is between 1 to 10.");

            RuleFor(x => x.RequiredDate)
                .Must(date => date!.Value >= DateTime.UtcNow)
                .When(x => x.RequiredDate.HasValue)
                .WithMessage("Can not create request with an old date.");

            RuleFor(x => x.Details)
                .MaximumLength(200);

            RuleFor(x => x.HospitalId)
                .NotEmpty()
                .WithMessage("HospitalId is required.");
        }
    }
}