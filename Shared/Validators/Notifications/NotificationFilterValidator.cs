using FluentValidation;
using Shared.Dtos.Notifications;

namespace Shared.Validators.Notifications
{
    public class NotificationFilterValidator : AbstractValidator<NotificationFilter>
    {
        public NotificationFilterValidator()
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