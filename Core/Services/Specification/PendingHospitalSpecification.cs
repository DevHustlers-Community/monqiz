using Domain.Interfaces.Specification;
using Shared.Dtos.Hospital;

namespace Services.Specification
{
    internal class PendingHospitalSpecification : BaseSpecification<Hospital>
    {
        public PendingHospitalSpecification() : base(e => e.IsDeleted == false
            && e.Status == Shared.Enums.HospitalStatus.Pending)
        {
        }

        public PendingHospitalSpecification(PendingHospitalFilter filter) : this()
        {
            AddIncluding(e => e.Address);
            AddOrder(e => e.Name);
            AddThenByAsc(e => e.Id);
            ApplyPagenation(filter.PageIndex, filter.PageSize);
        }
    }
}