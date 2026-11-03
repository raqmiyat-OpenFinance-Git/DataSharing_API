namespace DataSharing_API.Model.LFI
{
    public class LfiAccountConsentSummary
    {
       
            public string? TppName { get; set; }

            public string? TppId { get; set; }

            public string? ConsentId { get; set; }

            public string? BaseConsentId { get; set; }

            public Guid CorrelationId { get; set; }

            public string? AccountType { get; set; }

            public string? AccountSubType { get; set; }

            public string? Status { get; set; }

            public DateTime? CreatedOn { get; set; }

            public DateTime? ModifiedOn { get; set; }
        
    }
}
