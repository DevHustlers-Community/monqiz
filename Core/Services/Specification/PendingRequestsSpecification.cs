using Domain.Interfaces.Specification;
using Shared.Enums;

namespace Services.Specification
{
    internal class PendingRequestsSpecification : BaseSpecification<Request>
    {
        public PendingRequestsSpecification()
            : base(e => e.Status == RequestStatus.Pending)
        {
        }

        public PendingRequestsSpecification(int pageIndex, int pageSize = 10)
            : this()
        {
            AddIncluding(e => e.Hospital);
            AddIncluding(e => e.Hospital.Address);
            ApplyPagenation(pageIndex, pageSize);
            AddOrder(e => e.RequiredDate ?? e.CreatedAt);
        }
    }
}
