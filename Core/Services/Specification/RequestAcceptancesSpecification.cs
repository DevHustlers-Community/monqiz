using Domain.Interfaces.Specification;

namespace Services.Specification
{
    internal class RequestAcceptancesSpecification : BaseSpecification<RequestAcceptance>
    {
        public RequestAcceptancesSpecification(Guid requestId) : base(e => e.RequestId == requestId)
        {
            AddIncluding(e => e.User);
        }
    }
}