using FluentValidation;
using Shared.Dtos.Hospital;
using Shared.Validators.Address;

namespace Shared.Validators.Hospital
{
    public class HospitalCreateRequestValidator : AbstractValidator<HospitalCreateRequest>
    {
        public HospitalCreateRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.LocationUrl)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.PhoneNumber)
                .MaximumLength(20)
                .Matches(@"^01[0125][0-9]{8}$")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                .WithMessage("Please enter a valid Egyptian mobile number (e.g. 01012345678).");

            RuleFor(x => x.Email)
                .MaximumLength(150)
                .EmailAddress()
                .When(x => !string.IsNullOrEmpty(x.Email));

            RuleFor(x => x.Address)
                .NotNull()
                .SetValidator(new AddressCreateRequestValidator());
        }
    }
}