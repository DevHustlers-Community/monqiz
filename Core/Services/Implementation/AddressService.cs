using Shared.Dtos.Address;

namespace Services.Implementation
{ 
    public class AddressService(IUnitOfWork _unitOfWork, IAddressRepo _addressRepo) : IAddressService
    {
        public async Task<ApiResponse<PagenatedResult<AddressResponse>>> GetAllAddressesAsync(AddressFilter filter)
        {
            var specification = new AddressSpecification(filter.Governorate, filter.City, filter.PageIndex, filter.PageSize);
            var address = await _unitOfWork.GetGenericRepo<Address>().GetAllAsync(specification);

            var totalSpecification = new AddressSpecification(filter.Governorate, filter.City);
            var totalCount = await _unitOfWork.GetGenericRepo<Address>().GetCountAsync(totalSpecification);
            var result = address.Select(AddressMapper.ToAddressDto);
            var pagenation = new PagenatedResult<AddressResponse>(filter.PageIndex, result.Count(), totalCount, result);

            return ApiResponse<PagenatedResult<AddressResponse>>.Success(pagenation,
                "Address have been Successfully retrived.");
        }

        public async Task<ApiResponse<PagenatedResult<string>>> GetAllcitiesByGovernorateAsync(CityFilter filter)
        {
            var result = await _addressRepo.GetCitiesAsync(filter.Governorate, filter.PageIndex, filter.PageSize);
            var totalCount = await _addressRepo.GetCitiesAsync(filter.Governorate);
            var pagenation = new PagenatedResult<string>(filter.PageIndex, result.Count(), totalCount, result);
            return ApiResponse<PagenatedResult<string>>.Success(pagenation,
                "Cities have been successfully retrived.");
        }

        public async Task<ApiResponse<PagenatedResult<string>>> GetAllGovernoratesAsync(GovernorateFilter filter)
        {
            var result = await _addressRepo.GetGovernoratesAsync(filter.PageIndex, filter.PageSize);
            var totalCount = await _addressRepo.GetGovernoratesAsync();
            var pagenation = new PagenatedResult<string>(filter.PageIndex, result.Count(), totalCount, result);
            return ApiResponse<PagenatedResult<string>>.Success(pagenation,
                "Governorates have been successfully retrived.");
        }
        
    }
}