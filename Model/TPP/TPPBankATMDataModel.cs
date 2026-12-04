using System;
using System.Collections.Generic;

namespace DataSharing_API.Model.TPP
{
    public class TPPBankATMDataModel
    {
        public List<TPPBankATMData>? Data { get; set; }

        public TPPBankATMData? bankATMData { get; set; }
    }

    public class TPPBankATMData
    {
        // Request Information
        public Guid CorrelationId { get; set; }
        public string? Status { get; set; }

        // ATM Identification
        public string? LFIId { get; set; }
        public string? LFIBrandId { get; set; }
        public string? ATMId { get; set; }

        // ATM Services
        public string? SupportedLanguages { get; set; }
        public string? Services { get; set; }
        public string? Accessibility { get; set; }
        public bool? IsAccess24Hour { get; set; }

        // Availability
        public string? AvailabilityStatus { get; set; }
        public string? OperatingHours { get; set; }
        public string? OperatingDays { get; set; }
        public string? OpenTime { get; set; }
        public string? CloseTime { get; set; }

        // Supported Currencies
        public string? SupportedCurrencies { get; set; }

        // Minimum Amount
        public decimal? MinimumPossibleAmount { get; set; }
        public string? MinimumPossibleCurrency { get; set; }

        // Maximum Amount
        public decimal? MaximumPossibleAmount { get; set; }
        public string? MaximumPossibleCurrency { get; set; }

        // Notes
        public string? Notes { get; set; }

        // Branch Details
        public string? BranchSchemeName { get; set; }
        public string? BranchIdentification { get; set; }

        // Location Details
        public string? LocationCategory { get; set; }
        public string? SiteIdentification { get; set; }
        public string? SiteName { get; set; }

        // Postal Address
        public string? AddressType { get; set; }
        public string? AddressLine { get; set; }
        public string? BuildingNumber { get; set; }
        public string? BuildingName { get; set; }
        public string? Floor { get; set; }
        public string? StreetName { get; set; }
        public string? DistrictName { get; set; }
        public string? PostBox { get; set; }
        public string? TownName { get; set; }
        public string? CountrySubDivision { get; set; }
        public string? Country { get; set; }

        // Geolocation
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        // Links
        public string? FeesUri { get; set; }

        // ATM Fee Details
        public string? ATMFeeType { get; set; }
        public decimal? ATMFeeAmount { get; set; }
        public string? ATMFeeCurrency { get; set; }
        public decimal? ATMFeePercentage { get; set; }
        public string? ApplicableNetworks { get; set; }
        public string? ATMFeeConditions { get; set; }

        // Metadata
        public DateTime? LastUpdatedDateTime { get; set; }
        public int? TotalRecords { get; set; }

        // History
        public DateTime Fromdate { get; set; }
        public DateTime Todate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? RequestCreatedOn { get; set; }
        public DateTime? ResponseCreatedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

        // Full ATM Response
        public string? ResponseJson { get; set; }
    }
}