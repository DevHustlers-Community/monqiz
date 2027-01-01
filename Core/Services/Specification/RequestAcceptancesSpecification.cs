using Domain.Interfaces.Specification;
using Shared.Enums;

namespace Services.Specification
{
    internal class RequestAcceptancesSpecification : BaseSpecification<RequestAcceptance>
    {
        public RequestAcceptancesSpecification(Guid requestId) : base(e => e.RequestId == requestId
        && e.AcceptanceStatus != DonationStatus.Cancelled)
        {
            AddIncluding(e => e.User);
            AddOrderDesc(e => e.AcceptanceStatus);
        }
    }
}