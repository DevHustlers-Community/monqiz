using Domain.Interfaces.Specification;

namespace Services.Specification
{
    internal class RequestWithAcceptedRequestSpecification : BaseSpecification<RequestAcceptance>
    {
        public RequestWithAcceptedRequestSpecification(Guid userId)
            : base(e => e.UserId == userId)
        {
            AddIncluding(e => e.Request);
            AddIncluding(e => e.Request.Hospital);
            AddIncluding(e => e.Request.Hospital.Address);
        }

        public RequestWithAcceptedRequestSpecification(Guid userId, int pageIndex) : this(userId)
        {
            ApplyPagenation(pageIndex);
        }

       
    }
}