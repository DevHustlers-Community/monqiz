using Microsoft.AspNetCore.Http;
using Shared.Dtos.Donor;

namespace Presentation.Controllers;

[Authorize]
public class UsersController(
    IUserService _userService,
    IValidator<UpdateDonorProfileRequest> _profileValidator,
    IValidator<UpdateDonationAddressesRequest> _addressesValidator) : ApiBaseController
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

    [HttpPut("donation-addresses")]
    public async Task<IActionResult> UpdateDonationAddresses(UpdateDonationAddressesRequest request)
    {
        CheckValidator(_addressesValidator, request);
        var userId = GetCurrentUserId();
        var result = await _userService.UpdateDonationAddresses(userId, request);
        return Ok(result);
    }
}