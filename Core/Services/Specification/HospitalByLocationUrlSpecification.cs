using Domain.Interfaces.Specification;

namespace Services.Specification
{
    internal class HospitalByLocationUrlSpecification : BaseSpecification<Hospital>
    {
        public HospitalByLocationUrlSpecification(string locationUrl) : base(e => e.LocationUrl == locationUrl)
        {
        }
    }
}