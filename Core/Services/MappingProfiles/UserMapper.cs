using Riok.Mapperly.Abstractions;
using Shared.Dtos.Auth;

namespace Services.MappingProfiles;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
public static partial class UserMappers
{
    public static partial User ToEntity(RegisterRequest request);
}