using Microsoft.AspNetCore.Http;
using Shared.Dtos.Donor;
using Shared.Dtos.Result;
using Shared.Dtos.User;
using Shared.Enums;

namespace ServicesAbstraction.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<string>> UploadProfileImage(Guid userId, IFormFile file);

        Task<ApiResponse<bool>> DeleteProfileImage(Guid userId);

        Task<ApiResponse<DonorProfileResponse>> GetProfile(Guid userId);

        Task<ApiResponse<bool>> UpdateProfile(Guid userId, UpdateDonorProfileRequest request);

        Task<ApiResponse<bool>> UpdateDonationAddresses(Guid userId, UpdateDonationAddressesRequest request);

        Task<ApiResponse<IReadOnlyList<DonorAddressResponse>>> GetDonationAddresses(Guid userId);

        Task<ApiResponse<PagenatedResult<UserSummaryResponse>>> GetAllUsersAsync(UserFilter filter);

        Task<ApiResponse<bool>> UpdateUserStatusAsync(Guid userId, Guid currentAdminId, UserStatus status);
    }
}