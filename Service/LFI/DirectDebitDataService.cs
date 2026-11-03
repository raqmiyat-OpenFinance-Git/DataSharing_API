using DataSharing_API.IService.LFI;
using DataSharing_API.Helper;
using ServiceInitiationApi.Custom;

namespace DataSharing_API.Service.LFI;

public class DirectDebitDataService : IDirectDebitDataService
{
    private readonly IDatasharingDbConnection _datasharingDbConnection;
    private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
    private readonly DataSharingLogger _logger;
    private readonly ConsentDataHelper _consentDataHelper;

    public DirectDebitDataService(
        IDatasharingDbConnection datasharingDbConnection,
        IOptions<StoredProcedureParams> storedProcedureParams,
        DataSharingLogger logger,
        ConsentDataHelper consentDataHelper)
    {
        _datasharingDbConnection = datasharingDbConnection;
        _storedProcedureParams = storedProcedureParams;
        _logger = logger;
        _consentDataHelper = consentDataHelper;
    }
    public async Task<IEnumerable<DirectDebitResponse>> GetDirectdebitDataListAsync()
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<DirectDebitResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<DirectDebitResponse>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            var result = await _datasharingDbConnection.QueryAsync<DirectDebitResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveDirectDebitData!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetDirectdebitDataListAsync");
            return Enumerable.Empty<DirectDebitResponse>();
        }
    }
    public async Task<DirectDebitResponse?> GetDirectdebitDataByRefIdAsync(string CorrelationId)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("CorrelationId", CorrelationId, DbType.String);

            var result = await _datasharingDbConnection.QueryFirstOrDefaultAsync<DirectDebitResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveDirectDebitDataByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetDirectdebitDataByRefIdAsync");
            return null;
        }
    }

    public async Task<IEnumerable<DirectDebitResponse>> GetDirectdebitDataSearchByIdAsync(
        string Fromdate,
        string Todate,
        string ConsentId,
        string AccountId,
        string Type,
        string Status,
        string OrganizationId,
        string ClientId)
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<DirectDebitResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<DirectDebitResponse>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            parameters.Add("Fromdate", Fromdate, DbType.String);
            parameters.Add("Todate", Todate, DbType.String);
            parameters.Add("ConsentId", ConsentId, DbType.String);
            parameters.Add("AccountId", AccountId, DbType.String);
            parameters.Add("@Status", Status, DbType.String);
            parameters.Add("@TppName", OrganizationId, DbType.String);
            parameters.Add("@TppID", ClientId, DbType.String);
            var result = await _datasharingDbConnection.QueryAsync<DirectDebitResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveDirectDebitDataSearchByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetDirectdebitDataSearchByIdAsync");
            return Enumerable.Empty<DirectDebitResponse>();
        }
    }

}
