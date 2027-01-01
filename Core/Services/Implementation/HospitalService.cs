using Hangfire;
using Microsoft.Extensions.Configuration;
using ServicesAbstraction.Interfaces.Email;
using Shared.Dtos.Hospital;
using Shared.Dtos.Mail;
using Shared.Enums;

namespace Services.Implementation
{
    public class HospitalService(
        IUnitOfWork _unitOfWork,
        IBackgroundJobClient _backgroundJobClient,
        IConfiguration _configuration, IRequestRepo _requestRepo) : IHospitalService
    {
        public async Task<ApiResponse<HospitalResponse>> CreateAsync(HospitalCreateRequest request)
        {
            var specification = new HospitalByLocationUrlSpecification(request.LocationUrl);
            var existHospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(specification, withTracking: false);

            if (existHospital != null)
            {
                string errorMessage = (existHospital.IsDeleted ? "This hospital was found but has been deleted." :
                   "This hospital already exists.");
                throw new BadRequestException(errorMessage);
            }

            var addressSpec = new AddressSpecification(request.Address.Governorate, request.Address.City);
            var address = await _unitOfWork.GetGenericRepo<Address>().GetByIdAsync(addressSpec, withTracking: false);
            if (address is null)
            {
                address = new Address()
                {
                    Id = Guid.CreateVersion7(),
                    City = request.Address.City,
                    Governorate = request.Address.Governorate
                };
                await _unitOfWork.GetGenericRepo<Address>().AddAsync(address);
            }
            var hospital = HospitalMapper.ToHospital(request);
            hospital.AddressId = address.Id;
            hospital.Status = HospitalStatus.Accepted;

            await _unitOfWork.GetGenericRepo<Hospital>().AddAsync(hospital);
            await _unitOfWork.SaveChanagesAsync();
            hospital.Address = address;
            var result = HospitalMapper.ToHospitalDto(hospital);
            return ApiResponse<HospitalResponse>.Success(result, "The request has been successfully created.");
        }

        public async Task<Guid> CreateByUserAsync(HospitalCreateRequest request, Guid userId)
        {
            var user = await _unitOfWork.GetGenericRepo<User>().GetByIdAsync(userId) ??
                throw new NotFoundException("Not Found User with this id.");
            if (user.Status != UserStatus.Active)
                throw new ForbiddenException("This user is not active.");

            var specification = new HospitalByLocationUrlSpecification(request.LocationUrl);
            var existHospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(specification);

            if (existHospital != null)
            {
                if (existHospital.Status == HospitalStatus.Pending)
                    return existHospital.Id;

                string errorMessage = (existHospital.IsDeleted ? "Unable to create this hospital." :
                   "This hospital already exists.");
                throw new BadRequestException(errorMessage);
            }

            var addressSpec = new AddressSpecification(request.Address.Governorate, request.Address.City);
            var address = await _unitOfWork.GetGenericRepo<Address>().GetByIdAsync(addressSpec, withTracking: false);
            if (address is null)
            {
                address = new Address()
                {
                    Id = Guid.CreateVersion7(),
                    City = request.Address.City,
                    Governorate = request.Address.Governorate,
                };
                await _unitOfWork.GetGenericRepo<Address>().AddAsync(address);
            }
            var hospital = HospitalMapper.ToHospital(request);
            hospital.AddressId = address.Id;
            hospital.Status = HospitalStatus.Pending;
            hospital.Id = Guid.CreateVersion7();

            await _unitOfWork.GetGenericRepo<Hospital>().AddAsync(hospital);
            await _unitOfWork.SaveChanagesAsync();

            var monqizEmail = _configuration["EmailSettings:FromEmail"];
            if (!string.IsNullOrWhiteSpace(monqizEmail))
            {
                var mailModel = new NewHospitalMail(
                    hospital.Name,
                    hospital.LocationUrl,
                    address.Governorate,
                    address.City,
                    hospital.PhoneNumber,
                    hospital.Email,
                    $"{user.FirstName} {user.LastName}".Trim());

                _backgroundJobClient.Enqueue<IEmailService>(e =>
                    e.SendNewHospitalAsync(monqizEmail, $"Monqiz - New Hospital Pending Approval: {hospital.Name}", mailModel));
            }
            return hospital.Id;
        }

        public async Task<ApiResponse<bool>> DeleteAsync(Guid id)
        {
            var hospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(id) ??
             throw new NotFoundException("Not Found Hospital with this id.");

            if (hospital.IsDeleted)
                throw new BadRequestException("This request no longer exists.");

            hospital.IsDeleted = true;
            await _unitOfWork.SaveChanagesAsync();
            return ApiResponse<bool>.Success(true, "The request has been successfully deleted.");
        }

        public async Task<ApiResponse<PagenatedResult<HospitalResponse>>> GetAllAsync(HospitalFilter filter)
        {
            var specificationCount = new AvailableHospitalSpecification(filter.Governorate, filter.City);
            var totalCount = await _unitOfWork.GetGenericRepo<Hospital>().GetCountAsync(specificationCount);

            var specification = new AvailableHospitalSpecification(filter.Governorate, filter.City, filter.PageIndex, filter.PageSize);
            var hospitals = await _unitOfWork.GetGenericRepo<Hospital>().GetAllAsync(specification);
            var result = hospitals.Select(HospitalMapper.ToHospitalDto).ToArray();

            var pagination = new PagenatedResult<HospitalResponse>(filter.PageIndex, result.Length, totalCount, result);
            return ApiResponse<PagenatedResult<HospitalResponse>>.Success(pagination,
                "Hospitals have been successfully retrieved.");
        }

        public async Task<ApiResponse<HospitalResponse>> GetById(Guid id)
        {
            var specification = new AvailableHospitalSpecification(id);
            var hospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(specification, withTracking: false);
            if (hospital is null || hospital.IsDeleted)
                throw new NotFoundException("Not Found Hospital with this id.");
            return ApiResponse<HospitalResponse>.Success(HospitalMapper.ToHospitalDto(hospital),
                "Hospital has been successfully retrieved.");
        }

        public async Task<ApiResponse<bool>> UpdateAsync(Guid id, HospitalUpdateRequest request)
        {
            var hospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(id);
            if (hospital is null || hospital.IsDeleted)
                throw new NotFoundException("Not Found Hospital with this id.");

            hospital.Email = request.Email;
            hospital.Name = request.Name;
            hospital.PhoneNumber = request.PhoneNumber;
            await _unitOfWork.SaveChanagesAsync();
            return ApiResponse<bool>.Success(true, "The request has been successfully updated.");
        }

        public async Task<ApiResponse<PagenatedResult<HospitalResponse>>> GetPendingHospitalsAsync(PendingHospitalFilter filter)
        {
            var specificationCount = new PendingHospitalSpecification();
            var totalCount = await _unitOfWork.GetGenericRepo<Hospital>().GetCountAsync(specificationCount);

            var specification = new PendingHospitalSpecification(filter);
            var hospitals = await _unitOfWork.GetGenericRepo<Hospital>().GetAllAsync(specification);
            var result = hospitals.Select(HospitalMapper.ToHospitalDto).ToArray();

            var pagination = new PagenatedResult<HospitalResponse>(filter.PageIndex, result.Length, totalCount, result);

            return ApiResponse<PagenatedResult<HospitalResponse>>.Success(pagination,
                "Pending hospitals retrieved successfully.");
        }

        public async Task<ApiResponse<bool>> ApproveHospitalAdmin(Guid id)
        {
            var hospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(id);

            if (hospital is null || hospital.IsDeleted)
                throw new NotFoundException("Not Found Hospital with this id.");

            if (hospital.Status == HospitalStatus.Accepted)
                throw new BadRequestException("Hospital is already accepted.");

            hospital.Status = HospitalStatus.Accepted;

            var approvedRequestIds = await _requestRepo.AcceptedRequestsWithHospital(hospital.Id);
            await _unitOfWork.SaveChanagesAsync();

            foreach (var requestId in approvedRequestIds)
            {
                _backgroundJobClient.Enqueue<INotificationService>(x =>
                    x.CreateNotificationToBloodDonationRequest(requestId));
            }

            return ApiResponse<bool>.Success(true, "Hospital has been approved successfully.");
        }

        public async Task<ApiResponse<bool>> RejectedHospitalAdmin(Guid id)
        {
            var hospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(id);

            if (hospital is null || hospital.IsDeleted)
                throw new NotFoundException("Not Found Hospital with this id.");

            if (hospital.Status != HospitalStatus.Pending)
                throw new BadRequestException("This hospital is not pending and cannot be rejected.");

            await _requestRepo.DeleteRequestsWithHospital(hospital.Id);
            _unitOfWork.GetGenericRepo<Hospital>().Delete(hospital);
            await _unitOfWork.SaveChanagesAsync();

            return ApiResponse<bool>.Success(true, "Hospital has been rejected successfully.");
        }
    }
}