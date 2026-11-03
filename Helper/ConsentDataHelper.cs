using ServiceInitiationApi.Custom;

namespace DataSharing_API.Helper
{
    public class ConsentDataHelper
    {
        private readonly IConsentDbConnection _consentDbConnection;
        private readonly IOptions<StoredProcedureParams> _storedProcedureParams;

        public ConsentDataHelper(
            IConsentDbConnection consentDbConnection,
            IOptions<StoredProcedureParams> storedProcedureParams)
        {
            _consentDbConnection = consentDbConnection;
            _storedProcedureParams = storedProcedureParams;
        }

        // Accounts , Customer , Transactions
        public async Task<List<LfiAccountConsentSummary>> GetConsentRecordsAsync(string accountType)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AccountType", accountType, DbType.String);

            var sp = _storedProcedureParams.Value.consentManagementSPParams?.RetrieveConsentData;

            if (string.IsNullOrWhiteSpace(sp))
                throw new InvalidOperationException(
                    "RetrieveAccountData stored procedure is not configured.");

            return (await _consentDbConnection.QueryAsync<LfiAccountConsentSummary>(
                sp,
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();
        }


        public async Task<List<LfiAccountConsentSummary>> GetDatasharingConsentRecordsAsync()
        {
            var sp = _storedProcedureParams.Value.consentManagementSPParams?.RetrieveDatasharingConsentsData;

            if (string.IsNullOrWhiteSpace(sp))
                throw new InvalidOperationException(
                    "RetrieveDatasharingConsentsData stored procedure is not configured.");
            return (await _consentDbConnection.QueryAsync<LfiAccountConsentSummary>(
                sp,
                commandType: CommandType.StoredProcedure
            )).ToList();
        }

        public static DataTable CreateConsentIdTable(
        IEnumerable<LfiAccountConsentSummary> consentRecords)
        {
            var table = new DataTable();
            table.Columns.Add("ConsentId", typeof(string));

            foreach (var consentId in consentRecords
                .Where(x => !string.IsNullOrWhiteSpace(x.ConsentId))
                .Select(x => x.ConsentId)
                .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                table.Rows.Add(consentId);
            }

            return table;
        }
    }
}
