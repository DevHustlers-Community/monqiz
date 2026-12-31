using Shared.Dtos.Auth;
using Shared.Dtos.Result;

namespace ServicesAbstraction.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<LoginResponse>> Login(LoginRequest request);

        Task<ApiResponse<bool>> Logout(RefreshTokenRequest request);

        Task<ApiResponse<bool>> Register(RegisterRequest request);

        Task<ApiResponse<bool>> ForgetPassword(ForgetPasswordRequest request);

        Task<ApiResponse<bool>> ResetPassword(ResetPasswordRequest request);

        Task<ApiResponse<bool>> VerfiedAccount(VerifyOtpRequest request);

        Task<ApiResponse<bool>> ResendOtp(ResendOtpRequest request);

        Task<ApiResponse<LoginResponse>> LoginWithRefreshToken(RefreshTokenRequest request);
    }
}