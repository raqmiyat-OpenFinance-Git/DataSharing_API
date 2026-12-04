using DataSharing_API.IService.TPP;
using DataSharing_API.Model.TPP;

namespace DataSharing_API.Service.TPP
{
    public class TPPBankATMDataService : ITPPBankATMDataService
    {
        private readonly IDbConnection _idbConnection;
        private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
        private readonly DataSharingLogger _logger;

        public TPPBankATMDataService(IDbConnection idbConnection, IOptions<StoredProcedureParams> storedProcedureParams, DataSharingLogger logger)
        {
            _idbConnection = idbConnection;
            _storedProcedureParams = storedProcedureParams;
            _logger = logger;
        }

        public async Task<IEnumerable<TPPBankATMData>> GetTPPBankATMDataListAsync()
        {
            try
            {
                var result = await _idbConnection.QueryAsync<TPPBankATMData>(_storedProcedureParams.Value.dataSharingSPParams!.RetrieveTPPBankATMData!, commandType: CommandType.StoredProcedure);
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error Occurred in GetTPPBankATMDataListAsync");
                return Enumerable.Empty<TPPBankATMData>();
            }
        }

        public async Task<TPPBankATMData?> GetTPPBankATMDataByRefIdAsync(string CorrelationId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("CorrelationId", CorrelationId, DbType.String);

                var result = await _idbConnection.QueryFirstOrDefaultAsync<TPPBankATMData>(_storedProcedureParams.Value.dataSharingSPParams!.RetrieveTPPBankATMDataByRefId!, parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error Occurred in GetTPPBankATMDataByRefIdAsync");
                return null;
            }
        }

        public async Task<IEnumerable<TPPBankATMData>> GetTPPBankATMDataSearchAsync(DateTime Fromdate, DateTime Todate, string? LFIId, string? LFIBrandId, string? ATMId, string? Status, string? AvailabilityStatus, string? SupportedCurrency, string? LocationCategory)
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

                var result = await _idbConnection.QueryAsync<TPPBankATMData>(_storedProcedureParams.Value.dataSharingSPParams!.RetrieveTPPBankATMDataSearch!, parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error Occurred in GetTPPBankATMDataSearchAsync");
                return Enumerable.Empty<TPPBankATMData>();
            }
        }
    }
}