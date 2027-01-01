using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Shared.Setting;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Persistence.Data
{
    public class DataSeeding(MonqizDbContext _dbContext, RoleManager<IdentityRole<Guid>> _roleManager,
        UserManager<User> _userManager, IOptions<Admin> _optionsAdmin) : IDataSeeding
    {
        private readonly List<string> roles = ["User", "Admin"];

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
            await SeedRolesAsync();
            await UserSeeding();
            await SeedingAdmin();
            await SeedAsync<Address>("Addresses.json");
            await SeedAsync<Hospital>("Hospitals.json");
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
            if (await _userManager.Users.AnyAsync()) return;
            var items = await ReadAsync<User>("Users.json");
            if (items.Count == 0) return;

            var lastUser = items[^1];
            foreach (var user in items)
            {
                user.Email = user.Email?.Trim();
                user.UserName = user.Email;
                user.EmailConfirmed = user.Status == UserStatus.Active;
                user.PhoneNumberConfirmed = true;
                // TODO: Remove Seeding Users
                var result = await _userManager.CreateAsync(user, "P@ssw0rd");
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        $"Seeding {user.Email} failed: {string.Join("; ", result.Errors.Select(e => e.Description))}");

                var role = user == lastUser ? "Admin" : "User";
                await _userManager.AddToRoleAsync(user, role);
            }
        }

        private async Task SeedRolesAsync()
        {
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    var result = await _roleManager.CreateAsync(new(role));
                    if (!result.Succeeded)
                        throw new InvalidOperationException($"Failed to create role '{role}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }

        private async Task SeedingAdmin()
        {
            var admin = _optionsAdmin.Value;
            if (string.IsNullOrWhiteSpace(admin.Email) || string.IsNullOrWhiteSpace(admin.Password))
                return;

            var existing = await _userManager.FindByEmailAsync(admin.Email);
            if (existing is not null)
                return;

            User user = new()
            {
                Id = Guid.CreateVersion7(),
                BirthDate = new DateOnly(2005, 2, 1),
                Email = admin.Email,
                EmailConfirmed = true,
                Status = UserStatus.Active,
                BloodType = BloodType.Unknown,
                FirstName = admin.FirstName,
                LastName = admin.LastName,
                PhoneNumber = admin.PhoneNumber,
                UserName = admin.Email
            };

            var createResult = await _userManager.CreateAsync(user, admin.Password);
            if (!createResult.Succeeded)
                throw new InvalidOperationException($"Failed to seed admin: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");

            var addRoleResult = await _userManager.AddToRoleAsync(user, "Admin");
            if (!addRoleResult.Succeeded)
                throw new InvalidOperationException($"Failed to assign Admin role: {string.Join(", ", addRoleResult.Errors.Select(e => e.Description))}");
        }
    }
}