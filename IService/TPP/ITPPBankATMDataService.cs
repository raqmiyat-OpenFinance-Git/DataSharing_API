using DataSharing_API.Model.TPP;

namespace DataSharing_API.IService.TPP
{
    public interface ITPPBankATMDataService
    {
        // Retrieve all ATM history records
        Task<IEnumerable<TPPBankATMData>> GetTPPBankATMDataListAsync();

        // Retrieve one ATM history record using CorrelationId
        Task<TPPBankATMData?> GetTPPBankATMDataByRefIdAsync(string CorrelationId);

        // Search ATM history using filters
        Task<IEnumerable<TPPBankATMData>> GetTPPBankATMDataSearchAsync(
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
