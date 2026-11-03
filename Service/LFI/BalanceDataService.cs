using DataSharing_API.IService.LFI;
using DataSharing_API.Helper;
using ServiceInitiationApi.Custom;

namespace DataSharing_API.Service.LFI;

public class BalanceDataService : IBalanceDataService
{
    private readonly IDatasharingDbConnection _datasharingDbConnection;
    private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
    private readonly DataSharingLogger _logger;
    private readonly ConsentDataHelper _consentDataHelper;

    public BalanceDataService(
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

    public async Task<IEnumerable<BalanceData>> GetBalanceDataListAsync()
    {
        try
        {
            _logger.Info("Start GetBalanceDataListAsync");

            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<BalanceData>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<BalanceData>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            var result = await _datasharingDbConnection.QueryAsync<BalanceData>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveBalanceData!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetBalanceDataListAsync");
            return Enumerable.Empty<BalanceData>();
        }
    }

    public async Task<BalanceData?> GetBalanceDataByRefIdAsync(string CorrelationId)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("CorrelationId", CorrelationId, DbType.String);

            var result = await _datasharingDbConnection.QueryFirstOrDefaultAsync<BalanceData>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveBalanceDataByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetBalanceDataByRefIdAsync");
            return null;
        }
    }

    public async Task<IEnumerable<BalanceData?>> GetBalanceDataSearchByIdAsync(
        string AccountId,
        string Fromdate,
        string Todate,
        string ConsentId,
        string balancestatus,
        string OrganizationId,
        string ClientId,
        string amount)
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<BalanceData?>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<BalanceData?>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            parameters.Add("AccountId", AccountId, DbType.String);
            parameters.Add("Fromdate", Fromdate, DbType.String);
            parameters.Add("Todate", Todate, DbType.String);
            parameters.Add("ConsentId", ConsentId, DbType.String);
            parameters.Add("BalanceStatus", balancestatus, DbType.String);
            parameters.Add("TppOrganizationId", OrganizationId, DbType.String);
            parameters.Add("TppClientId", ClientId, DbType.String);
            parameters.Add("BalanceAmount", amount, DbType.String);
            var result = await _datasharingDbConnection.QueryAsync<BalanceData>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveBalanceDataSearchByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetBalanceDataSearchByIdAsync");
            return Enumerable.Empty<BalanceData?>();
        }
    }

}
