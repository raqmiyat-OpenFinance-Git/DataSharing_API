using DataSharing_API.Helper;
using DataSharing_API.IService.LFI;
using ServiceInitiationApi.Custom;

namespace DataSharing_API.Service.LFI;

public class CustomerDataService : ICustomerDataService
{
    private IDbConnection _datasharingDbConnection;
    private readonly IConsentDbConnection _consentDbConnection;
    private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
    private readonly DataSharingLogger _logger;
    private readonly ConsentDataHelper _consentDataHelper;
    public CustomerDataService(IDatasharingDbConnection datasharingDbConnection,
            IConsentDbConnection consentDbConnection, IOptions<StoredProcedureParams> storedProcedureParams, DataSharingLogger logger, ConsentDataHelper consentDataHelper)
    {
        _datasharingDbConnection = datasharingDbConnection;
        _consentDbConnection = consentDbConnection;
        _storedProcedureParams = storedProcedureParams;
        _logger = logger;
        _consentDataHelper = consentDataHelper;
    }
    public async Task<IEnumerable<CustomerDataResponse>> GetCustomerDataListAsync(string CustomerCategory)
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetConsentRecordsAsync(CustomerCategory);

            if (!consentRecords.Any())
                return Enumerable.Empty<CustomerDataResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<CustomerDataResponse>();

            var parameters = new DynamicParameters();

            //parameters.Add("CustomerCategory", CustomerCategory, DbType.String);
            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            var result = (await _datasharingDbConnection.QueryAsync<CustomerDataResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveCustomerData!, parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            MapConsentRecords(result, consentRecords);

            return result.ToList();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetCustomerDataListAsync");

            return Enumerable.Empty<CustomerDataResponse>();
        }
    }

    public async Task<CustomerDataResponse?> GetCustomerDataByRefIdAsync(string CorrelationId)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("CorrelationId", CorrelationId, DbType.String);

            var result = await _datasharingDbConnection.QueryFirstOrDefaultAsync<CustomerDataResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveCustomerDataByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetCustomerDataByRefIdAsync");
            return null;
        }
    }
    public async Task<IEnumerable<CustomerDataResponse>> GetCustomerDataSearchByIdAsync(string Fromdate, string Todate, string ConsentId, string Type, string CustomerId, string Customernbr, string Customername,
        string Customerstatus
        , string OrganizationId, string ClientId, string CustomerCategory)
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetConsentRecordsAsync(CustomerCategory);

            if (!consentRecords.Any())
                return Enumerable.Empty<CustomerDataResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<CustomerDataResponse>();

            var parameters = new DynamicParameters();

            parameters.Add("@ConsentIds", table.AsTableValuedParameter("dbo.ConsentIdTableType"));
            parameters.Add("Fromdate", Fromdate, DbType.String);
            parameters.Add("Todate", Todate, DbType.String);
            parameters.Add("ConsentId", ConsentId, DbType.String);
            parameters.Add("Type", Type, DbType.String);
            parameters.Add("CustomerId", CustomerId, DbType.String);
            parameters.Add("CustomerName", Customername, DbType.String);
            parameters.Add("CustomerNbr", Customernbr, DbType.String);
            parameters.Add("CustomerStatus", Customerstatus, DbType.String);
            parameters.Add("OrganizationId", OrganizationId, DbType.String);
            parameters.Add("ClientId", ClientId, DbType.String);
            parameters.Add("CustomerCategory", CustomerCategory, DbType.String);
            var result = (await _datasharingDbConnection.QueryAsync<CustomerDataResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveCustomerDataSearchByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            MapConsentRecords(result, consentRecords);

            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetCustomerDataSearchByIdAsync");
            return null;
        }
    }

    #region Private Consent Methods

    private static void MapConsentRecords(
    List<CustomerDataResponse> customerRecords,
    List<LfiAccountConsentSummary> consentRecords)
    {
        var consentDictionary = consentRecords
            .Where(x => !string.IsNullOrWhiteSpace(x.ConsentId))
            .GroupBy(x => x.ConsentId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                x => x.Key,
                x => x.First(),
                StringComparer.OrdinalIgnoreCase);

        foreach (var customer in customerRecords)
        {
            if (!string.IsNullOrWhiteSpace(customer.ConsentId) &&
                consentDictionary.TryGetValue(customer.ConsentId, out var consent))
            {
                customer.CustomerCategory = consent.AccountType;
                customer.Status ??= consent.Status;
            }
        }
    }

    #endregion

}
