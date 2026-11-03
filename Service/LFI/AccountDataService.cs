using DataSharing_API.Helper;
using DataSharing_API.IService.LFI;
using ServiceInitiationApi.Custom;

namespace DataSharing_API.Service.LFI;

public class AccountDataService : IAccountDataService
{
    private readonly IDatasharingDbConnection _datasharingDbConnection;
    private readonly IConsentDbConnection _consentDbConnection;
    private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
    private readonly ConsentDataHelper _consentDataHelper;
    private readonly DataSharingLogger _logger;
    public AccountDataService(IDatasharingDbConnection datasharingDbConnection,
            IConsentDbConnection consentDbConnection, IOptions<StoredProcedureParams> storedProcedureParams, DataSharingLogger logger, ConsentDataHelper consentDataHelper)
    {
        _datasharingDbConnection = datasharingDbConnection;
        _consentDbConnection = consentDbConnection;
        _storedProcedureParams = storedProcedureParams;
        _logger = logger;
        _consentDataHelper = consentDataHelper;
    }
    public async Task<IEnumerable<AccountDataResponse>> GetAccountDataListAsync(string accountType)
    {
        _logger.Info("Start GetAccountDataListAsync");

        try
        {
            var consentRecords = await _consentDataHelper.GetConsentRecordsAsync(accountType);

            if (!consentRecords.Any())
                return Enumerable.Empty<AccountDataResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<AccountDataResponse>();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            var datasharingSp = _storedProcedureParams.Value
                .dataSharingSPParams?.RetrieveAccountData;

            var datasharingRecords = (await _datasharingDbConnection.QueryAsync<AccountDataResponse>(
                datasharingSp,
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            MapConsentRecords(datasharingRecords, consentRecords);

            return datasharingRecords;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetAccountDataListAsync");
            return Enumerable.Empty<AccountDataResponse>();

        }
    }

    public async Task<AccountDataResponse?> GetAccountDataByRefIdAsync(string CorrelationId)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("CorrelationId", CorrelationId, DbType.String);

            var result = await _datasharingDbConnection.QueryFirstOrDefaultAsync<AccountDataResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveAccountDataByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetAccountDataByRefIdAsync");
            return null;
        }
    }
    public async Task<IEnumerable<AccountDataResponse>> GetAccountDataSearchByIdAsync(string Fromdate, string Todate, string ConsentId, string AccountId, string Type, string? Accountstatus, string? OrganizationId, string? ClientId, string AccountType)
    {
        try
        {

            var consentRecords = await _consentDataHelper.GetConsentRecordsAsync(AccountType);

            if (!consentRecords.Any())
                return Enumerable.Empty<AccountDataResponse>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<AccountDataResponse>();

            var parameters = new DynamicParameters();

            parameters.Add("@ConsentIds", table.AsTableValuedParameter("dbo.ConsentIdTableType"));
            parameters.Add("Fromdate", Fromdate, DbType.String);
            parameters.Add("Todate", Todate, DbType.String);
            parameters.Add("ConsentId", ConsentId, DbType.String);
            parameters.Add("AccountId", AccountId, DbType.String);
            parameters.Add("Type", Type, DbType.String);
            parameters.Add("@Status", Accountstatus, DbType.String);
            parameters.Add("@TppName", OrganizationId, DbType.String);
            parameters.Add("@TppID", ClientId, DbType.String);
            parameters.Add("AccountType", AccountType, DbType.String);

            var datasharingRecords = (await _datasharingDbConnection.QueryAsync<AccountDataResponse>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveAccountDataSearchByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            MapConsentRecords(datasharingRecords, consentRecords);

            return datasharingRecords;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetAccountDataSearchByIdAsync");
            return null;
        }
    }

    #region Private Consent Methods

    private static void MapConsentRecords(
    List<AccountDataResponse> datasharingRecords,
    List<LfiAccountConsentSummary> consentRecords)
    {
        var consentDictionary = consentRecords
            .Where(x => !string.IsNullOrWhiteSpace(x.ConsentId))
            .GroupBy(x => x.ConsentId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                x => x.Key,
                x => x.First(),
                StringComparer.OrdinalIgnoreCase);

        foreach (var account in datasharingRecords)
        {
            if (!string.IsNullOrWhiteSpace(account.ConsentId) &&
                consentDictionary.TryGetValue(account.ConsentId, out var consent))
            {
                account.AccountType = consent.AccountType;
                account.AccountSubType ??= consent.AccountSubType;
                account.TppName ??= consent.TppName;
                account.TppId ??= consent.TppId;
                account.Status ??= consent.Status;
            }
        }
    }

    #endregion
}
