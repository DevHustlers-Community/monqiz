using Shared.Enums;

namespace Shared.Dtos.Request;

public sealed record UpdateAcceptanceStatusRequest(DonationStatus Status);