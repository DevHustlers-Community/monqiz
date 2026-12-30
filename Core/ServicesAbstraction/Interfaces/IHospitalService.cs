using Shared.Dtos.Hospital;
using Shared.Dtos.Result;

namespace ServicesAbstraction.Interfaces
{
    public interface IHospitalService
    {
        Task<ApiResponse<PagenatedResult<HospitalResponse>>> GetAllAsync(HospitalFilter filter);

        Task<ApiResponse<HospitalResponse>> GetById(Guid id);

        Task<ApiResponse<HospitalResponse>> CreateAsync(HospitalCreateRequest hospital);

        Task<ApiResponse<bool>> UpdateAsync(Guid id, HospitalUpdateRequest hospital);

        Task<ApiResponse<bool>> DeleteAsync(Guid id);

        Task<ApiResponse<PagenatedResult<HospitalResponse>>> GetPendingHospitalsAsync(PendingHospitalFilter filter);

        Task<ApiResponse<bool>> ApproveHospitalAdmin(Guid id);

        Task<ApiResponse<HospitalResponse>> CreateByUserAsync(HospitalCreateRequest hospital);

        Task<ApiResponse<bool>> RejectedHospitalAdmin(Guid id);
    }
}