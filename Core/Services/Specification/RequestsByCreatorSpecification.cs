using Domain.Interfaces.Specification;

namespace Services.Specification
{
    internal class RequestsByCreatorSpecification : BaseSpecification<Request>
    {
        public RequestsByCreatorSpecification(Guid userId) :
            base(r => r.CreatorUserId == userId)
        {
        }

        public RequestsByCreatorSpecification(Guid userId, int pageIndex, int pageSize) : this(userId)
        {
            AddIncluding(r => r.Hospital);
            AddIncluding(r => r.Hospital.Address);
            AddOrderDesc(r => r.CreatedAt);
            ApplyPagenation(pageIndex, pageSize);
        }
    }
}