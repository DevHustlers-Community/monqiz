namespace Shared.Dtos.Mail;

public sealed record NewHospitalMail(
    string HospitalName,
    string LocationUrl,
    string Governorate,
    string City,
    string? PhoneNumber,
    string? Email,
    string SubmittedBy);
