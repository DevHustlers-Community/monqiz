namespace Presentation.Controllers
{


    public class addressesController(
        IAddressService _addressService,
        IValidator<AddressFilter> _validatorAddressFilter,
        IValidator<GovernorateFilter> _validatorGovernorateFilter,
        IValidator<CityFilter> _validatorCityFilter) : ApiBaseController
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<AddressResponse>>>> GetAllAddresses([FromQuery] AddressFilter filter)
        {
            CheckValidator(_validatorAddressFilter, filter);
            return Ok(await _addressService.GetAllAddressesAsync(filter));
        }

        [HttpGet("governorates")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<string>>>> GetAllGovernorates([FromQuery] GovernorateFilter filter)
        {
            CheckValidator(_validatorGovernorateFilter, filter);
            return Ok(await _addressService.GetAllGovernoratesAsync(filter));
        }

        [HttpGet("cities")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<string>>>> GetAllCities([FromQuery] CityFilter filter)
        {
            CheckValidator(_validatorCityFilter, filter);
            return Ok(await _addressService.GetAllcitiesByGovernorateAsync(filter));
        }
    }
}