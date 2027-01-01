namespace Shared.Setting;

public sealed record EmailSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "Monqiz";
    public bool UseSsl { get; set; }
}