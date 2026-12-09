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
    /// <summary>Resource name for the <c>ProposalLineItem</c> resource.</summary>
    public sealed partial class ProposalLineItemName : gax::IResourceName, sys::IEquatable<ProposalLineItemName>
    {
        /// <summary>The possible contents of <see cref="ProposalLineItemName"/>.</summary>
        public enum ResourceNameType
        {
            /// <summary>An unparsed resource name.</summary>
            Unparsed = 0,

            /// <summary>
            /// A resource name with pattern <c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c>.
            /// </summary>
            NetworkCodeProposalLineItem = 1,
        }

        private static gax::PathTemplate s_networkCodeProposalLineItem = new gax::PathTemplate("networks/{network_code}/proposalLineItems/{proposal_line_item}");

        /// <summary>Creates a <see cref="ProposalLineItemName"/> containing an unparsed resource name.</summary>
        /// <param name="unparsedResourceName">The unparsed resource name. Must not be <c>null</c>.</param>
        /// <returns>
        /// A new instance of <see cref="ProposalLineItemName"/> containing the provided
        /// <paramref name="unparsedResourceName"/>.
        /// </returns>
        public static ProposalLineItemName FromUnparsed(gax::UnparsedResourceName unparsedResourceName) =>
            new ProposalLineItemName(ResourceNameType.Unparsed, gax::GaxPreconditions.CheckNotNull(unparsedResourceName, nameof(unparsedResourceName)));

        /// <summary>
        /// Creates a <see cref="ProposalLineItemName"/> with the pattern
        /// <c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="proposalLineItemId">The <c>ProposalLineItem</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>A new instance of <see cref="ProposalLineItemName"/> constructed from the provided ids.</returns>
        public static ProposalLineItemName FromNetworkCodeProposalLineItem(string networkCodeId, string proposalLineItemId) =>
            new ProposalLineItemName(ResourceNameType.NetworkCodeProposalLineItem, networkCodeId: gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), proposalLineItemId: gax::GaxPreconditions.CheckNotNullOrEmpty(proposalLineItemId, nameof(proposalLineItemId)));

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="ProposalLineItemName"/> with pattern
        /// <c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="proposalLineItemId">The <c>ProposalLineItem</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="ProposalLineItemName"/> with pattern
        /// <c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c>.
        /// </returns>
        public static string Format(string networkCodeId, string proposalLineItemId) =>
            FormatNetworkCodeProposalLineItem(networkCodeId, proposalLineItemId);

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="ProposalLineItemName"/> with pattern
        /// <c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="proposalLineItemId">The <c>ProposalLineItem</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="ProposalLineItemName"/> with pattern
        /// <c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c>.
        /// </returns>
        public static string FormatNetworkCodeProposalLineItem(string networkCodeId, string proposalLineItemId) =>
            s_networkCodeProposalLineItem.Expand(gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), gax::GaxPreconditions.CheckNotNullOrEmpty(proposalLineItemId, nameof(proposalLineItemId)));

        /// <summary>
        /// Parses the given resource name string into a new <see cref="ProposalLineItemName"/> instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c></description>
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="proposalLineItemName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <returns>The parsed <see cref="ProposalLineItemName"/> if successful.</returns>
        public static ProposalLineItemName Parse(string proposalLineItemName) => Parse(proposalLineItemName, false);

        /// <summary>
        /// Parses the given resource name string into a new <see cref="ProposalLineItemName"/> instance; optionally
        /// allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c></description>
        /// </item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="proposalLineItemName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <returns>The parsed <see cref="ProposalLineItemName"/> if successful.</returns>
        public static ProposalLineItemName Parse(string proposalLineItemName, bool allowUnparsed) =>
            TryParse(proposalLineItemName, allowUnparsed, out ProposalLineItemName result) ? result : throw new sys::ArgumentException("The given resource-name matches no pattern.");

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="ProposalLineItemName"/> instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c></description>
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="proposalLineItemName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="ProposalLineItemName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string proposalLineItemName, out ProposalLineItemName result) =>
            TryParse(proposalLineItemName, false, out result);

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="ProposalLineItemName"/> instance;
        /// optionally allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c></description>
        /// </item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="proposalLineItemName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="ProposalLineItemName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string proposalLineItemName, bool allowUnparsed, out ProposalLineItemName result)
        {
            gax::GaxPreconditions.CheckNotNull(proposalLineItemName, nameof(proposalLineItemName));
            gax::TemplatedResourceName resourceName;
            if (s_networkCodeProposalLineItem.TryParseName(proposalLineItemName, out resourceName))
            {
                result = FromNetworkCodeProposalLineItem(resourceName[0], resourceName[1]);
                return true;
            }
            if (allowUnparsed)
            {
                if (gax::UnparsedResourceName.TryParse(proposalLineItemName, out gax::UnparsedResourceName unparsedResourceName))
                {
                    result = FromUnparsed(unparsedResourceName);
                    return true;
                }
            }
            result = null;
            return false;
        }

        private ProposalLineItemName(ResourceNameType type, gax::UnparsedResourceName unparsedResourceName = null, string networkCodeId = null, string proposalLineItemId = null)
        {
            Type = type;
            UnparsedResource = unparsedResourceName;
            NetworkCodeId = networkCodeId;
            ProposalLineItemId = proposalLineItemId;
        }

        /// <summary>
        /// Constructs a new instance of a <see cref="ProposalLineItemName"/> class from the component parts of pattern
        /// <c>networks/{network_code}/proposalLineItems/{proposal_line_item}</c>
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="proposalLineItemId">The <c>ProposalLineItem</c> ID. Must not be <c>null</c> or empty.</param>
        public ProposalLineItemName(string networkCodeId, string proposalLineItemId) : this(ResourceNameType.NetworkCodeProposalLineItem, networkCodeId: gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), proposalLineItemId: gax::GaxPreconditions.CheckNotNullOrEmpty(proposalLineItemId, nameof(proposalLineItemId)))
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
        /// The <c>ProposalLineItem</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource
        /// name.
        /// </summary>
        public string ProposalLineItemId { get; }

        /// <summary>Whether this instance contains a resource name with a known pattern.</summary>
        public bool IsKnownPattern => Type != ResourceNameType.Unparsed;

        /// <summary>The string representation of the resource name.</summary>
        /// <returns>The string representation of the resource name.</returns>
        public override string ToString()
        {
            switch (Type)
            {
                case ResourceNameType.Unparsed: return UnparsedResource.ToString();
                case ResourceNameType.NetworkCodeProposalLineItem: return s_networkCodeProposalLineItem.Expand(NetworkCodeId, ProposalLineItemId);
                default: throw new sys::InvalidOperationException("Unrecognized resource-type.");
            }
        }

        /// <summary>Returns a hash code for this resource name.</summary>
        public override int GetHashCode() => ToString().GetHashCode();

        /// <inheritdoc/>
        public override bool Equals(object obj) => Equals(obj as ProposalLineItemName);

        /// <inheritdoc/>
        public bool Equals(ProposalLineItemName other) => ToString() == other?.ToString();

        /// <summary>Determines whether two specified resource names have the same value.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is the same as the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator ==(ProposalLineItemName a, ProposalLineItemName b) => ReferenceEquals(a, b) || (a?.Equals(b) ?? false);

        /// <summary>Determines whether two specified resource names have different values.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is different from the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator !=(ProposalLineItemName a, ProposalLineItemName b) => !(a == b);
    }

    public partial class ProposalLineItem
    {
        /// <summary>
        /// <see cref="gaav::ProposalLineItemName"/>-typed view over the <see cref="Name"/> resource name property.
        /// </summary>
        public gaav::ProposalLineItemName ProposalLineItemName
        {
            get => string.IsNullOrEmpty(Name) ? null : gaav::ProposalLineItemName.Parse(Name, allowUnparsed: true);
            set => Name = value?.ToString() ?? "";
        }

        /// <summary>
        /// <see cref="ProposalName"/>-typed view over the <see cref="Proposal"/> resource name property.
        /// </summary>
        public ProposalName ProposalAsProposalName
        {
            get => string.IsNullOrEmpty(Proposal) ? null : ProposalName.Parse(Proposal, allowUnparsed: true);
            set => Proposal = value?.ToString() ?? "";
        }

        /// <summary>
        /// <see cref="LineItemName"/>-typed view over the <see cref="LineItem"/> resource name property.
        /// </summary>
        public LineItemName LineItemAsLineItemName
        {
            get => string.IsNullOrEmpty(LineItem) ? null : LineItemName.Parse(LineItem, allowUnparsed: true);
            set => LineItem = value?.ToString() ?? "";
        }
    }

    public partial class ProposalLineItemMakegoodInfo
    {
        /// <summary>
        /// <see cref="ProposalLineItemName"/>-typed view over the <see cref="OriginalProposalLineItem"/> resource name
        /// property.
        /// </summary>
        public ProposalLineItemName OriginalProposalLineItemAsProposalLineItemName
        {
            get => string.IsNullOrEmpty(OriginalProposalLineItem) ? null : ProposalLineItemName.Parse(OriginalProposalLineItem, allowUnparsed: true);
            set => OriginalProposalLineItem = value?.ToString() ?? "";
        }
    }
}
