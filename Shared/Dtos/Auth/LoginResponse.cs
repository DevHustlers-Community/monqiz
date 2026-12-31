namespace Shared.Dtos.Auth
{
    public sealed record LoginResponse(string Token, string RefreshToken);
}