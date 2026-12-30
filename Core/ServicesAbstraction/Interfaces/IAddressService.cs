using Shared.Dtos.Address;
using Shared.Dtos.Result;

namespace ServicesAbstraction.Interfaces
{
    public interface IAddressService
    {
        Task<ApiResponse<PagenatedResult<string>>> GetAllGovernoratesAsync(GovernorateFilter filter);

        Task<ApiResponse<PagenatedResult<string>>> GetAllcitiesByGovernorateAsync(CityFilter filter);

        Task<ApiResponse<PagenatedResult<AddressResponse>>> GetAllAddressesAsync(AddressFilter filter);
    }
}