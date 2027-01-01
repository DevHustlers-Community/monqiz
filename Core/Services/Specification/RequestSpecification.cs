using Domain.Interfaces.Specification;
using Shared.Enums;

namespace Services.Specification
{
    internal class RequestSpecification : BaseSpecification<Request>
    {
        public RequestSpecification(Guid id) : base(e => e.Id == id)
        {
            AddIncluding(e => e.Hospital);
            AddIncluding(e => e.Hospital.Address);
        }

        public RequestSpecification(Guid id, bool needAcceptedRequest) : this(id)
        {
            if (needAcceptedRequest)
                AddIncluding(e => e.RequestAcceptances);
        }

        public RequestSpecification(BloodType? blood) : base(e => (blood == null || e.BloodType == blood)
            && e.Status == RequestStatus.Approved)
        {
        }

        public RequestSpecification(BloodType? blood, int pageIndex, int pageSize = 10) :
            this(blood)
        {
            AddIncluding(e => e.Hospital);
            AddIncluding(e => e.Hospital.Address);
            ApplyPagenation(pageIndex, pageSize);
            AddOrder(e => e.RequiredDate ?? e.CreatedAt);
        }

        public RequestSpecification(Guid hospitalId, RequestStatus status)
      : base(e => e.HospitalId == hospitalId && e.Status == status)
        {
            AddIncluding(e => e.Hospital);
            AddIncluding(e => e.Hospital.Address);
        }
    }
}