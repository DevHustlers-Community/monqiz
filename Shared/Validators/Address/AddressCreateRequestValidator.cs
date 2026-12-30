using FluentValidation;
using Shared.Dtos.Address;

namespace Shared.Validators.Address
{
    public class AddressCreateRequestValidator : AbstractValidator<AddressCreateRequest>
    {
        public AddressCreateRequestValidator()
        {
            RuleFor(x => x.City)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Governorate)
                .NotEmpty()
                .MaximumLength(50);
        }
    }
}