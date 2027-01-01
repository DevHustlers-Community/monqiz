using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Dtos.Donor;
using Shared.Dtos.User;
using Shared.Enums;

namespace Services.Implementation
{
    public class UserService(
        UserManager<User> _userManager,
        IFileService _fileService,
        IUnitOfWork _unitOfWork) : IUserService
    {
        public async Task<ApiResponse<bool>> DeleteProfileImage(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException("User not found.");

            if (!string.IsNullOrWhiteSpace(user.PictureUrl))
            {
                var oldPictureUrl = user.PictureUrl;
                user.PictureUrl = null;
                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new BadRequestException($"Failed to delete profile image: {errors}");
                }

                _fileService.DeleteFile(oldPictureUrl);
            }

            return ApiResponse<bool>.Success(true, "Profile image removed successfully.");
        }

        public async Task<ApiResponse<DonorProfileResponse>> GetProfile(Guid userId)
        {
            var user = await _userManager.Users
                .AsNoTracking()
                .Include(u => u.Addresses)
                .ThenInclude(da => da.Address)
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new NotFoundException("User not found.");

            var profile = new DonorProfileResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.FullName,
                user.Email ?? string.Empty,
                user.PhoneNumber ?? string.Empty,
                user.PictureUrl,
                user.BirthDate,
                user.LastDonationDate,
                user.Gender,
                user.BloodType,
                user.Status,
                user.Addresses.Select(da => new DonorAddressResponse(
                    da.Address.Id,
                    da.Address.City,
                    da.Address.Governorate
                )).ToList()
            );

            return ApiResponse<DonorProfileResponse>.Success(profile);
        }

        public async Task<ApiResponse<bool>> UpdateProfile(Guid userId, UpdateDonorProfileRequest request)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException("User not found.");

            if (user.Status == UserStatus.Suspended)
                throw new BadRequestException("A suspended account cannot change its status.");

            if (user.Status == UserStatus.Inactive)
                throw new BadRequestException("Account activation must be completed through OTP verification.");

            var normalizedPhone = request.PhoneNumber.Trim();
            var phoneExists = await _userManager.Users
                .AsNoTracking()
                .AnyAsync(u => u.Id != userId && u.PhoneNumber == normalizedPhone);

            if (phoneExists)
                throw new ConflictException("Phone number is already registered.");

            user.FirstName = request.FirstName.Trim();
            user.LastName = request.LastName.Trim();
            user.PhoneNumber = normalizedPhone;
            user.BirthDate = request.BirthDate;
            user.LastDonationDate = request.LastDonationDate;
            user.Gender = request.Gender;
            user.BloodType = request.BloodType;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to update profile: {errors}");
            }

            return ApiResponse<bool>.Success(true, "Profile updated successfully.");
        }

        public async Task<ApiResponse<bool>> UpdateDonationAddresses(Guid userId, UpdateDonationAddressesRequest request)
        {
            var user = await _userManager.Users
                .Include(u => u.Addresses)
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new NotFoundException("User not found.");

            var distinctAddressIds = request.AddressIds.Distinct().ToList();
            var allAddresses = await _unitOfWork.GetGenericRepo<Address>().GetAllAsync(false);
            var existingCount = allAddresses.Count(a => distinctAddressIds.Contains(a.Id));

            if (existingCount != distinctAddressIds.Count)
                throw new BadRequestException("One or more address IDs are invalid.");

            user.Addresses.Clear();
            foreach (var addressId in distinctAddressIds)
            {
                user.Addresses.Add(new DonationAddress
                {
                    UserID = user.Id,
                    AddressId = addressId
                });
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to update donation addresses: {errors}");
            }

            return ApiResponse<bool>.Success(true, "Donation addresses updated successfully.");
        }

        public async Task<ApiResponse<IReadOnlyList<DonorAddressResponse>>> GetDonationAddresses(Guid userId)
        {
            var userExists = await _userManager.Users
                .AsNoTracking()
                .AnyAsync(u => u.Id == userId);

            if (!userExists)
                throw new NotFoundException("User not found.");

            var addresses = await _userManager.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .SelectMany(u => u.Addresses)
                .OrderBy(da => da.Address.Governorate)
                .ThenBy(da => da.Address.City)
                .Select(da => new DonorAddressResponse(
                    da.Address.Id,
                    da.Address.City,
                    da.Address.Governorate))
                .ToListAsync();

            return ApiResponse<IReadOnlyList<DonorAddressResponse>>.Success(
                addresses, "Donation addresses retrieved successfully.");
        }

        public async Task<ApiResponse<string>> UploadProfileImage(Guid userId, IFormFile file)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException("User not found.");

            var relativePath = await _fileService.UploadImageAsync(file, "profile-pictures");
            var oldPictureUrl = user.PictureUrl;

            user.PictureUrl = relativePath;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                _fileService.DeleteFile(relativePath);
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to update profile image: {errors}");
            }

            if (!string.IsNullOrWhiteSpace(oldPictureUrl))
                _fileService.DeleteFile(oldPictureUrl);

            return ApiResponse<string>.Success(relativePath, "Profile image updated successfully.");
        }

        public async Task<ApiResponse<PagenatedResult<UserSummaryResponse>>> GetAllUsersAsync(UserFilter filter)
        {
            var query = _userManager.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(u =>
                    u.FirstName.Contains(search) ||
                    u.LastName.Contains(search) ||
                    (u.Email != null && u.Email.Contains(search)) ||
                    (u.PhoneNumber != null && u.PhoneNumber.Contains(search)));
            }

            if (filter.Status.HasValue)
                query = query.Where(u => u.Status == filter.Status.Value);

            if (filter.BloodType.HasValue)
                query = query.Where(u => u.BloodType == filter.BloodType.Value);

            var totalCount = await query.CountAsync();

            var users = await query
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .ThenBy(u => u.Id)
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(u => new UserSummaryResponse(
                    u.Id,
                    (u.FirstName + " " + u.LastName).Trim(),
                    u.Email ?? string.Empty,
                    u.PhoneNumber ?? string.Empty,
                    u.BloodType,
                    u.Gender,
                    u.Status,
                    u.PictureUrl,
                    u.LastDonationDate))
                .ToArrayAsync();

            var pagination = new PagenatedResult<UserSummaryResponse>(filter.PageIndex, filter.PageSize, totalCount, users);
            return ApiResponse<PagenatedResult<UserSummaryResponse>>.Success(pagination, "Users retrieved successfully.");
        }

        public async Task<ApiResponse<bool>> UpdateUserStatusAsync(Guid userId, Guid currentAdminId, UserStatus status)
        {
            if (userId == currentAdminId)
                throw new ForbiddenException("You cannot change your own status.");

            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException("User not found.");

            if (user.Status == status)
                throw new BadRequestException($"User is already {status}.");

            user.Status = status;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to update user status: {errors}");
            }

            return ApiResponse<bool>.Success(true, $"User status updated to {status}.");
        }
    }
}