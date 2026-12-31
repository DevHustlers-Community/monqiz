using Shared.Dtos.Hospital;

namespace Presentation.Controllers
{
    [Authorize]
    public class HospitalsController(
        IHospitalService _hospitalService,
        IValidator<HospitalFilter> _hospitalFilterValidator,
        IValidator<PendingHospitalFilter> _pendingHospitalFilterValidator,
        IValidator<HospitalCreateRequest> _hospitalCreateValidator,
        IValidator<HospitalUpdateRequest> _hospitalUpdateValidator) : ApiBaseController
    {
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<HospitalResponse>>> GetById(Guid id)
        => Ok(await _hospitalService.GetById(id));

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<HospitalResponse>>>> GetAll([FromQuery] HospitalFilter filter)
        {
            CheckValidator(_hospitalFilterValidator, filter);
            return Ok(await _hospitalService.GetAllAsync(filter));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<HospitalResponse>>> Create(HospitalCreateRequest hospital)
        {
            CheckValidator(_hospitalCreateValidator, hospital);
            return Ok(await _hospitalService.CreateAsync(hospital));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> Update(Guid id, HospitalUpdateRequest hospital)
        {
            CheckValidator(_hospitalUpdateValidator, hospital);
            return Ok(await _hospitalService.UpdateAsync(id, hospital));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
            => Ok(await _hospitalService.DeleteAsync(id));

        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<HospitalResponse>>>> GetPendingHospitals([FromQuery] PendingHospitalFilter filter)
        {
            CheckValidator(_pendingHospitalFilterValidator, filter);
            return Ok(await _hospitalService.GetPendingHospitalsAsync(filter));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}/approve")]
        public async Task<ActionResult<ApiResponse<bool>>> ApproveHospital(Guid id)
            => Ok(await _hospitalService.ApproveHospitalAdmin(id));

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}/rejected")]
        public async Task<ActionResult<ApiResponse<bool>>> RejectedHospital(Guid id)
          => Ok(await _hospitalService.RejectedHospitalAdmin(id));

        [HttpPost("createbyuser")]
        public async Task<ActionResult<ApiResponse<HospitalResponse>>> CreateByUser(HospitalCreateRequest hospital)
        {
            CheckValidator(_hospitalCreateValidator, hospital);
            return Ok(await _hospitalService.CreateByUserAsync(hospital));
        }
    }
}