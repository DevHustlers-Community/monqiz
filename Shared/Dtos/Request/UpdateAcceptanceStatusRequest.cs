using Shared.Enums;

namespace Shared.Dtos.Request
{
    public class UpdateAcceptanceStatusRequest
    {
        public DonationStatus Status { get; set; }
    }
}