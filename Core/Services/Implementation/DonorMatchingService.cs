using Shared.Enums;

namespace Services.Implementation
{
    public class DonorMatchingService(IDonorMatchingRepo _donorMatching) : IDonorMatchingService
    {
        private static readonly Dictionary<BloodType, BloodType[]> _compatibility = new()
        {
            [BloodType.A_Positive] = [BloodType.A_Positive, BloodType.A_Negative, BloodType.O_Positive, BloodType.O_Negative],

            [BloodType.A_Negative] = [BloodType.A_Negative, BloodType.O_Negative],

            [BloodType.B_Positive] = [BloodType.B_Positive, BloodType.B_Negative, BloodType.O_Positive, BloodType.O_Negative],

            [BloodType.B_Negative] = [BloodType.B_Negative, BloodType.O_Negative],

            [BloodType.AB_Positive] = Enum.GetValues<BloodType>().Where(e => e != BloodType.Unknown).ToArray(),

            [BloodType.AB_Negative] = [BloodType.AB_Negative, BloodType.A_Negative, BloodType.B_Negative, BloodType.O_Negative],

            [BloodType.O_Positive] = [BloodType.O_Positive, BloodType.O_Negative],

            [BloodType.O_Negative] = [BloodType.O_Negative]
        };

        public bool CanDonorAsync(BloodType patientBlood, BloodType donorBlood)
        {
            if (!_compatibility.TryGetValue(patientBlood, out var matchingBloods))
                throw new BadRequestException("Invalid blood type.");
            return matchingBloods.Contains(donorBlood);
        }

        public async Task<IEnumerable<Guid>> FindMatchingDonorsAsync(Guid addressId, Guid userId, BloodType blood)
        {
            if (!_compatibility.TryGetValue(blood, out var matchingBloods))
                throw new BadRequestException("Invalid blood type.");

            return await _donorMatching.GetAll(userId, addressId, matchingBloods);
        }
    }
}