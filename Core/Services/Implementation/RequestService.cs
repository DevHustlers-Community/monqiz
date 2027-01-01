using Hangfire;
using Shared.Dtos.Request;
using Shared.Enums;

namespace Services.Implementation
{
    public class RequestService(IUnitOfWork _unitOfWork, INotificationService _notification,
        IDonorMatchingService _donorService, IHospitalService _hospitalService,
        IBackgroundJobClient _backgroundJobClient) : IRequestService
    {
        public async Task<ApiResponse<RequestDetailsResponse>> CreateRequestAsync(RequestCreateRequest request, Guid userId)
        {
            var specification = new AvailableHospitalSpecification(request.HospitalId);
            var hospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(specification) ??
                throw new NotFoundException($"Not Found hospital with this id.");

            var user = await _unitOfWork.GetGenericRepo<User>().GetByIdAsync(userId) ??
                throw new NotFoundException("Not found user with this id");

            if (user.Status != UserStatus.Active)
                throw new ForbiddenException("This user is not active");

            ExisitRequestWithHospitalAndUserAndBloodType specificationExisting = new(request.HospitalId, userId, request.BloodType);
            var existingCount = await _unitOfWork.GetGenericRepo<Request>().GetCountAsync(specificationExisting);

            if (existingCount > 0)
                throw new ConflictException("You have already created a request for the same hospital and blood type.");

            Request originRequest = RequestMapper.ToRequest(request);
            originRequest.CreatorUserId = userId;
            originRequest.HospitalId = hospital.Id;
            originRequest.Hospital = hospital;
            originRequest.Status = RequestStatus.Approved;

            await _unitOfWork.GetGenericRepo<Request>().AddAsync(originRequest);
            await _unitOfWork.SaveChanagesAsync();

            _backgroundJobClient.Enqueue<INotificationService>(x =>
            x.CreateNotificationToBloodDonationRequest(originRequest.Id));

            var result = RequestMapper.ToRequestDto(originRequest);
            return ApiResponse<RequestDetailsResponse>.Success(result, "The request has been successfull created.");
        }

        public async Task<ApiResponse<RequestDetailsResponse>> CreateRequestByUserAsync(RequestCreateByUserRequest request, Guid userId)
        {
            var hospitalId = await _hospitalService.CreateByUserAsync(request.Hospital, userId);

            ExisitRequestWithHospitalAndUserAndBloodType specificationExisting = new(hospitalId, userId, request.BloodType);
            var existingCount = await _unitOfWork.GetGenericRepo<Request>().GetCountAsync(specificationExisting);

            if (existingCount > 0)
                throw new ConflictException("You have already created a request for the same hospital and blood type.");

            var originRequest = new Request
            {
                BloodType = request.BloodType,
                UnitsNeeded = request.UnitsNeeded,
                RequiredDate = request.RequiredDate,
                Details = request.Details,
                HospitalId = hospitalId,
                CreatorUserId = userId,
                Status = RequestStatus.Pending
            };

            await _unitOfWork.GetGenericRepo<Request>().AddAsync(originRequest);
            await _unitOfWork.SaveChanagesAsync();

            var specification = new RequestSpecification(originRequest.Id);
            var savedRequest = await _unitOfWork.GetGenericRepo<Request>().GetByIdAsync(specification, withTracking: false)
                ?? originRequest;

            var result = RequestMapper.ToRequestDto(savedRequest);
            return ApiResponse<RequestDetailsResponse>.Success(result, "The request has been successfully created.");
        }

        public async Task<ApiResponse<bool>> DeleteRequestAsync(Guid id, Guid userId)
        {
            var specification = new RequestSpecification(id, true);
            var request = await _unitOfWork.GetGenericRepo<Request>().GetByIdAsync(specification) ??
                throw new NotFoundException("Not found request with this Id.");

            if (request.CreatorUserId != userId)
                throw new ForbiddenException("Not found this request in your requests.");
            if (request.Status == RequestStatus.Pending)
            {
                _unitOfWork.GetGenericRepo<Request>().Delete(request);
                await _unitOfWork.SaveChanagesAsync();
                return ApiResponse<bool>.Success(true, "The request has been successfull deleted.");
            }
            else if (request.Status == RequestStatus.Approved)
            {
                if (request.RequestAcceptances.Any())
                {
                    request.Status = RequestStatus.Cancelled;
                    await _unitOfWork.SaveChanagesAsync();
                    return ApiResponse<bool>.Success(true,
                   "The request has been successfull Cancelled not deleted because you have Acceptance.");
                }
                else
                {
                    _unitOfWork.GetGenericRepo<Request>().Delete(request);
                    await _unitOfWork.SaveChanagesAsync();
                    return ApiResponse<bool>.Success(true, "The request has been successfull deleted.");
                }
            }
            else
                throw new ConflictException("Can not delete this Request.");
        }

        public async Task<ApiResponse<PagenatedResult<RequestDetailsResponse>>> GetAllAsync(RequestFilter filter)
        {
            var specification = new RequestSpecification(filter.BloodType, filter.PageIndex, filter.PageSize);
            var requests = await _unitOfWork.GetGenericRepo<Request>().GetAllAsync(specification);
            var result = requests.Select(RequestMapper.ToRequestDto).ToArray();

            var totalSpecification = new RequestSpecification(filter.BloodType);
            var totalCount = await _unitOfWork.GetGenericRepo<Request>().GetCountAsync(totalSpecification);

            var pagenation = new PagenatedResult<RequestDetailsResponse>(filter.PageIndex, result.Length, totalCount, result);
            return ApiResponse<PagenatedResult<RequestDetailsResponse>>.Success(pagenation,
                "Requests have been successfully retrieved.");
        }

        public async Task<ApiResponse<PagenatedResult<RequestDetailsResponse>>> GetPendingRequestsAsync(RequestPaginationFilter filter)
        {
            var specification = new PendingRequestsSpecification(filter.PageIndex, filter.PageSize);
            var requests = await _unitOfWork.GetGenericRepo<Request>().GetAllAsync(specification);
            var result = requests.Select(RequestMapper.ToRequestDto).ToArray();

            var totalSpecification = new PendingRequestsSpecification();
            var totalCount = await _unitOfWork.GetGenericRepo<Request>().GetCountAsync(totalSpecification);

            var pagination = new PagenatedResult<RequestDetailsResponse>(filter.PageIndex, filter.PageSize, totalCount, result);
            return ApiResponse<PagenatedResult<RequestDetailsResponse>>.Success(pagination,
                "Pending requests have been successfully retrieved.");
        }

        public async Task<ApiResponse<RequestDetailsResponse>> GetByIdAsync(Guid id)
        {
            var specification = new RequestSpecification(id);
            var request = await _unitOfWork.GetGenericRepo<Request>().GetByIdAsync(specification, withTracking: false) ??
                throw new NotFoundException("Not Found Request with this Id.");

            var result = RequestMapper.ToRequestDto(request);
            return ApiResponse<RequestDetailsResponse>.Success(result, "The request has been successfull retrieved.");
        }

        public async Task<ApiResponse<PagenatedResult<RequestDetailsResponse>>> GetMyDonationsAsync(Guid userId, RequestPaginationFilter filter)
        {
            var specification = new RequestWithAcceptedRequestSpecification(userId, filter.PageIndex, filter.PageSize);
            var requestacceptance = await _unitOfWork.GetGenericRepo<RequestAcceptance>().GetAllAsync(specification);
            var result = requestacceptance.Select(e => RequestMapper.ToRequestDto(e.Request)).ToArray();

            var totalSpecification = new RequestWithAcceptedRequestSpecification(userId);
            var totalCount = await _unitOfWork.GetGenericRepo<RequestAcceptance>().GetCountAsync(totalSpecification);

            var pagenation = new PagenatedResult<RequestDetailsResponse>(filter.PageIndex, result.Length, totalCount, result);
            return ApiResponse<PagenatedResult<RequestDetailsResponse>>.Success(pagenation,
                "Your donations have been successfully retrieved.");
        }

        public async Task<ApiResponse<PagenatedResult<RequestDetailsResponse>>> GetMyRequestAsync(Guid userId, RequestPaginationFilter filter)
        {
            var specification = new RequestsByCreatorSpecification(userId, filter.PageIndex, filter.PageSize);
            var requests = await _unitOfWork.GetGenericRepo<Request>().GetAllAsync(specification);
            var result = requests.Select(RequestMapper.ToRequestDto).ToArray();

            var totalSpecification = new RequestsByCreatorSpecification(userId);
            var totalCount = await _unitOfWork.GetGenericRepo<Request>().GetCountAsync(totalSpecification);

            var pagenation = new PagenatedResult<RequestDetailsResponse>(filter.PageIndex, result.Length, totalCount, result);

            return ApiResponse<PagenatedResult<RequestDetailsResponse>>.Success(pagenation,
                "Your requests have been successfully retrieved.");
        }

        public async Task<ApiResponse<bool>> UpdateRequestAsync(Guid id, Guid userId, RequestUpdateRequest request)
        {
            var originRequest = await _unitOfWork.GetGenericRepo<Request>().GetByIdAsync(id) ??
                throw new NotFoundException("Not Found Requst with this id.");

            if (originRequest.CreatorUserId != userId)
                throw new ForbiddenException("This request is not yours.");
            if (originRequest.Status is not (RequestStatus.Pending or RequestStatus.Approved))
                throw new ConflictException("Only pending or approved requests can be updated.");

            originRequest.BloodType = request.BloodType;
            originRequest.Details = request.Details;
            originRequest.UnitsNeeded = request.UnitsNeeded;
            originRequest.RequiredDate = request.RequiredDate;

            await _unitOfWork.SaveChanagesAsync();
            return ApiResponse<bool>.Success(true, "The request has been successfull updated.");
        }

        public async Task<ApiResponse<bool>> AcceptRequest(Guid requestId, Guid userId)
        {
            var user = await _unitOfWork.GetGenericRepo<User>().GetByIdAsync(userId) ??
                throw new NotFoundException($"Not Found user with this id.");

            if (user.Status != UserStatus.Active)
                throw new ForbiddenException("This user is not active");

            var request = await _unitOfWork.GetGenericRepo<Request>().GetByIdAsync(requestId) ??
                throw new NotFoundException($"Not Found request with this id.");

            if (request.CreatorUserId == userId)
                throw new ForbiddenException("You cannot accept your own request.");

            if (request.Status != RequestStatus.Approved)
                throw new ConflictException("This request is not open for donations.");

            if (request.UnitsNeeded <= 0)
                throw new ConflictException("All required units have already been donated.");

            if (request.RequiredDate.HasValue && request.RequiredDate.Value < DateTime.UtcNow)
                throw new ConflictException("This request has expired.");

            var specification = new RequestAcceptanceByIdSpecification(requestId, userId);
            var existingAcceptance = await _unitOfWork.GetGenericRepo<RequestAcceptance>()
                .GetByIdAsync(specification, withTracking: false);
            if (existingAcceptance is not null)
                throw new ConflictException("You have already accepted this request.");

            if (!_donorService.CanDonorAsync(request.BloodType, user.BloodType))
                throw new BadRequestException("You are not a compatible donor for this request.");

            if (user.LastDonationDate is not null)
            {
                var LastDonationDate = user.LastDonationDate.Value.AddMonths(user.Gender == Gender.Male ? 3 : 4);
                if (DateOnly.FromDateTime(DateTime.UtcNow) < LastDonationDate)
                    throw new ConflictException($"The earliest date you can donate is {LastDonationDate}.");
            }

            var requestAcceptence = new RequestAcceptance()
            {
                RequestId = requestId,
                UserId = userId,
            };
            await _unitOfWork.GetGenericRepo<RequestAcceptance>().AddAsync(requestAcceptence);
            await _unitOfWork.SaveChanagesAsync();
            return ApiResponse<bool>.Success(true, "The donation has been successfully accepted.");
        }

        public async Task<ApiResponse<bool>> CancelAcceptanceAsync(Guid requestId, Guid userId)
        {
            var specification = new RequestAcceptanceByIdSpecification(requestId, userId);
            var acceptance = await _unitOfWork.GetGenericRepo<RequestAcceptance>()
                .GetByIdAsync(specification)
                ?? throw new NotFoundException("Request acceptance not found.");

            if (acceptance.AcceptanceStatus != DonationStatus.Accepted)
                throw new ConflictException("Only accepted donations can be cancelled.");

            acceptance.AcceptanceStatus = DonationStatus.Cancelled;
            await _unitOfWork.SaveChanagesAsync();

            return ApiResponse<bool>.Success(true, "Your donation acceptance has been cancelled.");
        }

        public async Task<ApiResponse<bool>> UpdateStatus(Guid requestId, Guid userId,
            RequestStatus status, bool isAdmin = false)
        {
            if (!Enum.IsDefined(typeof(RequestStatus), status))
                throw new BadRequestException("Invalid request status.");

            var request = await _unitOfWork.GetGenericRepo<Request>().GetByIdAsync(requestId) ??
                throw new NotFoundException("Not found request with this id.");

            if (request.CreatorUserId != userId && !isAdmin)
                throw new ForbiddenException("You are not allowed to update this request's status.");

            if (!isAdmin && status != RequestStatus.Cancelled)
                throw new ForbiddenException("Only admins can set this status.");

            if (request.Status == status)
                throw new BadRequestException("You cannot change an request's status to the same status.");

            if (request.Status is RequestStatus.Fulfilled or RequestStatus.Cancelled)
                throw new ConflictException($"Cannot change status from {request.Status}.");

            if (request.Status == RequestStatus.Approved && status == RequestStatus.Pending)
                throw new ConflictException("Cannot revert an approved request to pending.");

            request.Status = status;
            await _unitOfWork.SaveChanagesAsync();
            return ApiResponse<bool>.Success(true, $"The request status has been changed to {status}.");
        }

        public async Task<ApiResponse<IEnumerable<RequestAcceptanceResponse>>> GetRequestAcceptancesAsync(
            Guid requestId, Guid userId, bool isAdmin)
        {
            var specification = new RequestSpecification(requestId);
            var request = await _unitOfWork.GetGenericRepo<Request>().GetByIdAsync(specification, withTracking: false) ??
                throw new NotFoundException("Request not found.");

            if (request.CreatorUserId != userId && !isAdmin)
                throw new ForbiddenException("You are not allowed to view these acceptances.");

            var acceptSpecification = new RequestAcceptancesSpecification(requestId);

            var acceptances = await _unitOfWork.GetGenericRepo<RequestAcceptance>().GetAllAsync(acceptSpecification);

            var result = acceptances.Select(e => new RequestAcceptanceResponse(
                e.User.FullName,
                e.User.PhoneNumber ?? string.Empty,
                e.User.BloodType,
                e.AcceptanceStatus,
                e.CreatedAt,
                e.UserId
            )).ToList();

            return ApiResponse<IEnumerable<RequestAcceptanceResponse>>
                .Success(result, "Request acceptances retrieved successfully.");
        }

        public async Task<ApiResponse<bool>> UpdateAcceptanceStatusAsync(Guid requestId,
            Guid donorId, Guid currentUserId, bool isAdmin, DonationStatus status)
        {
            // 1 Completed / Cancelled status
            if (status != DonationStatus.Completed && status != DonationStatus.Cancelled)
            {
                throw new BadRequestException("Only Completed or Cancelled status is allowed.");
            }

            // 2. Get the acceptance with its User and Request
            var specification = new RequestAcceptanceByIdSpecification(
                requestId,
                donorId);

            var acceptance = await _unitOfWork
                .GetGenericRepo<RequestAcceptance>()
                .GetByIdAsync(specification);

            if (acceptance is null)
                throw new NotFoundException("Request acceptance not found.");

            var request = acceptance.Request;

            // 3. Check authorization
            if (request.CreatorUserId != currentUserId && !isAdmin)
            {
                throw new ForbiddenException("You are not allowed to update this acceptance.");
            }

            // 4. Prevent updating the same acceptance twice
            if (acceptance.AcceptanceStatus != DonationStatus.Accepted)
            {
                throw new ConflictException("This acceptance has already been processed.");
            }

            // 5. Handle Completed status
            if (status == DonationStatus.Completed)
            {
                if (request.Status != RequestStatus.Approved)
                    throw new ConflictException("Only approved requests can have completed donations.");

                if (request.UnitsNeeded <= 0)
                    throw new ConflictException("All required units have already been donated.");

                acceptance.User.LastDonationDate = DateOnly.FromDateTime(DateTime.UtcNow);

                request.UnitsNeeded--;

                if (request.UnitsNeeded == 0)
                    request.Status = RequestStatus.Fulfilled;
            }

            // 6. Update status
            acceptance.AcceptanceStatus = status;

            // 7. Save all changes together
            await _unitOfWork.SaveChanagesAsync();

            return ApiResponse<bool>.Success(true, "Acceptance status updated successfully.");
        }
    }
}