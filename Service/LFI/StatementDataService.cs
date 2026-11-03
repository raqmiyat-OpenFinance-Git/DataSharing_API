using DataSharing_API.Helper;
using DataSharing_API.IService.LFI;

namespace DataSharing_API.Service.LFI;

public class StatementDataService : IStatementDataService
{
    private readonly IDatasharingDbConnection _datasharingDbConnection;
    private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
    private readonly DataSharingLogger _logger;
    private readonly ConsentDataHelper _consentDataHelper;









    public StatementDataService(IDatasharingDbConnection datasharingDbConnection,
        IOptions<StoredProcedureParams> storedProcedureParams,
        DataSharingLogger logger,
        ConsentDataHelper consentDataHelper)
    {
        _datasharingDbConnection = datasharingDbConnection;
        _storedProcedureParams = storedProcedureParams;
        _logger = logger;
        _consentDataHelper = consentDataHelper;
    }
    public async Task<IEnumerable<StatementResponse>> GetStatementDataListAsync()
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();
            if (!consentRecords.Any())
                return Enumerable.Empty<StatementResponse>();
            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<StatementResponse>();

            var parameters = new DynamicParameters();

            parameters.Add("@ConsentIds", table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );


            var result = await _datasharingDbConnection.QueryAsync<StatementResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveStatementData!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetStatementDataListAsync");
            return Enumerable.Empty<StatementResponse>();
        }
    }
    public async Task<StatementResponse?> GetStatementDataByRefIdAsync(string CorrelationId)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("CorrelationId", CorrelationId, DbType.String);

            var result = await _datasharingDbConnection.QueryFirstOrDefaultAsync<StatementResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveStatementDataByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetStatementDataByRefIdAsync");
            return null;
        }
    }
    public async Task<IEnumerable<StatementResponse>> GetStatementDataSearchByIdAsync(string Fromdate, string Todate, string ConsentId, string AccountId, string Type, string statementstatus, string OrganizationId, string ClientId)
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<StatementResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<StatementResponse>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            parameters.Add("Fromdate", Fromdate, DbType.String);
            parameters.Add("Todate", Todate, DbType.String);
            parameters.Add("ConsentId", ConsentId, DbType.String);
            parameters.Add("AccountId", AccountId, DbType.String);
            parameters.Add("StatementStatus", statementstatus, DbType.String);
            parameters.Add("TppOrganizationId", OrganizationId, DbType.String);
            parameters.Add("TppClientId", ClientId, DbType.String);
            var result = await _datasharingDbConnection.QueryAsync<StatementResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveStatementDataSearchByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetStatementDataSearchByIdAsync");
            return null;
        }
    }

}
