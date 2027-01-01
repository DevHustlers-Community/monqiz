using Shared.Dtos.Auth;

namespace Presentation.Controllers;

public class AuthController(
    IAuthService _authService,
    IValidator<RegisterRequest> _registerValidator,
    IValidator<VerifyOtpRequest> _verifyOtpValidator,
    IValidator<ResendOtpRequest> _resendOtpValidator,
    IValidator<LoginRequest> _loginValidator,
    IValidator<RefreshTokenRequest> _refreshTokenValidator,
    IValidator<ForgetPasswordRequest> _forgotPasswordValidator,
    IValidator<ResetPasswordRequest> _resetPasswordValidator) : ApiBaseController
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        CheckValidator(_registerValidator, request);
        var result = await _authService.Register(request);
        return Ok(result);
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(VerifyOtpRequest request)
    {
        CheckValidator(_verifyOtpValidator, request);
        var result = await _authService.VerfiedAccount(request);
        return Ok(result);
    }

    [HttpPost("resend-otp")]
    public async Task<IActionResult> ResendOtp(ResendOtpRequest request)
    {
        CheckValidator(_resendOtpValidator, request);
        var result = await _authService.ResendOtp(request);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        CheckValidator(_loginValidator, request);
        var result = await _authService.Login(request);
        return Ok(result);
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(RefreshTokenRequest request)
    {
        CheckValidator(_refreshTokenValidator, request);
        var result = await _authService.LoginWithRefreshToken(request);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshTokenRequest request)
    {
        CheckValidator(_refreshTokenValidator, request);
        var result = await _authService.Logout(request);
        return Ok(result);
    }

    [HttpPost("forget-password")]
    public async Task<IActionResult> ForgotPassword(ForgetPasswordRequest request)
    {
        CheckValidator(_forgotPasswordValidator, request);
        var result = await _authService.ForgetPassword(request);
        return Ok(result);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        CheckValidator(_resetPasswordValidator, request);
        var result = await _authService.ResetPassword(request);
        return Ok(result);
    }
}