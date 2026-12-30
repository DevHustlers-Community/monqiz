using Riok.Mapperly.Abstractions;
using Shared.Dtos.Request;

namespace Services.MappingProfiles
{
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
    public static partial class RequestMapper
    {
        public static partial Request ToRequest(this RequestDetailsDto request);

        public static partial Request ToRequest(this RequestCreateOrUpdateDto request);

        public static partial RequestDetailsDto ToRequestDto(this Request request);
    }
}
