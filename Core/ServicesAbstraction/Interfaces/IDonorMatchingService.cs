using Shared.Enums;

namespace ServicesAbstraction.Interfaces
{
    public interface IDonorMatchingService
    {
        Task<IEnumerable<Guid>> FindMatchingDonorsAsync(Guid addressId, Guid userId, BloodType blood);

        bool CanDonorAsync(BloodType patientBlood, BloodType donorBlood);
    }
}