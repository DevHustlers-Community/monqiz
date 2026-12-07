using Domain.Interfaces.Specification;
using Shared.Enums;

namespace Services.Specification
{
    internal class HospitalSpecification : BaseSpecification<Hospital>
    {
        public HospitalSpecification(Guid id)

            :
            base(e => (e.Id == id && e.IsDeleted == false))
        {
            AddIncluding(e => e.Address);
        }

        /// <summary>
        /// Initializes a specification for non-deleted hospitals with a pending status and includes their addresses.
        /// </summary>
        public HospitalSpecification()
              : base(e => e.IsDeleted == false &&
                e.Status == HospitalStatus.Pending)
        {
            AddIncluding(e => e.Address);
        }

        public HospitalSpecification(string? governorate, string? city)
            : base(e => e.IsDeleted == false && (string.IsNullOrEmpty(governorate) || e.Address.Governorate == governorate) &&
           (string.IsNullOrEmpty(city) || e.Address.City == city))
        {
            AddIncluding(e => e.Address);
        }

        public HospitalSpecification(string? governorate, string? city, int pageIndex)
            : this(governorate, city)
        {
            ApplyPagenation(pageIndex);
        }

        public HospitalSpecification(int pageIndex)
    : this()
        {
            ApplyPagenation(pageIndex);
        }
    }
}