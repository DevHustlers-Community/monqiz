using Shared.Dtos.Hospital;
using Shared.Enums;

namespace Services.Implementation
{
    public class HospitalService(IUnitOfWork _unitOfWork, IAddressRepo _addressRepo) : IHospitalService
    {
        public async Task<ApiResponse<HospitalDto>> CreateAsync(HospitalCreateDto hospital)
        {
            var addressId = await _addressRepo.FindByCityAndGovernorateAsync(hospital.Address.Governorate, hospital.Address.City);
            Address? address = default!;
            if (addressId is not null)
                address = await _unitOfWork.GetGenericRepo<Address>().GetByIdAsync(addressId.Value);
            else
            {
                address = new Address()
                {
                    City = hospital.Address.City,
                    Governorate = hospital.Address.Governorate,
                };
                await _unitOfWork.GetGenericRepo<Address>().AddAsync(address);
                addressId = address.Id;
            }
            var hospitalModel = FactoryHospitals.ToHospital(hospital);
            hospitalModel.AddressId = addressId.Value;

            await _unitOfWork.GetGenericRepo<Hospital>().AddAsync(hospitalModel);
            await _unitOfWork.SaveChanagesAsync();
            hospitalModel.Address = address!;
            var result = FactoryHospitals.ToHospitalDto(hospitalModel);
            return ApiResponse<HospitalDto>.Success(result, "The hospital has been successfully created.");
        }

        public async Task<ApiResponse<HospitalDto>> CreateByUserAsync(HospitalCreateDto hospital)
        {
            var addressId = await _addressRepo.FindByCityAndGovernorateAsync(hospital.Address.Governorate, hospital.Address.City);
            Address? address = default!;
            if (addressId is not null)
                address = await _unitOfWork.GetGenericRepo<Address>().GetByIdAsync(addressId.Value);
            else
            {
                address = new Address()
                {
                    City = hospital.Address.City,
                    Governorate = hospital.Address.Governorate,
                };
                await _unitOfWork.GetGenericRepo<Address>().AddAsync(address);
                addressId = address.Id;
            }
            var hospitalModel = FactoryHospitals.ToHospital(hospital);
            hospitalModel.AddressId = addressId.Value;
            hospitalModel.Status = HospitalStatus.Pending;

            await _unitOfWork.GetGenericRepo<Hospital>().AddAsync(hospitalModel);

            await _unitOfWork.SaveChanagesAsync();
            hospitalModel.Address = address!;

            var result = FactoryHospitals.ToHospitalDto(hospitalModel);
            return ApiResponse<HospitalDto>.Success(result, "The hospital has been successfully created.");
        }

        public async Task<ApiResponse<int>> DelteAsync(Guid id)
        {
            var hospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(id);
            if (hospital is null) throw new NotFoundException("Not Found Hospital with this id.");
            if (hospital.IsDeleted)
                return ApiResponse<int>.Failure("The hospital was previously deleted.");
            hospital.IsDeleted = true;
            return ApiResponse<int>.Success(await _unitOfWork.SaveChanagesAsync(), "The hospital has been successfully deleted.");
        }

        public async Task<ApiResponse<PagenatedResult<HospitalDto>>> GetAllAsync(string? governorate, string? city, int? pageIndex)
        {
            var specificationCount = new HospitalSpecification(governorate, city);
            var totalCount = await _unitOfWork.GetGenericRepo<Hospital>().GetCountAsync(specificationCount);

            if (!pageIndex.HasValue || pageIndex.Value <= 0) pageIndex = 1;
            var specification = new HospitalSpecification(governorate, city, pageIndex.Value);
            var result = await _unitOfWork.GetGenericRepo<Hospital>().GetAllAsync(specification);
            var hospitals = result.Select(FactoryHospitals.ToHospitalDto).ToArray();

            var pagenation = new PagenatedResult<HospitalDto>(pageIndex.Value, hospitals.Length, totalCount, hospitals);
            return ApiResponse<PagenatedResult<HospitalDto>>.Success(pagenation,
                "Hospitals have been successfully retrieved.");
        }

        public async Task<ApiResponse<HospitalDto>> GetById(Guid id)
        {
            var specification = new HospitalSpecification(id);
            var hospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(specification);
            if (hospital is null || hospital.IsDeleted)
                throw new NotFoundException("Not Found Hospital with this id.");
            return ApiResponse<HospitalDto>.Success(FactoryHospitals.ToHospitalDto(hospital),
                "The hospital has been successfull deleted.");
        }

        public async Task<ApiResponse<int>> UpdateAsync(Guid id, HospitalUpdateDto hospital)
        {
            var originalHospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(id);
            if (originalHospital is null) throw new NotFoundException("Not Found Hospital with this id.");
            if (originalHospital.IsDeleted) return ApiResponse<int>.Failure("The hospital was previously deleted.");

            originalHospital.Email = hospital.Email;
            originalHospital.LocationUrl = hospital.LocationUrl;
            originalHospital.PhoneNumber = hospital.PhoneNumber;
            _unitOfWork.GetGenericRepo<Hospital>().Update(originalHospital);
            return ApiResponse<int>.Success(await _unitOfWork.SaveChanagesAsync(),
           "The hospital has been successfull updated.");
        }

        /// <summary>

        /*
         me5a
         */

        public async Task<ApiResponse<PagenatedResult<HospitalDto>>> GetPendingHospitalsAsync(int? pageIndex)

        {
            if (!pageIndex.HasValue || pageIndex.Value <= 0)
                pageIndex = 1;

            var countSpecification = new HospitalSpecification();

            var totalCount = await _unitOfWork
                .GetGenericRepo<Hospital>()
                .GetCountAsync(countSpecification);

            var specification = new HospitalSpecification(pageIndex.Value);

            var hospitals = await _unitOfWork
                .GetGenericRepo<Hospital>()
                .GetAllAsync(specification);

            var result = hospitals
                .Select(FactoryHospitals.ToHospitalDto)
                .ToArray();

            var pagination = new PagenatedResult<HospitalDto>(
                pageIndex.Value,
                result.Length,
                totalCount,
                result);

            return ApiResponse<PagenatedResult<HospitalDto>>.Success(
                pagination,
                "Pending hospitals retrieved successfully.");
        }

        public async Task<ApiResponse<int>> ApproveHospitalAdmin(Guid id)
        {
            var sp = new HospitalSpecification(id);

            var hospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(sp);

            if (hospital is null || hospital.IsDeleted)
                throw new NotFoundException("Not Found Hospital with this id.");

            if (hospital.Status != HospitalStatus.Pending)
                throw new BadRequestException("Hospital is not pending.");

            var specificationRequest = new RequestSpecification(id, RequestStatus.Pending);
            var Requests = await _unitOfWork.GetGenericRepo<Request>().GetAllAsync(specificationRequest);

            hospital.Status = HospitalStatus.Accepted;
            _unitOfWork.GetGenericRepo<Hospital>().Update(hospital);
            foreach (var rq in Requests)
            {
                rq.Status = RequestStatus.Approved;
                _unitOfWork.GetGenericRepo<Request>().Update(rq);
            }

            return ApiResponse<int>.Success(await _unitOfWork.SaveChanagesAsync(),
                 "Hospital has been approved successfully.");
        }

        public async Task<ApiResponse<int>> RejectedHospitalAdmin(Guid id)
        {
            var sp = new HospitalSpecification(id);

            var hospital = await _unitOfWork.GetGenericRepo<Hospital>().GetByIdAsync(sp);

            if (hospital is null || hospital.IsDeleted)
                throw new NotFoundException("Not Found Hospital with this id.");

            if (hospital.Status != HospitalStatus.Pending)
                throw new BadRequestException("Hospital is not  Rejected.");

            var specificationRequest = new RequestSpecification(id, RequestStatus.Pending);
            var Requests = await _unitOfWork.GetGenericRepo<Request>().GetAllAsync(specificationRequest);

            foreach (var rq in Requests)
            {
                _unitOfWork.GetGenericRepo<Request>().Delete(rq);
            }
            _unitOfWork.GetGenericRepo<Hospital>().Delete(hospital);
            return ApiResponse<int>.Success(await _unitOfWork.SaveChanagesAsync(),
                 "Hospital has been  Rejected successfully.");
        }
    }
}