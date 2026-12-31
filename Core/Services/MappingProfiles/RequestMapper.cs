using Riok.Mapperly.Abstractions;
using Shared.Dtos.Request;

namespace Services.MappingProfiles
{
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
    public static partial class RequestMapper
    {
        public static partial Request ToRequest(this RequestDetailsResponse request);

        public static partial Request ToRequest(this RequestCreateRequest request);

        public static partial RequestDetailsResponse ToRequestDto(this Request request);
    }
}