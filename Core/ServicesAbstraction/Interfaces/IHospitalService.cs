using Shared.Dtos.Hospital;
using Shared.Dtos.Result;
using Shared.Enums;

namespace ServicesAbstraction.Interfaces
{
    public interface IHospitalService
    {
        Task<ApiResponse<PagenatedResult<HospitalDto>>> GetAllAsync(string? governorate, string? city, int? pageIndex);

        Task<ApiResponse<HospitalDto>> GetById(Guid id);

        Task<ApiResponse<HospitalDto>> CreateAsync(HospitalCreateDto hospital);

        Task<ApiResponse<int>> UpdateAsync(Guid id, HospitalUpdateDto hospital);

        Task<ApiResponse<int>> DelteAsync(Guid id);

        /// <summary>
        /// Gets hospitals that are pending approval.
        /// </summary>
        /// <param name="pageIndex">The optional page index to retrieve.</param>
        /// <returns>A paginated result of pending hospitals.</returns>
        ///
        Task<ApiResponse<PagenatedResult<HospitalDto>>> GetPendingHospitalsAsync(int? pageIndex);

        Task<ApiResponse<int>> ApproveHospitalAdmin(Guid id);

        Task<ApiResponse<HospitalDto>> CreateByUserAsync(HospitalCreateDto hospital);

        Task<ApiResponse<int>> RejectedHospitalAdmin(Guid id);
    }
}