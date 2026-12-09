// Copyright 2026 Google LLC
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     https://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

// Generated code. DO NOT EDIT!

#pragma warning disable CS8981
using gaav = Google.Ads.AdManager.V1;
using gax = Google.Api.Gax;
using sys = System;

namespace Google.Ads.AdManager.V1
{
    /// <summary>Resource name for the <c>PricingRule</c> resource.</summary>
    public sealed partial class PricingRuleName : gax::IResourceName, sys::IEquatable<PricingRuleName>
    {
        /// <summary>The possible contents of <see cref="PricingRuleName"/>.</summary>
        public enum ResourceNameType
        {
            /// <summary>An unparsed resource name.</summary>
            Unparsed = 0,

            /// <summary>
            /// A resource name with pattern <c>networks/{network_code}/pricingRules/{pricing_rule}</c>.
            /// </summary>
            NetworkCodePricingRule = 1,
        }

        private static gax::PathTemplate s_networkCodePricingRule = new gax::PathTemplate("networks/{network_code}/pricingRules/{pricing_rule}");

        /// <summary>Creates a <see cref="PricingRuleName"/> containing an unparsed resource name.</summary>
        /// <param name="unparsedResourceName">The unparsed resource name. Must not be <c>null</c>.</param>
        /// <returns>
        /// A new instance of <see cref="PricingRuleName"/> containing the provided
        /// <paramref name="unparsedResourceName"/>.
        /// </returns>
        public static PricingRuleName FromUnparsed(gax::UnparsedResourceName unparsedResourceName) =>
            new PricingRuleName(ResourceNameType.Unparsed, gax::GaxPreconditions.CheckNotNull(unparsedResourceName, nameof(unparsedResourceName)));

        /// <summary>
        /// Creates a <see cref="PricingRuleName"/> with the pattern
        /// <c>networks/{network_code}/pricingRules/{pricing_rule}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="pricingRuleId">The <c>PricingRule</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>A new instance of <see cref="PricingRuleName"/> constructed from the provided ids.</returns>
        public static PricingRuleName FromNetworkCodePricingRule(string networkCodeId, string pricingRuleId) =>
            new PricingRuleName(ResourceNameType.NetworkCodePricingRule, networkCodeId: gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), pricingRuleId: gax::GaxPreconditions.CheckNotNullOrEmpty(pricingRuleId, nameof(pricingRuleId)));

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="PricingRuleName"/> with pattern
        /// <c>networks/{network_code}/pricingRules/{pricing_rule}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="pricingRuleId">The <c>PricingRule</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="PricingRuleName"/> with pattern
        /// <c>networks/{network_code}/pricingRules/{pricing_rule}</c>.
        /// </returns>
        public static string Format(string networkCodeId, string pricingRuleId) =>
            FormatNetworkCodePricingRule(networkCodeId, pricingRuleId);

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="PricingRuleName"/> with pattern
        /// <c>networks/{network_code}/pricingRules/{pricing_rule}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="pricingRuleId">The <c>PricingRule</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="PricingRuleName"/> with pattern
        /// <c>networks/{network_code}/pricingRules/{pricing_rule}</c>.
        /// </returns>
        public static string FormatNetworkCodePricingRule(string networkCodeId, string pricingRuleId) =>
            s_networkCodePricingRule.Expand(gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), gax::GaxPreconditions.CheckNotNullOrEmpty(pricingRuleId, nameof(pricingRuleId)));

        /// <summary>Parses the given resource name string into a new <see cref="PricingRuleName"/> instance.</summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>networks/{network_code}/pricingRules/{pricing_rule}</c></description></item>
        /// </list>
        /// </remarks>
        /// <param name="pricingRuleName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <returns>The parsed <see cref="PricingRuleName"/> if successful.</returns>
        public static PricingRuleName Parse(string pricingRuleName) => Parse(pricingRuleName, false);

        /// <summary>
        /// Parses the given resource name string into a new <see cref="PricingRuleName"/> instance; optionally allowing
        /// an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>networks/{network_code}/pricingRules/{pricing_rule}</c></description></item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="pricingRuleName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <returns>The parsed <see cref="PricingRuleName"/> if successful.</returns>
        public static PricingRuleName Parse(string pricingRuleName, bool allowUnparsed) =>
            TryParse(pricingRuleName, allowUnparsed, out PricingRuleName result) ? result : throw new sys::ArgumentException("The given resource-name matches no pattern.");

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="PricingRuleName"/> instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>networks/{network_code}/pricingRules/{pricing_rule}</c></description></item>
        /// </list>
        /// </remarks>
        /// <param name="pricingRuleName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="PricingRuleName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string pricingRuleName, out PricingRuleName result) =>
            TryParse(pricingRuleName, false, out result);

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="PricingRuleName"/> instance; optionally
        /// allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>networks/{network_code}/pricingRules/{pricing_rule}</c></description></item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="pricingRuleName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="PricingRuleName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string pricingRuleName, bool allowUnparsed, out PricingRuleName result)
        {
            gax::GaxPreconditions.CheckNotNull(pricingRuleName, nameof(pricingRuleName));
            gax::TemplatedResourceName resourceName;
            if (s_networkCodePricingRule.TryParseName(pricingRuleName, out resourceName))
            {
                result = FromNetworkCodePricingRule(resourceName[0], resourceName[1]);
                return true;
            }
            if (allowUnparsed)
            {
                if (gax::UnparsedResourceName.TryParse(pricingRuleName, out gax::UnparsedResourceName unparsedResourceName))
                {
                    result = FromUnparsed(unparsedResourceName);
                    return true;
                }
            }
            result = null;
            return false;
        }

        private PricingRuleName(ResourceNameType type, gax::UnparsedResourceName unparsedResourceName = null, string networkCodeId = null, string pricingRuleId = null)
        {
            Type = type;
            UnparsedResource = unparsedResourceName;
            NetworkCodeId = networkCodeId;
            PricingRuleId = pricingRuleId;
        }

        /// <summary>
        /// Constructs a new instance of a <see cref="PricingRuleName"/> class from the component parts of pattern
        /// <c>networks/{network_code}/pricingRules/{pricing_rule}</c>
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="pricingRuleId">The <c>PricingRule</c> ID. Must not be <c>null</c> or empty.</param>
        public PricingRuleName(string networkCodeId, string pricingRuleId) : this(ResourceNameType.NetworkCodePricingRule, networkCodeId: gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), pricingRuleId: gax::GaxPreconditions.CheckNotNullOrEmpty(pricingRuleId, nameof(pricingRuleId)))
        {
        }

        /// <summary>The <see cref="ResourceNameType"/> of the contained resource name.</summary>
        public ResourceNameType Type { get; }

        /// <summary>
        /// The contained <see cref="gax::UnparsedResourceName"/>. Only non-<c>null</c> if this instance contains an
        /// unparsed resource name.
        /// </summary>
        public gax::UnparsedResourceName UnparsedResource { get; }

        /// <summary>
        /// The <c>NetworkCode</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string NetworkCodeId { get; }

        /// <summary>
        /// The <c>PricingRule</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string PricingRuleId { get; }

        /// <summary>Whether this instance contains a resource name with a known pattern.</summary>
        public bool IsKnownPattern => Type != ResourceNameType.Unparsed;

        /// <summary>The string representation of the resource name.</summary>
        /// <returns>The string representation of the resource name.</returns>
        public override string ToString()
        {
            switch (Type)
            {
                case ResourceNameType.Unparsed: return UnparsedResource.ToString();
                case ResourceNameType.NetworkCodePricingRule: return s_networkCodePricingRule.Expand(NetworkCodeId, PricingRuleId);
                default: throw new sys::InvalidOperationException("Unrecognized resource-type.");
            }
        }

        /// <summary>Returns a hash code for this resource name.</summary>
        public override int GetHashCode() => ToString().GetHashCode();

        /// <inheritdoc/>
        public override bool Equals(object obj) => Equals(obj as PricingRuleName);

        /// <inheritdoc/>
        public bool Equals(PricingRuleName other) => ToString() == other?.ToString();

        /// <summary>Determines whether two specified resource names have the same value.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is the same as the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator ==(PricingRuleName a, PricingRuleName b) => ReferenceEquals(a, b) || (a?.Equals(b) ?? false);

        /// <summary>Determines whether two specified resource names have different values.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is different from the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator !=(PricingRuleName a, PricingRuleName b) => !(a == b);
    }

    public partial class PricingRule
    {
        /// <summary>
        /// <see cref="gaav::PricingRuleName"/>-typed view over the <see cref="Name"/> resource name property.
        /// </summary>
        public gaav::PricingRuleName PricingRuleName
        {
            get => string.IsNullOrEmpty(Name) ? null : gaav::PricingRuleName.Parse(Name, allowUnparsed: true);
            set => Name = value?.ToString() ?? "";
        }
    }

    public partial class PricingRuleCategorySelector
    {
        /// <summary>
        /// <see cref="AdCategoryName"/>-typed view over the <see cref="SensitiveCategories"/> resource name property.
        /// </summary>
        public gax::ResourceNameList<AdCategoryName> SensitiveCategoriesAsAdCategoryNames
        {
            get => new gax::ResourceNameList<AdCategoryName>(SensitiveCategories, s => string.IsNullOrEmpty(s) ? null : AdCategoryName.Parse(s, allowUnparsed: true));
        }

        /// <summary>
        /// <see cref="AdCategoryName"/>-typed view over the <see cref="GeneralCategories"/> resource name property.
        /// </summary>
        public gax::ResourceNameList<AdCategoryName> GeneralCategoriesAsAdCategoryNames
        {
            get => new gax::ResourceNameList<AdCategoryName>(GeneralCategories, s => string.IsNullOrEmpty(s) ? null : AdCategoryName.Parse(s, allowUnparsed: true));
        }
    }

    public partial class PricingRuleDemandChannelBidderSet
    {
        /// <summary>
        /// <see cref="BidderName"/>-typed view over the <see cref="Bidders"/> resource name property.
        /// </summary>
        public gax::ResourceNameList<BidderName> BiddersAsBidderNames
        {
            get => new gax::ResourceNameList<BidderName>(Bidders, s => string.IsNullOrEmpty(s) ? null : BidderName.Parse(s, allowUnparsed: true));
        }
    }
}
