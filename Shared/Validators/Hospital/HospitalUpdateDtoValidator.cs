using FluentValidation;
using Shared.Dtos.Hospital;

namespace Shared.Validators.Hospital
{
    public class HospitalUpdateDtoValidator : AbstractValidator<HospitalUpdateRequest>
    {
        public HospitalUpdateDtoValidator()
        {
            RuleFor(x => x.PhoneNumber)
                 .MaximumLength(20)
                 .Matches(@"^01[0125][0-9]{8}$")
                 .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                 .WithMessage("Please enter a valid Egyptian mobile number (e.g. 01012345678).");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Email)
                .NotEmpty()
                .MaximumLength(150)
                .EmailAddress();
        }
    }
}