using Shared.Dtos.Hospital;
using Shared.Enums;

namespace Shared.Dtos.Request;

public record RequestCreateByUserRequest(
HospitalCreateRequest Hospital,
BloodType BloodType,
int UnitsNeeded,
DateTime? RequiredDate,
string? Details);