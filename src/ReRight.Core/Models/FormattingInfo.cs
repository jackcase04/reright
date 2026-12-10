using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using ReRight.Core.Enums;

namespace ReRight.Core.Models
{
    public class FormattingInfo
    {
        [JsonProperty("acronym")]
        public string Acronym { get; set; } = string.Empty;

        [JsonProperty("dodComponent")]
        public string DodComponent { get; set; } = string.Empty;

        [JsonProperty("officeSendingDoc")]
        public List<string> OfficeSendingDoc { get; set; } = new List<string>();

        [JsonProperty("cuiCategories")]
        public List<CuiCategory> CuiCategories { get; set; } = new List<CuiCategory>();

        [JsonProperty("limitedDissemCategory")]
        public LimitedDissemCategory? LimitedDissemCategory { get; set; }

        [JsonProperty("organizationsAuthorized")]
        public List<string> OrganizationsAuthorized { get; set; }

        [JsonProperty("countryCodes")]
        public List<CountryCode> CountryCodes { get; set; }

        [JsonProperty("distributionStatementType")]
        public DistributionStatementType? DistributionStatementType { get; set; }

        [JsonProperty("distributionReason")]
        public string DistributionReason { get; set; }

        [JsonProperty("dateOfDetermination")]
        public DateTime? DateOfDetermination { get; set; }

        [JsonProperty("controllingDoDOffice")]
        public string ControllingDoDOffice { get; set; }

        [JsonProperty("pointOfContact")]
        public string POC { get; set; } = string.Empty;

        [JsonIgnore]
        public string PointOfContact
        {
            get { return POC; }
            set { POC = value; }
        }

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