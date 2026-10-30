using DataSharing_API.IService.LFI;

namespace DataSharing_API.Service.LFI
{
    public class BankATMDataService : IBankATMDataService
    {
        private readonly IDbConnection _idbConnection;
        private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
        private readonly DataSharingLogger _logger;

        public BankATMDataService(IDbConnection idbConnection, IOptions<StoredProcedureParams> storedProcedureParams, DataSharingLogger logger)
        {
            _idbConnection = idbConnection;
            _storedProcedureParams = storedProcedureParams;
            _logger = logger;
        }

        public async Task<IEnumerable<BankATMData>> GetBankATMDataListAsync()
        {
            try
            {
                var result = await _idbConnection.QueryAsync<BankATMData>(
                    _storedProcedureParams.Value.dataSharingSPParams!.RetrieveBankATMData!,
                    commandType: CommandType.StoredProcedure);
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error Occurred in GetBankATMDataListAsync");
                return Enumerable.Empty<BankATMData>();
            }
        }

        public async Task<BankATMData?> GetBankATMDataByRefIdAsync(string CorrelationId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("CorrelationId", CorrelationId, DbType.String);
                var result = await _idbConnection.QueryFirstOrDefaultAsync<BankATMData>(_storedProcedureParams.Value.dataSharingSPParams!.RetrieveBankATMDataByRefId!, parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error Occurred in GetBankATMDataByRefIdAsync");
                return null;
            }
        }

        public async Task<IEnumerable<BankATMData>> GetBankATMDataSearchAsync(DateTime Fromdate, DateTime Todate, string? LFIId, string? LFIBrandId, string? ATMId, string? Status, string? AvailabilityStatus, string? SupportedCurrency, string? LocationCategory)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("Fromdate", Fromdate, DbType.Date);
                parameters.Add("Todate", Todate, DbType.Date);
                parameters.Add("LFIId", LFIId, DbType.String);
                parameters.Add("LFIBrandId", LFIBrandId, DbType.String);
                parameters.Add("ATMId", ATMId, DbType.String);
                parameters.Add("Status", Status, DbType.String);
                parameters.Add("AvailabilityStatus", AvailabilityStatus, DbType.String);
                parameters.Add("SupportedCurrency", SupportedCurrency, DbType.String);
                parameters.Add("LocationCategory", LocationCategory, DbType.String);
                var result = await _idbConnection.QueryAsync<BankATMData>(
                    _storedProcedureParams.Value.dataSharingSPParams!.RetrieveBankATMDataSearch!, parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error Occurred in GetBankATMDataSearchAsync");
                return null;
            }
        }
    }
}