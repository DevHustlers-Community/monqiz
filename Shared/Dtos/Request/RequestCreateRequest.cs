using Shared.Enums;

namespace Shared.Dtos.Request
{
    public class RequestCreateRequest
    {
        public BloodType BloodType { get; set; }

        public int UnitsNeeded { get; set; }

        public DateTime? RequiredDate { get; set; }

        public string? Details { get; set; }

        public Guid HospitalId { get; set; }
    }
}