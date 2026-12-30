using Riok.Mapperly.Abstractions;
using Shared.Dtos.Address;

namespace Services.MappingProfiles
{
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
    public static partial class AddressMapper
    {
        public static partial AddressResponse ToAddressDto(this Address address);

        public static partial Address ToAddress(this AddressResponse address);

        public static partial Address ToAddress(this AddressCreateRequest address);
    }
}