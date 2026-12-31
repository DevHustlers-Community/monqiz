using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared.Dtos.Auth;
using Shared.Enums;
using Shared.Setting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Services.Implementation
{
    public class AuthService(UserManager<User> _userManager, IOptions<JWT> jwt,
         IRefreshTokenRepo _refreshTokenRepo, SignInManager<User> _signInManager,
         IOtpService _otpService) : IAuthService
    {
        public async Task<ApiResponse<LoginResponse>> Login(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email) ??
                throw new BadRequestException("Email or Password is incorrect.");

            var flag = await _signInManager.CheckPasswordSignInAsync(user, request.Password, true);

            if (flag.IsLockedOut) throw new BadRequestException("Account is locked. Please try again later.");
            if (!flag.Succeeded) throw new BadRequestException("Email or Password is incorrect.");

            if (!user.EmailConfirmed || user.Status != UserStatus.Active)
                throw new UnauthenticationException("Account isn't Verified");

            var Token = await CreateTokenAsync(user);
            string RefreshToken = CreateRefreshToken();
            await _refreshTokenRepo.AddRefreshToken(RefreshToken, user.Id);

            return ApiResponse<LoginResponse>.Success(new LoginResponse(Token, RefreshToken), "");
        }

        public async Task<ApiResponse<bool>> Register(RegisterRequest request)
        {
            var normalizedPhone = request.PhoneNumber.Trim();
            var phoneExists = await _userManager.Users.AsNoTracking()
                .AnyAsync(u => u.PhoneNumber == normalizedPhone);

            if (phoneExists)
                throw new ConflictException("Phone number is already registered.");

            User user = UserMappers.ToEntity(request);
            user.FirstName = request.FirstName.Trim();
            user.LastName = request.LastName.Trim();
            user.Email = request.Email.Trim();
            user.UserName = request.Email.Trim();
            user.PhoneNumber = normalizedPhone;
            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to register {user.FullName} : {errors}");
            }
            await _userManager.AddToRoleAsync(user, "User");

            await _otpService.SendOtp(user.Id, user.Email!, false);
            return ApiResponse<bool>.Success(true, "Sent your otp.");
        }

        private async Task<string> CreateTokenAsync(User user)
        {
            var JwtOptions = jwt.Value;
            var Claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.UserName??""),
                new Claim(ClaimTypes.Email,user.Email??""),
                new Claim("BloodType", user.BloodType.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
            };

            var roles = await _userManager.GetRolesAsync(user);
            Claims.AddRange(roles.Select(e => new Claim(ClaimTypes.Role, e)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtOptions.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
               issuer: JwtOptions.Issuer,
               audience: JwtOptions.Audience,
               claims: Claims,
               notBefore: DateTime.UtcNow,
               expires: DateTime.UtcNow.AddMinutes(JwtOptions.ExpirationInMinutes),
               signingCredentials: credentials
               );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string CreateRefreshToken()
            => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

        public async Task<ApiResponse<LoginResponse>> LoginWithRefreshToken(RefreshTokenRequest request)
        {
            var storedRefreshToken = await _refreshTokenRepo.GetByTokenAsync(request.RefreshToken);
            if (storedRefreshToken is null || storedRefreshToken.ExpiresOnUtc < DateTime.UtcNow)
                throw new ForbiddenException("This Refresh Token is invalid.");

            var user = await _userManager.FindByIdAsync(storedRefreshToken.UserId.ToString()) ??
                throw new NotFoundException("Not Found This Account user.");

            if (!user.EmailConfirmed || user.Status != UserStatus.Active)
                throw new UnauthenticationException("Account isn't Verified");

            var Token = await CreateTokenAsync(user);
            string RefreshToken = CreateRefreshToken();
            await _refreshTokenRepo.AddRefreshToken(RefreshToken, user.Id);

            return ApiResponse<LoginResponse>.Success(new LoginResponse(Token, RefreshToken), "");
        }

        public async Task<ApiResponse<bool>> Logout(RefreshTokenRequest request)
        {
            var storedRefreshToken = await _refreshTokenRepo.GetByTokenAsync(request.RefreshToken);
            if (storedRefreshToken is null || storedRefreshToken.ExpiresOnUtc < DateTime.UtcNow)
                return ApiResponse<bool>.Failure("This Refresh Token is invalid.");
            await _refreshTokenRepo.DeleteByUserIdAsync(storedRefreshToken.UserId);
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<bool>> ForgetPassword(ForgetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email) ??
                throw new NotFoundException("Not Found Account with this email.");

            await _otpService.SendOtp(user.Id, user.Email!, true);

            return ApiResponse<bool>.Success(true, "Sent OTP.");
        }

        public async Task<ApiResponse<bool>> ResendOtp(ResendOtpRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email) ??
                throw new NotFoundException("Not Found Account with this email.");

            if (user.EmailConfirmed)
                throw new BadRequestException("Account is already verified.");

            await _otpService.SendOtp(user.Id, user.Email!, false);

            return ApiResponse<bool>.Success(true, "Sent your otp.");
        }

        public async Task<ApiResponse<bool>> ResetPassword(ResetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email) ??
               throw new NotFoundException("Not Found Account with this email.");

            bool flag = await _otpService.VerifyOtp(user.Id, request.OtpCode, false);
            if (!flag)
                throw new BadRequestException("OTP is incorrect please try again.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(',', result.Errors.Select(e => e.Description));
                throw new BadRequestException(errors);
            }

            return ApiResponse<bool>.Success(true, "Password changed successfully.");
        }

        public async Task<ApiResponse<bool>> VerfiedAccount(VerifyOtpRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Recipient) ??
                throw new NotFoundException("Not Found Account with this email.");

            bool flag = await _otpService.VerifyOtp(user.Id, request.Otp, true);
            if (!flag)
                throw new BadRequestException("OTP is incorrect please try again.");
            return ApiResponse<bool>.Success(true, "Account is Verfied now.");
        }
    }
}