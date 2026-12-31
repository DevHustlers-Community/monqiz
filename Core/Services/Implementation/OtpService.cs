using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using ServicesAbstraction.Interfaces.Email;
using Shared.Dtos.Mail;
using Shared.Setting;
using System.Security.Cryptography;
using System.Text;

namespace Services.Implementation;

public class OtpService(IMemoryCache _cache, IConfiguration _config,
        IEmailService _emailService, UserManager<User> _userManager, IWebHostEnvironment _environment) : IOtpService
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(10);
    private const int MaxAttempts = 3;
    private static readonly object _verifyLock = new();

    private static string Key(Guid userId) => $"OTP_KEY:{userId.ToString()}";

    private readonly byte[] _secret = Encoding.UTF8.GetBytes(!string.IsNullOrWhiteSpace(_config["Otp:Secret"])
        ? _config["Otp:Secret"]! : throw new InvalidOperationException("Otp:Secret configuration is missing."));

    private string Hash(Guid userId, string otp)
    {
        using var hmac = new HMACSHA256(_secret);
        var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{userId.ToString()}:{otp}"));
        return Convert.ToHexString(bytes);
    }

    public Task<string> CreateOtp(Guid userId, string email)
    {
        var otp = RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString("D6");
        var record = new OtpRecord(Hash(userId, otp), DateTime.UtcNow.Add(Ttl), 0);
        _cache.Set(Key(userId), record, Ttl);
        return Task.FromResult(otp);
    }

    public async Task SendOtp(Guid userId, string email, bool isResetPassword = false)
    {
        var otp = await CreateOtp(userId, email);
        var targetEmail = _environment.IsDevelopment() && !string.IsNullOrWhiteSpace(_config["Admin:Email"])
            ? _config["Admin:Email"]!
            : email;

        var fullName = await _userManager.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => (u.FirstName + " " + u.LastName).Trim())
            .FirstOrDefaultAsync();

        var model = new OtpMail(
            string.IsNullOrWhiteSpace(fullName) ? "User" : fullName,
            otp,
            (int)Ttl.TotalMinutes);

        if (isResetPassword)
            await _emailService.SendResetPasswordAsync(targetEmail, "Monqiz - Password Reset Code", model);
        else
            await _emailService.SendOtpAsync(targetEmail, "Monqiz - Your Verification Code", model);
    }

    public async Task<bool> VerifyOtp(Guid userId, string otp, bool confirmEmail = false)
    {
        var cacheKey = Key(userId);
        bool isMatch;

        lock (_verifyLock)
        {
            if (!_cache.TryGetValue(cacheKey, out OtpRecord? record) || record is null)
                return false;

            if (DateTime.UtcNow > record.ExpiresAt || record.Attempts >= MaxAttempts)
            {
                _cache.Remove(cacheKey);
                return false;
            }

            record = record with { Attempts = record.Attempts + 1 };
            var remainingTtl = record.ExpiresAt - DateTime.UtcNow;
            if (remainingTtl > TimeSpan.Zero)
                _cache.Set(cacheKey, record, remainingTtl);

            var input = Encoding.UTF8.GetBytes(Hash(userId, otp));
            var saved = Encoding.UTF8.GetBytes(record.Hash);

            isMatch = CryptographicOperations.FixedTimeEquals(input, saved);
            if (isMatch)
                _cache.Remove(cacheKey);
        }
        if (!isMatch) return false;

        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return false;

        if (confirmEmail && (!user.EmailConfirmed || user.Status != Shared.Enums.UserStatus.Active))
        {
            user.EmailConfirmed = true;
            user.Status = Shared.Enums.UserStatus.Active;
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return false;
        }

        return true;
    }
}