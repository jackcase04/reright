using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ReRight.Core.Enums;

namespace ReRight.Core.Models
{
    public class FormattingInfo : IEquatable<FormattingInfo>
    {
        // Leave this commented for now
        // public bool PortionMarking { get; set; }
        [JsonRequired]
        public string Acronym { get; set; } = string.Empty;
        [JsonRequired]
        public List<string> OfficeSendingDoc { get; set; } = new List<string>();
        [JsonRequired]
        public List<CuiCategory> CuiCategories { get; set; } = new List<CuiCategory>();

        /* Assume it will be up to the form implementor to initialize and populate the below fields,
        since they are mutually exclusive and specific to the specific FormattingInfo
        Then it will be up to the parser to parse them and check for null,
        unless we can think of a better implementation */

        // LimitedDissemination fields (all optional/nullable)
        [JsonRequired]
        public LimitedDissemCategory? LimitedDissemCategory { get; set; } = null;
        [JsonRequired]
        public List<string> OrganizationsAuthorized { get; set; } = null;
        [JsonRequired]
        public List<CountryCode> CountryCodes { get; set; } = null;

        // Distribution Statement fields (all optional/nullable)
        [JsonRequired]
        public DistributionStatementType? DistributionStatementType { get; set; } = null;
        [JsonRequired]
        public string DistributionReason { get; set; } = null;
        [JsonRequired]
        public DateTime? DateOfDetermination { get; set; } = null;
        [JsonRequired]
        public string ControllingDoDOffice { get; set; } = null;

        // POC field
        public string POC { get; set; }

        public bool Equals(FormattingInfo other)
        {
            if (other == null)
            {
                return false;
            }

            if (object.ReferenceEquals(this, other))
            {
                return true;
            }

            return string.Equals(Acronym, other.Acronym, StringComparison.Ordinal)
                && ListsEqual(OfficeSendingDoc, other.OfficeSendingDoc)
                && ListsEqual(CuiCategories, other.CuiCategories)
                && LimitedDissemCategory == other.LimitedDissemCategory
                && ListsEqual(OrganizationsAuthorized, other.OrganizationsAuthorized)
                && ListsEqual(CountryCodes, other.CountryCodes)
                && DistributionStatementType == other.DistributionStatementType
                && string.Equals(DistributionReason, other.DistributionReason, StringComparison.Ordinal)
                && DateOfDetermination == other.DateOfDetermination
                && string.Equals(ControllingDoDOffice, other.ControllingDoDOffice, StringComparison.Ordinal)
                && string.Equals(POC, other.POC, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as FormattingInfo);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + (Acronym != null ? Acronym.GetHashCode() : 0);
                hash = hash * 31 + GetUnorderedListHashCode(OfficeSendingDoc);
                hash = hash * 31 + GetUnorderedListHashCode(CuiCategories);
                hash = hash * 31 + LimitedDissemCategory.GetHashCode();
                hash = hash * 31 + GetUnorderedListHashCode(OrganizationsAuthorized);
                hash = hash * 31 + GetUnorderedListHashCode(CountryCodes);
                hash = hash * 31 + DistributionStatementType.GetHashCode();
                hash = hash * 31 + (DistributionReason != null ? DistributionReason.GetHashCode() : 0);
                hash = hash * 31 + DateOfDetermination.GetHashCode();
                hash = hash * 31 + (ControllingDoDOffice != null ? ControllingDoDOffice.GetHashCode() : 0);
                hash = hash * 31 + (POC != null ? POC.GetHashCode() : 0);
                return hash;
            }
        }

        private static bool ListsEqual<T>(List<T> first, List<T> second)
        {
            if (object.ReferenceEquals(first, second))
            {
                return true;
            }

            if (first == null || second == null)
            {
                return false;
            }

            if (first.Count != second.Count)
            {
                return false;
            }

            if (first.Count == 0)
            {
                return true;
            }

            var counts = new Dictionary<T, int>(first.Count);
            for (int i = 0; i < first.Count; i++)
            {
                T item = first[i];
                int current;
                counts[item] = counts.TryGetValue(item, out current) ? current + 1 : 1;
            }

            for (int i = 0; i < second.Count; i++)
            {
                T item = second[i];
                int current;
                if (!counts.TryGetValue(item, out current) || current == 0)
                {
                    return false;
                }

                counts[item] = current - 1;
            }

            return true;
        }

        private static int GetUnorderedListHashCode<T>(List<T> list)
        {
            if (list == null)
            {
                return 0;
            }

            unchecked
            {
                int hash = 19;
                for (int i = 0; i < list.Count; i++)
                {
                    int itemHash = list[i] != null ? list[i].GetHashCode() : 0;
                    hash += itemHash * 31 + list.Count;
                }

                return hash;
            }
        }
    }
}