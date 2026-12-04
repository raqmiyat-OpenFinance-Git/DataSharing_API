using DataSharing_API.IService.TPP;

namespace DataSharing_API.Controllers.TPP
{
    [Route("api/[controller]")]
    [ApiController]
    public class TPPBankATMDataController : ControllerBase
    {
        private readonly ITPPBankATMDataService _service;

        public TPPBankATMDataController(ITPPBankATMDataService service)
        {
            _service = service;
        }

        [HttpGet("GetTPPBankATMDataList")]
        public async Task<IActionResult> GetTPPBankATMDataList()
        {
            var result = await _service.GetTPPBankATMDataListAsync();

            return Ok(result);
        }

        [HttpGet("GetTPPBankATMDataByRefId")]
        public async Task<IActionResult> GetTPPBankATMDataByRefId([FromQuery] string CorrelationId)
        {
            var result = await _service.GetTPPBankATMDataByRefIdAsync(CorrelationId);

            return Ok(result);
        }

        [HttpGet("GetTPPBankATMDataSearch")]
        public async Task<IActionResult> GetTPPBankATMDataSearch(
        [FromQuery] DateTime Fromdate,
        [FromQuery] DateTime Todate,
        [FromQuery] string? LFIId,
        [FromQuery] string? LFIBrandId,
        [FromQuery] string? ATMId,
        [FromQuery] string? Status,
        [FromQuery] string? AvailabilityStatus,
        [FromQuery] string? SupportedCurrency,
        [FromQuery] string? LocationCategory)
        {
            var result = await _service.GetTPPBankATMDataSearchAsync(
                    Fromdate,
                    Todate,
                    LFIId,
                    LFIBrandId,
                    ATMId,
                    Status,
                    AvailabilityStatus,
                    SupportedCurrency,
                    LocationCategory);

            return Ok(result);
        }
    }
}
