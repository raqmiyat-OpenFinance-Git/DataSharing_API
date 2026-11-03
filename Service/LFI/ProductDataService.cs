using DataSharing_API.Helper;
using DataSharing_API.IService.LFI;
using ServiceInitiationApi.Custom;

namespace DataSharing_API.Service.LFI;

public class ProductDataService : IProductDataService
{
    private readonly IDatasharingDbConnection _datasharingDbConnection;
    private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
    private readonly ConsentDataHelper _consentDataHelper;
    private readonly DataSharingLogger _logger;

    public ProductDataService(
        IDatasharingDbConnection datasharingDbConnection,
        IOptions<StoredProcedureParams> storedProcedureParams,
        ConsentDataHelper consentDataHelper,
        DataSharingLogger logger)
    {
        _datasharingDbConnection = datasharingDbConnection;
        _storedProcedureParams = storedProcedureParams;
        _consentDataHelper = consentDataHelper;
        _logger = logger;
    }
    public async Task<IEnumerable<ProductResponse>> GetProductDataListAsync()
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<ProductResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<ProductResponse>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            var result = await _datasharingDbConnection.QueryAsync<ProductResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveProductData!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetProductDataListAsync");
            return Enumerable.Empty<ProductResponse>();
        }
    }
    public async Task<ProductResponse?> GetProductDataByRefIdAsync(long RequestId)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("RequestId", RequestId, DbType.Int64);

            var result = await _datasharingDbConnection.QueryFirstOrDefaultAsync<ProductResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveProductDataByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetProductDataByRefIdAsync");
            return null;
        }
    }

    public async Task<IEnumerable<ProductResponse>> GetProductDataSearchByIdAsync(
        string Fromdate,
        string Todate,
        string ConsentId,
        string AccountId,
        string Type,
        string Status,
        string OrganizationId,
        string ClientId,
        string ChargeAmount)
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetDatasharingConsentRecordsAsync();

            if (!consentRecords.Any())
                return Enumerable.Empty<ProductResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<ProductResponse>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            parameters.Add("Fromdate", Fromdate, DbType.String);
            parameters.Add("Todate", Todate, DbType.String);
            parameters.Add("ConsentId", ConsentId, DbType.String);
            parameters.Add("AccountId", AccountId, DbType.String);
            parameters.Add("TppName", OrganizationId, DbType.String);
            parameters.Add("TppID", ClientId, DbType.String);
            parameters.Add("Status", Status, DbType.String);
            parameters.Add("ChargeAmount", ChargeAmount, DbType.String);

            var result = await _datasharingDbConnection.QueryAsync<ProductResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveProductDataSearchByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetProductDataSearchByIdAsync");
            return Enumerable.Empty<ProductResponse>();
        }
    }

}
