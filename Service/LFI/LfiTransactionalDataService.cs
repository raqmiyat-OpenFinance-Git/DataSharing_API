using DataSharing_API.Helper;
using DataSharing_API.IService.LFI;
using ServiceInitiationApi.Custom;

namespace DataSharing_API.Service.LFI;

public class LfiTransactionalDataService : ILfiTransactionalDataService
{
    private readonly IDatasharingDbConnection _datasharingDbConnection;
    private readonly IConsentDbConnection _consentDbConnection;
    private readonly IOptions<StoredProcedureParams> _storedProcedureParams;
    private readonly DataSharingLogger _logger;
    private readonly ConsentDataHelper _consentDataHelper;
    public LfiTransactionalDataService(IDatasharingDbConnection datasharingDbConnection,
            IConsentDbConnection consentDbConnection, IOptions<StoredProcedureParams> storedProcedureParams, DataSharingLogger logger, ConsentDataHelper consentDataHelper)
    {
        _datasharingDbConnection = datasharingDbConnection;
        _consentDbConnection = consentDbConnection;
        _storedProcedureParams = storedProcedureParams;
        _logger = logger;
        _consentDataHelper = consentDataHelper;
    }


    public async Task<IEnumerable<LfiTransactionalData>> GetTransactionalDataListAsync(string paymentCategory)
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetConsentRecordsAsync(paymentCategory);

            if (!consentRecords.Any())
                return Enumerable.Empty<LfiTransactionalData>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<LfiTransactionalData>();

            var parameters = new DynamicParameters();
            parameters.Add(
                "@ConsentIds",
                table.AsTableValuedParameter("dbo.ConsentIdTableType")
            );

            var result = (await _datasharingDbConnection.QueryAsync<LfiTransactionalData>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveLfiTransactionalData!,
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            MapConsentRecords(result, consentRecords);

            return result.ToList();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetTransactionalDataListAsync");
            return Enumerable.Empty<LfiTransactionalData>();
        }
    }

    public async Task<LfiTransactionalData> GetTransactionalDataByRefIdAsync(long requestId)
    {
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("RequestId", requestId, DbType.Int64);

            var result = await _datasharingDbConnection.QueryFirstOrDefaultAsync<LfiTransactionalData>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveLfiTransactionalDataByRefId!,
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetTransactionalDataByRefIdAsync");
            return null;
        }
    }

    public async Task<IEnumerable<LfiTransactionalData>> GetTransactionalDataSearchByIdAsync(string? fromdate, string? toDate, string? consentId, string? accountId, string? currentStatus, string? paymentCategory, string? OrganizationId, string? ClientId, string? PaymentTransactionId)
    {
        try
        {
            var consentRecords = await _consentDataHelper.GetConsentRecordsAsync(paymentCategory);

            if (!consentRecords.Any())
                return Enumerable.Empty<LfiTransactionalData>();

            var table = ConsentDataHelper.CreateConsentIdTable(consentRecords);

            if (table.Rows.Count == 0)
                return Enumerable.Empty<LfiTransactionalData>();

            var parameters = new DynamicParameters();

            parameters.Add("@ConsentIds", table.AsTableValuedParameter("dbo.ConsentIdTableType"));
            parameters.Add("FromDate", fromdate, DbType.String);
            parameters.Add("ToDate", toDate, DbType.String);
            parameters.Add("ConsentId", consentId, DbType.String);
            parameters.Add("AccountId", accountId, DbType.String);
            parameters.Add("CurrentStatus", currentStatus, DbType.String);
            parameters.Add("PaymentCategory", paymentCategory, DbType.String);
            parameters.Add("TppOrganizationId", OrganizationId, DbType.String);
            parameters.Add("TppClientId", ClientId, DbType.String);
            parameters.Add("PaymentTransactionId", PaymentTransactionId, DbType.String);
            var result = (await _datasharingDbConnection.QueryAsync<LfiTransactionalData>(
                _storedProcedureParams.Value.dataSharingSPParams!.RetrieveLfiTransactionalDataSearch!,
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            MapConsentRecords(result, consentRecords);
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error Occurred in GetTransactionalDataSearchByIdAsync");
            return null;
        }
    }

    #region Private Consent Methods

    private static void MapConsentRecords(
    List<LfiTransactionalData> transactionalRecords,
    List<LfiAccountConsentSummary> consentRecords)
    {
        var consentDictionary = consentRecords
            .Where(x => !string.IsNullOrWhiteSpace(x.ConsentId))
            .GroupBy(x => x.ConsentId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                x => x.Key,
                x => x.First(),
                StringComparer.OrdinalIgnoreCase);

        foreach (var transaction in transactionalRecords)
        {
            if (!string.IsNullOrWhiteSpace(transaction.O3ConsentId) &&
                consentDictionary.TryGetValue(transaction.O3ConsentId, out var consent))
            {
                //account.AccountType = consent.AccountType;
                //account.AccountSubType ??= consent.AccountSubType;
                //account.TppName ??= consent.TppName;
                //account.TppId ??= consent.TppId;
                transaction.Status ??= consent.Status;
            }
        }
    }

    #endregion
}
