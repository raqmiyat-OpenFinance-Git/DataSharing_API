using DataSharing_API.IService.LFI;

namespace DataSharing_API.Controllers.LFI
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankATMDataController : ControllerBase
    {
        private readonly IBankATMDataService _service;

        public BankATMDataController(IBankATMDataService service)
        {
            _service = service;
        }

        [HttpGet("GetBankATMDataList")]
        public async Task<IActionResult> GetBankATMDataList()
        {
            var result = await _service.GetBankATMDataListAsync();

            return Ok(result);
        }

        [HttpGet("GetBankATMDataByRefId")]
        public async Task<IActionResult> GetBankATMDataByRefId(
            [FromQuery] string CorrelationId)
        {

            var result = await _service.GetBankATMDataByRefIdAsync(CorrelationId);

            return Ok(result);
        }

        [HttpGet("GetBankATMDataSearch")]
        public async Task<IActionResult> GetBankATMDataSearch(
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

            var result = await _service
                .GetBankATMDataSearchAsync(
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