using Riok.Mapperly.Abstractions;
using Shared.Dtos.Hospital;

namespace Services.MappingProfiles
{
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
    public static partial class HospitalMapper
    {
        public static partial Hospital ToHospital(this HospitalResponse hospitalDto);

        [MapperIgnoreTarget(nameof(Hospital.Address))]
        public static partial Hospital ToHospital(this HospitalCreateRequest hospitalDto);

        public static partial HospitalResponse ToHospitalDto(this Hospital hospital);
    }
}
