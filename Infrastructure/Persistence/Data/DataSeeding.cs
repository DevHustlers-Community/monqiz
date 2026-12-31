using Microsoft.AspNetCore.Identity;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Persistence.Data
{
    public class DataSeeding(MonqizDbContext _dbContext, RoleManager<IdentityRole<Guid>> roleManager,
        UserManager<User> userManager) : IDataSeeding
    {
        private static readonly string SeedFolder =
            Path.Combine(AppContext.BaseDirectory, "Data", "DataSeedFiles");

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public async Task DataSeed()
        {
            if ((await _dbContext.Database.GetPendingMigrationsAsync()).Any())
                await _dbContext.Database.MigrateAsync();

            await SeedAsync<Address>("Addresses.json");
            await SeedAsync<Hospital>("Hospitals.json");
            await UserSeeding();
            await SeedAsync<DonationAddress>("DonationAddresses.json");
            await SeedAsync<Request>("Requests.json");
            await SeedAsync<RequestAcceptance>("RequestAcceptances.json");
        }

        private async Task SeedAsync<TEntity>(string path) where TEntity : class
        {
            if (await _dbContext.Set<TEntity>().AnyAsync()) return;
            var items = await ReadAsync<TEntity>(path);
            if (items.Count > 0)
            {
                await _dbContext.AddRangeAsync(items);
                await _dbContext.SaveChangesAsync();
            }
        }

        private static async Task<List<TEntity>> ReadAsync<TEntity>(string fileName)
        {
            var path = Path.Combine(SeedFolder, fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Seed file not found: {path}", path);

            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<List<TEntity>>(stream, JsonOptions) ?? [];
        }

        private async Task UserSeeding()
        {
            await SeedRolesAsync();

            if (await userManager.Users.AnyAsync()) return;
            var items = await ReadAsync<User>("Users.json");
            if (items.Count == 0) return;

            var lastUser = items[^1];
            foreach (var user in items)
            {
                user.Email = user.Email?.Trim();
                user.UserName = user.Email;
                user.EmailConfirmed = user.Status == UserStatus.Active;
                user.PhoneNumberConfirmed = true;
                // TODO: Replace with new passwords before the repo goes public.
                var result = await userManager.CreateAsync(user, "P@ssw0rd");
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        $"Seeding {user.Email} failed: {string.Join("; ", result.Errors.Select(e => e.Description))}");

                var role = user == lastUser ? "Admin" : "User";
                await userManager.AddToRoleAsync(user, role);
            }
        }

        private async Task SeedRolesAsync()
        {
            foreach (var role in new[] { "Admin", "User" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }
    }
}