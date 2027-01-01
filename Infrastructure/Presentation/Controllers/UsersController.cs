using Microsoft.AspNetCore.Http;
using Shared.Dtos.Donor;
using Shared.Dtos.User;

namespace Presentation.Controllers;

[Authorize]
public class UsersController(
    IUserService _userService,
    IValidator<UpdateDonorProfileRequest> _profileValidator,
    IValidator<UpdateDonationAddressesRequest> _addressesValidator,
    IValidator<UserFilter> _userFilterValidator,
    IValidator<UpdateUserStatusRequest> _statusValidator) : ApiBaseController
{
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetCurrentUserId();
        var result = await _userService.GetProfile(userId);
        return Ok(result);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(UpdateDonorProfileRequest request)
    {
        CheckValidator(_profileValidator, request);
        var userId = GetCurrentUserId();
        var result = await _userService.UpdateProfile(userId, request);
        return Ok(result);
    }

    [HttpPost("profile/picture")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadProfilePicture([FromForm] IFormFile file)
    {
        var userId = GetCurrentUserId();
        var result = await _userService.UploadProfileImage(userId, file);
        return Ok(result);
    }

    [HttpDelete("profile/picture")]
    public async Task<IActionResult> DeleteProfilePicture()
    {
        var userId = GetCurrentUserId();
        var result = await _userService.DeleteProfileImage(userId);
        return Ok(result);
    }

    [HttpGet("donation-addresses")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DonorAddressResponse>>>> GetDonationAddresses()
    {
        var userId = GetCurrentUserId();
        return Ok(await _userService.GetDonationAddresses(userId));
    }

    [HttpPut("donation-addresses")]
    public async Task<IActionResult> UpdateDonationAddresses(UpdateDonationAddressesRequest request)
    {
        CheckValidator(_addressesValidator, request);
        var userId = GetCurrentUserId();
        var result = await _userService.UpdateDonationAddresses(userId, request);
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagenatedResult<UserSummaryResponse>>>> GetAll([FromQuery] UserFilter filter)
    {
        CheckValidator(_userFilterValidator, filter);
        return Ok(await _userService.GetAllUsersAsync(filter));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateStatus(Guid id, UpdateUserStatusRequest request)
    {
        CheckValidator(_statusValidator, request);
        var adminId = GetCurrentUserId();
        return Ok(await _userService.UpdateUserStatusAsync(id, adminId, request.Status));
    }
}