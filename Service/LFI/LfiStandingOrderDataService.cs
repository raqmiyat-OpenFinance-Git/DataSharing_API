using DataSharing_API.IService.LFI;
using DataSharing_API.Helper;
using ServiceInitiationApi.Custom;

namespace DataSharing_API.Service.LFI;

public class LfiStandingOrderDataService : ILfiStandingOrderDataService
{
    private readonly IDatasharingDbConnection _datasharingDbConnection;
    private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
    private readonly DataSharingLogger _logger;
    private readonly ConsentDataHelper _consentDataHelper;

    public LfiStandingOrderDataService(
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
    public async Task<IEnumerable<StandOrderResponse>> GetStandOrderDataListAsync()
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<StandOrderResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<StandOrderResponse>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            var result = await _datasharingDbConnection.QueryAsync<StandOrderResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveStandingOrderData!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetStandOrderDataListAsync");
            return Enumerable.Empty<StandOrderResponse>();
        }
    }
    public async Task<StandOrderResponse?> GetStandOrderDataByRefIdAsync(string CorrelationId)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("CorrelationId", CorrelationId, DbType.String);

            var result = await _datasharingDbConnection.QueryFirstOrDefaultAsync<StandOrderResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveStandingOrderDataByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetStandOrderDataByRefIdAsync");
            return null;
        }
    }

    public async Task<IEnumerable<StandOrderResponse>> GetStandOrderDataSearchByIdAsync(
        string Fromdate,
        string Todate,
        string ConsentId,
        string AccountId,
        string Type,
        string Spaymentstatus,
        string OrganizationId,
        string ClientId)
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<StandOrderResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<StandOrderResponse>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            parameters.Add("Fromdate", Fromdate, DbType.String);
            parameters.Add("Todate", Todate, DbType.String);
            parameters.Add("ConsentId", ConsentId, DbType.String);
            parameters.Add("AccountId", AccountId, DbType.String);
            parameters.Add("Spaymentstatus", Spaymentstatus, DbType.String);
            parameters.Add("TppOrganizationId", OrganizationId, DbType.String);
            parameters.Add("TppClientId", ClientId, DbType.String);

            var result = await _datasharingDbConnection.QueryAsync<StandOrderResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveStandingOrderDataSearchByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetStandOrderDataSearchByIdAsync");
            return Enumerable.Empty<StandOrderResponse>();
        }
    }

}
