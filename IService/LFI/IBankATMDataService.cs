
using DataSharing_API.Model.LFI;

namespace DataSharing_API.IService.LFI
{
    public interface IBankATMDataService
    {
        // Retrieve all ATM history records
        Task<IEnumerable<BankATMData>>
            GetBankATMDataListAsync();

        // Retrieve one ATM history record using CorrelationId
        Task<BankATMData?>
            GetBankATMDataByRefIdAsync(
                string CorrelationId);

        // Search ATM history using filters
        Task<IEnumerable<BankATMData>>
            GetBankATMDataSearchAsync(
                DateTime Fromdate,
                DateTime Todate,
                string? LFIId,
                string? LFIBrandId,
                string? ATMId,
                string? Status,
                string? AvailabilityStatus,
                string? SupportedCurrency,
                string? LocationCategory);
    }
}
