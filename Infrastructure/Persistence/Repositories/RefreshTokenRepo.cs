using System.Security.Cryptography;
using System.Text;

namespace Persistence.Repositories
{
    public class RefreshTokenRepo(MonqizDbContext _dbContext) : IRefreshTokenRepo
    {
        private static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);

        private static string Hash(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        public async Task AddRefreshToken(string refreshToken, Guid userId)
        {
            var hash = Hash(refreshToken);
            var expires = DateTime.UtcNow.Add(Lifetime);
            var existing = await _dbContext.RefreshTokens.FirstOrDefaultAsync(e => e.UserId == userId);

            if (existing is null)
            {
                var newRefreshToken = new RefreshToken
                {
                    ExpiresOnUtc = expires,
                    Token = hash,
                    UserId = userId
                };
                await _dbContext.AddAsync(newRefreshToken);
            }
            else
            {
                existing.Token = hash;
                existing.ExpiresOnUtc = expires;
            }
            await _dbContext.SaveChangesAsync();
        }

        public Task DeleteByUserIdAsync(Guid userId)
            => _dbContext.RefreshTokens.Where(e => e.UserId == userId).ExecuteDeleteAsync();

        public Task DeleteExpiredAsync()
            => _dbContext.RefreshTokens.Where(e => e.ExpiresOnUtc < DateTime.UtcNow).ExecuteDeleteAsync();

        public async Task<RefreshToken?> GetByTokenAsync(string refreshToken)
        {
            var hash = Hash(refreshToken);
            return await _dbContext.RefreshTokens.FirstOrDefaultAsync(e => e.Token == hash);
        }
    }
}