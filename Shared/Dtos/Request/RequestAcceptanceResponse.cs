using Shared.Enums;

namespace Shared.Dtos.Request;

public sealed record RequestAcceptanceResponse(
    string DonorFullName,
    string DonorPhoneNumber,
    BloodType BloodType,
    DonationStatus Status,
    DateTime CreatedAt,
    Guid DonorId);