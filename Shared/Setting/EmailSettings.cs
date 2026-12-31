namespace Shared.Setting;

public sealed record EmailSettings(
    string Host,
    int Port,
    string Password,
    string FromEmail,
    string FromName = "Monqiz",
    bool UseSsl = false);