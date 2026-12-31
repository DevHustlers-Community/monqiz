using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Dtos.Donor;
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

        public async Task<ApiResponse<DonorProfileDto>> GetProfile(Guid userId)
        {
            var user = await _userManager.Users
                .AsNoTracking()
                .Include(u => u.Addresses)
                .ThenInclude(da => da.Address)
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new NotFoundException("User not found.");

            var profile = new DonorProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                PictureUrl = user.PictureUrl,
                BirthDate = user.BirthDate,
                LastDonationDate = user.LastDonationDate,
                Gender = user.Gender,
                BloodType = user.BloodType,
                Status = user.Status,
                Addresses = user.Addresses.Select(da => new DonorAddressDto
                {
                    Id = da.Address.Id,
                    City = da.Address.City,
                    Governorate = da.Address.Governorate
                }).ToList()
            };

            return ApiResponse<DonorProfileDto>.Success(profile);
        }

        public async Task<ApiResponse<bool>> UpdateProfile(Guid userId, UpdateDonorProfileRequest request)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException("User not found.");

            if (user.Status == UserStatus.Suspended && request.Status != user.Status)
                throw new BadRequestException("A suspended account cannot change its status.");

            if (request.Status != user.Status && request.Status is UserStatus.Active or UserStatus.Suspended)
            {
                throw new BadRequestException(request.Status == UserStatus.Active
                    ? "Account activation must be completed through OTP verification."
                    : "Only an administrator can suspend an account.");
            }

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
            user.Status = request.Status;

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
    }
}