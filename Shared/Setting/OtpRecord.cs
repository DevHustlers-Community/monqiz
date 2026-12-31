namespace Shared.Setting;

public sealed record OtpRecord(string Hash, DateTime ExpiresAt, int Attempts);