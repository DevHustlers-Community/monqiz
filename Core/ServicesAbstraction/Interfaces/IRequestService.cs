using Shared.Dtos.Request;
using Shared.Dtos.Result;
using Shared.Enums;

namespace ServicesAbstraction.Interfaces
{
    public interface IRequestService
    {
        Task<ApiResponse<RequestDetailsResponse>> CreateRequestAsync(RequestCreateRequest request, Guid userId);

        Task<ApiResponse<RequestDetailsResponse>> CreateRequestByUserAsync(RequestCreateByUserRequest request, Guid userId);

        Task<ApiResponse<bool>> DeleteRequestAsync(Guid id, Guid userId);

        Task<ApiResponse<bool>> UpdateRequestAsync(Guid id, Guid userId, RequestUpdateRequest request);

        Task<ApiResponse<PagenatedResult<RequestDetailsResponse>>> GetAllAsync(RequestFilter filter);

        Task<ApiResponse<PagenatedResult<RequestDetailsResponse>>> GetPendingRequestsAsync(RequestPaginationFilter filter);

        Task<ApiResponse<RequestDetailsResponse>> GetByIdAsync(Guid id);

        Task<ApiResponse<PagenatedResult<RequestDetailsResponse>>> GetMyDonationsAsync(Guid userId, RequestPaginationFilter filter);

        Task<ApiResponse<PagenatedResult<RequestDetailsResponse>>> GetMyRequestAsync(Guid userId, RequestPaginationFilter filter);

        Task<ApiResponse<bool>> AcceptRequest(Guid requestId, Guid userId);

        Task<ApiResponse<bool>> CancelAcceptanceAsync(Guid requestId, Guid userId);

        Task<ApiResponse<bool>> UpdateStatus(Guid requestId, Guid userId, RequestStatus status, bool isAdmin = false);

        Task<ApiResponse<IEnumerable<RequestAcceptanceResponse>>> GetRequestAcceptancesAsync(Guid requestId, Guid userId, bool isAdmin);

        Task<ApiResponse<bool>> UpdateAcceptanceStatusAsync(Guid requestId, Guid donorId, Guid currentUserId, bool isAdmin, DonationStatus status);
    }
}