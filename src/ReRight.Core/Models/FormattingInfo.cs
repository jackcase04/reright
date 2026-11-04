using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using ReRight.Core.Enums;

namespace ReRight.Core.Models
{
    public class FormattingInfo
    {
        // Leave this commented for now
        // public bool PortionMarking { get; set; }
        [JsonProperty("acronym")]
        public string Acronym { get; set; } = string.Empty;

        [JsonProperty("dodComponent")]
        public string DodComponent { get; set; } = string.Empty;

        [JsonProperty("officeSendingDoc")]
        public List<string> OfficeSendingDoc { get; set; } = new List<string>();

        [JsonProperty("cuiCategories")]
        public List<CuiCategory> CuiCategories { get; set; } = new List<CuiCategory>();

        /* Assume it will be up to the form implementor to initialize and populate the below fields,
        since they are mutually exclusive and specific to the specific FormattingInfo
        Then it will be up to the parser to parse them and check for null,
        unless we can think of a better implementation */


        // LimitedDissemination fields (all optional/nullable)
        [JsonProperty("limitedDissemCategory")]
        public LimitedDissemCategory? LimitedDissemCategory { get; set; } = null;

        [JsonProperty("organizationsAuthorized")]
        public List<string> OrganizationsAuthorized { get; set; } = null;

        [JsonProperty("countryCodes")]
        public List<CountryCode> CountryCodes { get; set; } = null;

        // Distribution Statement fields (all optional/nullable)
        [JsonProperty("distributionStatementType")]
        public DistributionStatementType? DistributionStatementType { get; set; } = null;

        [JsonProperty("distributionReason")]
        public string DistributionReason { get; set; } = null;

        [JsonProperty("dateOfDetermination")]
        public DateTime? DateOfDetermination { get; set; } = null;

        [JsonProperty("controllingDoDOffice")]
        public string ControllingDoDOffice { get; set; } = null;

        [JsonProperty("pointOfContact")]
        public string PointOfContact { get; set; } = string.Empty;

        public string ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.None, new StringEnumConverter());
        }

        public static FormattingInfo FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new FormattingInfo();
            }

            return JsonConvert.DeserializeObject<FormattingInfo>(json, new StringEnumConverter()) ?? new FormattingInfo();
        }
    }
}