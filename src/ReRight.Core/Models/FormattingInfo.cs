using System;
using System.Collections.Generic;
using ReRight.Core.Enums;

namespace ReRight.Core.Models
{
    public class FormattingInfo
    {
        // Leave this commented for now
        // public bool PortionMarking { get; set; }
        public string Acronym { get; set; } = string.Empty;
        public List<string> OfficeSendingDoc { get; set; } = new List<string>();
        public List<CuiCategory> CuiCategories { get; set; } = new List<CuiCategory>();

        /* Assume it will be up to the form implementor to initialize and populate the below fields,
        since they are mutually exclusive and specific to the specific FormattingInfo
        Then it will be up to the parser to parse them and check for null,
        unless we can think of a better implementation */

        // LimitedDissemination fields (all optional/nullable)
        public LimitedDissemCategory? LimitedDissemCategory { get; set; } = null;
        public List<string> OrganizationsAuthorized { get; set; } = null;
        public List<CountryCode> CountryCodes { get; set; } = null;

        // Distribution Statement fields (all optional/nullable)
        public DistributionStatementType? DistributionStatementType { get; set; } = null;
        public string DistributionReason { get; set; } = null;
        public DateTime? DateOfDetermination { get; set; } = null;
        public string ControllingDoDOffice { get; set; } = null;

        //POC field
        public string POC { get; set; }
    }
}