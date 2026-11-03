using DataSharing_API.IService.LFI;
using DataSharing_API.Helper;
using ServiceInitiationApi.Custom;

namespace DataSharing_API.Service.LFI;

public class BeneficiariesDataService : IBeneficiariesDataService
{
    private readonly IDatasharingDbConnection _datasharingDbConnection;
    private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
    private readonly DataSharingLogger _logger;
    private readonly ConsentDataHelper _consentDataHelper;

    public BeneficiariesDataService(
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
    public async Task<IEnumerable<BeneficiariesResponse>> GetBeneficiariesDataListAsync()
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<BeneficiariesResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<BeneficiariesResponse>();

            var parameters = new DynamicParameters();

            parameters.Add("@ConsentIds", table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            var result = await _datasharingDbConnection.QueryAsync<BeneficiariesResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveBeneficiariesData!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetBeneficiariesDataListAsync");
            return Enumerable.Empty<BeneficiariesResponse>();
        }
    }

    public async Task<BeneficiariesResponse?> GetBeneficiariesDataByRefIdAsync(string CorrelationId)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("CorrelationId", CorrelationId, DbType.String);

            var result = await _datasharingDbConnection.QueryFirstOrDefaultAsync<BeneficiariesResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveBeneficiariesDataByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetBeneficiariesDataByRefIdAsync");
            return null;
        }
    }
    public async Task<IEnumerable<BeneficiariesResponse>> GetBeneficiariesDataSearchByIdAsync(string Fromdate, string Todate, string ConsentId, string AccountId, string Type, string beneficiariesStatus, string OrganizationId, string ClientId)
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<BeneficiariesResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<BeneficiariesResponse>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            parameters.Add("Fromdate", Fromdate, DbType.String);
            parameters.Add("Todate", Todate, DbType.String);
            parameters.Add("ConsentId", ConsentId, DbType.String);
            parameters.Add("AccountId", AccountId, DbType.String);
            parameters.Add("@TppName", OrganizationId, DbType.String);
            parameters.Add("@TppID", ClientId, DbType.String);
            var result = await _datasharingDbConnection.QueryAsync<BeneficiariesResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveBeneficiariesDataSearchByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetBeneficiariesDataSearchByIdAsync");
            return Enumerable.Empty<BeneficiariesResponse>();
        }
    }

}
