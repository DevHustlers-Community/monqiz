using Shared.Dtos.Request;

namespace Presentation.Controllers
{
    public class RequestsController(
        IRequestService _requestService,
        IValidator<RequestFilter> _requestFilterValidator,
        IValidator<RequestPaginationFilter> _requestPaginationFilterValidator,
        IValidator<RequestCreateRequest> _requestCreateValidator,
        IValidator<RequestCreateByUserRequest> _requestCreateByUserValidator,
        IValidator<RequestUpdateRequest> _requestUpdateValidator) : ApiBaseController
    {
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<RequestDetailsResponse>>> Create(RequestCreateRequest request)
        {
            CheckValidator(_requestCreateValidator, request);
            var userId = GetCurrentUserId();
            return Ok(await _requestService.CreateRequestAsync(request, userId));
        }

        [Authorize]
        [HttpPost("create_by_user")]
        public async Task<ActionResult<ApiResponse<RequestDetailsResponse>>> CreateByUser(RequestCreateByUserRequest request)
        {
            CheckValidator(_requestCreateByUserValidator, request);
            var userId = GetCurrentUserId();
            return Ok(await _requestService.CreateRequestByUserAsync(request, userId));
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<RequestDetailsResponse>>>> GetAll([FromQuery] RequestFilter filter)
        {
            CheckValidator(_requestFilterValidator, filter);
            return Ok(await _requestService.GetAllAsync(filter));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<RequestDetailsResponse>>>> GetPending([FromQuery] RequestPaginationFilter filter)
        {
            CheckValidator(_requestPaginationFilterValidator, filter);
            return Ok(await _requestService.GetPendingRequestsAsync(filter));
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<RequestDetailsResponse>>> GetById(Guid id)
            => Ok(await _requestService.GetByIdAsync(id));

        [Authorize]
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> Update(Guid id, RequestUpdateRequest request)
        {
            CheckValidator(_requestUpdateValidator, request);
            var userId = GetCurrentUserId();
            return Ok(await _requestService.UpdateRequestAsync(id, userId, request));
        }

        [Authorize]
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
        {
            var userId = GetCurrentUserId();
            return Ok(await _requestService.DeleteRequestAsync(id, userId));
        }

        [Authorize]
        [HttpGet("created")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<RequestDetailsResponse>>>> GetallMyRequests([FromQuery] RequestPaginationFilter filter)
        {
            CheckValidator(_requestPaginationFilterValidator, filter);
            var userId = GetCurrentUserId();
            return Ok(await _requestService.GetMyRequestAsync(userId, filter));
        }

        [Authorize]
        [HttpPost("{id:guid}/accept")]
        public async Task<ActionResult<ApiResponse<bool>>> AcceptRequest(Guid id)
        {
            var userId = GetCurrentUserId();
            return Ok(await _requestService.AcceptRequest(id, userId));
        }

        [Authorize]
        [HttpDelete("{id:guid}/accept")]
        public async Task<ActionResult<ApiResponse<bool>>> CancelAcceptRequest(Guid id)
        {
            var userId = GetCurrentUserId();
            return Ok(await _requestService.CancelAcceptanceAsync(id, userId));
        }

        [Authorize]
        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateStatus(Guid id, RequestStatus status)
        {
            var userId = GetCurrentUserId();
            return Ok(await _requestService.UpdateStatus(id, userId, status, User.IsInRole("Admin")));
        }

        [Authorize]
        [HttpGet("my-donations")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<RequestDetailsResponse>>>> MyDonations([FromQuery] RequestPaginationFilter filter)
        {
            CheckValidator(_requestPaginationFilterValidator, filter);
            var userId = GetCurrentUserId();
            return Ok(await _requestService.GetMyDonationsAsync(userId, filter));
        }

        [Authorize]
        [HttpGet("{id:guid}/acceptances")]
        public async Task<ActionResult<ApiResponse<IEnumerable<RequestAcceptanceResponse>>>>
            GetRequestAcceptances(Guid id)
        {
            var userId = GetCurrentUserId();
            bool isAdmin = User.IsInRole("Admin");

            var result = await _requestService.GetRequestAcceptancesAsync(id, userId, isAdmin);
            return Ok(result);
        }

        [Authorize]
        [HttpPatch("{requestId:guid}/acceptances/{donorId:guid}/status")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateAcceptanceStatus(Guid requestId, Guid donorId,
            UpdateAcceptanceStatusRequest dto)
        {
            var userId = GetCurrentUserId();
            bool isAdmin = User.IsInRole("Admin");

            var result = await _requestService.UpdateAcceptanceStatusAsync(
                requestId, donorId, userId, isAdmin, dto.Status);
            return Ok(result);
        }
    }
}