using Domain.Interfaces.Specification;
using Shared.Enums;

namespace Services.Specification
{
    internal class AvailableHospitalSpecification : BaseSpecification<Hospital>
    {
        public AvailableHospitalSpecification(Guid id) : base(e => e.Id == id && e.IsDeleted == false
            && e.Status == HospitalStatus.Accepted)
        {
            AddIncluding(e => e.Address);
        }

        public AvailableHospitalSpecification(string? governorate, string? city) : base(e => e.IsDeleted == false
            && e.Status == HospitalStatus.Accepted
            && (string.IsNullOrEmpty(governorate) || e.Address.Governorate == governorate)
            && (string.IsNullOrEmpty(city) || e.Address.City == city))
        {
        }

        public AvailableHospitalSpecification(string? governorate, string? city, int pageIndex, int pageSize = 10)
            : this(governorate, city)
        {
            AddIncluding(e => e.Address);
            AddOrder(e => e.Name);
            AddThenByAsc(e => e.Id);
            ApplyPagenation(pageIndex, pageSize);
        }
    }
}