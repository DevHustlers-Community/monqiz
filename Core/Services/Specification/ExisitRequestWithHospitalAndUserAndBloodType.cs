using Domain.Interfaces.Specification;
using Shared.Enums;

namespace Services.Specification
{
    internal class ExisitRequestWithHospitalAndUserAndBloodType : BaseSpecification<Request>
    {
        public ExisitRequestWithHospitalAndUserAndBloodType(Guid hospitalId, Guid userId, BloodType type) : base(e =>
            e.HospitalId == hospitalId && e.CreatorUserId == userId && e.BloodType == type
            && (e.Status == RequestStatus.Pending || e.Status == RequestStatus.Approved))
        {
        }
    }
}