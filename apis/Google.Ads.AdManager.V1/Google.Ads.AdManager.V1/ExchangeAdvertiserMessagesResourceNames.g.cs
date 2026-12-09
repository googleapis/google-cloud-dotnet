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
    /// <summary>Resource name for the <c>ExchangeAdvertiser</c> resource.</summary>
    public sealed partial class ExchangeAdvertiserName : gax::IResourceName, sys::IEquatable<ExchangeAdvertiserName>
    {
        /// <summary>The possible contents of <see cref="ExchangeAdvertiserName"/>.</summary>
        public enum ResourceNameType
        {
            /// <summary>An unparsed resource name.</summary>
            Unparsed = 0,

            /// <summary>
            /// A resource name with pattern <c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c>.
            /// </summary>
            NetworkCodeExchangeAdvertiser = 1,
        }

        private static gax::PathTemplate s_networkCodeExchangeAdvertiser = new gax::PathTemplate("networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}");

        /// <summary>Creates a <see cref="ExchangeAdvertiserName"/> containing an unparsed resource name.</summary>
        /// <param name="unparsedResourceName">The unparsed resource name. Must not be <c>null</c>.</param>
        /// <returns>
        /// A new instance of <see cref="ExchangeAdvertiserName"/> containing the provided
        /// <paramref name="unparsedResourceName"/>.
        /// </returns>
        public static ExchangeAdvertiserName FromUnparsed(gax::UnparsedResourceName unparsedResourceName) =>
            new ExchangeAdvertiserName(ResourceNameType.Unparsed, gax::GaxPreconditions.CheckNotNull(unparsedResourceName, nameof(unparsedResourceName)));

        /// <summary>
        /// Creates a <see cref="ExchangeAdvertiserName"/> with the pattern
        /// <c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="exchangeAdvertiserId">
        /// The <c>ExchangeAdvertiser</c> ID. Must not be <c>null</c> or empty.
        /// </param>
        /// <returns>A new instance of <see cref="ExchangeAdvertiserName"/> constructed from the provided ids.</returns>
        public static ExchangeAdvertiserName FromNetworkCodeExchangeAdvertiser(string networkCodeId, string exchangeAdvertiserId) =>
            new ExchangeAdvertiserName(ResourceNameType.NetworkCodeExchangeAdvertiser, networkCodeId: gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), exchangeAdvertiserId: gax::GaxPreconditions.CheckNotNullOrEmpty(exchangeAdvertiserId, nameof(exchangeAdvertiserId)));

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="ExchangeAdvertiserName"/> with pattern
        /// <c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="exchangeAdvertiserId">
        /// The <c>ExchangeAdvertiser</c> ID. Must not be <c>null</c> or empty.
        /// </param>
        /// <returns>
        /// The string representation of this <see cref="ExchangeAdvertiserName"/> with pattern
        /// <c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c>.
        /// </returns>
        public static string Format(string networkCodeId, string exchangeAdvertiserId) =>
            FormatNetworkCodeExchangeAdvertiser(networkCodeId, exchangeAdvertiserId);

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="ExchangeAdvertiserName"/> with pattern
        /// <c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="exchangeAdvertiserId">
        /// The <c>ExchangeAdvertiser</c> ID. Must not be <c>null</c> or empty.
        /// </param>
        /// <returns>
        /// The string representation of this <see cref="ExchangeAdvertiserName"/> with pattern
        /// <c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c>.
        /// </returns>
        public static string FormatNetworkCodeExchangeAdvertiser(string networkCodeId, string exchangeAdvertiserId) =>
            s_networkCodeExchangeAdvertiser.Expand(gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), gax::GaxPreconditions.CheckNotNullOrEmpty(exchangeAdvertiserId, nameof(exchangeAdvertiserId)));

        /// <summary>
        /// Parses the given resource name string into a new <see cref="ExchangeAdvertiserName"/> instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c></description>
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="exchangeAdvertiserName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <returns>The parsed <see cref="ExchangeAdvertiserName"/> if successful.</returns>
        public static ExchangeAdvertiserName Parse(string exchangeAdvertiserName) => Parse(exchangeAdvertiserName, false);

        /// <summary>
        /// Parses the given resource name string into a new <see cref="ExchangeAdvertiserName"/> instance; optionally
        /// allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c></description>
        /// </item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="exchangeAdvertiserName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <returns>The parsed <see cref="ExchangeAdvertiserName"/> if successful.</returns>
        public static ExchangeAdvertiserName Parse(string exchangeAdvertiserName, bool allowUnparsed) =>
            TryParse(exchangeAdvertiserName, allowUnparsed, out ExchangeAdvertiserName result) ? result : throw new sys::ArgumentException("The given resource-name matches no pattern.");

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="ExchangeAdvertiserName"/> instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c></description>
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="exchangeAdvertiserName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="ExchangeAdvertiserName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string exchangeAdvertiserName, out ExchangeAdvertiserName result) =>
            TryParse(exchangeAdvertiserName, false, out result);

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="ExchangeAdvertiserName"/> instance;
        /// optionally allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c></description>
        /// </item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="exchangeAdvertiserName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="ExchangeAdvertiserName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string exchangeAdvertiserName, bool allowUnparsed, out ExchangeAdvertiserName result)
        {
            gax::GaxPreconditions.CheckNotNull(exchangeAdvertiserName, nameof(exchangeAdvertiserName));
            gax::TemplatedResourceName resourceName;
            if (s_networkCodeExchangeAdvertiser.TryParseName(exchangeAdvertiserName, out resourceName))
            {
                result = FromNetworkCodeExchangeAdvertiser(resourceName[0], resourceName[1]);
                return true;
            }
            if (allowUnparsed)
            {
                if (gax::UnparsedResourceName.TryParse(exchangeAdvertiserName, out gax::UnparsedResourceName unparsedResourceName))
                {
                    result = FromUnparsed(unparsedResourceName);
                    return true;
                }
            }
            result = null;
            return false;
        }

        private ExchangeAdvertiserName(ResourceNameType type, gax::UnparsedResourceName unparsedResourceName = null, string exchangeAdvertiserId = null, string networkCodeId = null)
        {
            Type = type;
            UnparsedResource = unparsedResourceName;
            ExchangeAdvertiserId = exchangeAdvertiserId;
            NetworkCodeId = networkCodeId;
        }

        /// <summary>
        /// Constructs a new instance of a <see cref="ExchangeAdvertiserName"/> class from the component parts of
        /// pattern <c>networks/{network_code}/exchangeAdvertisers/{exchange_advertiser}</c>
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="exchangeAdvertiserId">
        /// The <c>ExchangeAdvertiser</c> ID. Must not be <c>null</c> or empty.
        /// </param>
        public ExchangeAdvertiserName(string networkCodeId, string exchangeAdvertiserId) : this(ResourceNameType.NetworkCodeExchangeAdvertiser, networkCodeId: gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), exchangeAdvertiserId: gax::GaxPreconditions.CheckNotNullOrEmpty(exchangeAdvertiserId, nameof(exchangeAdvertiserId)))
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
        /// The <c>ExchangeAdvertiser</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed
        /// resource name.
        /// </summary>
        public string ExchangeAdvertiserId { get; }

        /// <summary>
        /// The <c>NetworkCode</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string NetworkCodeId { get; }

        /// <summary>Whether this instance contains a resource name with a known pattern.</summary>
        public bool IsKnownPattern => Type != ResourceNameType.Unparsed;

        /// <summary>The string representation of the resource name.</summary>
        /// <returns>The string representation of the resource name.</returns>
        public override string ToString()
        {
            switch (Type)
            {
                case ResourceNameType.Unparsed: return UnparsedResource.ToString();
                case ResourceNameType.NetworkCodeExchangeAdvertiser: return s_networkCodeExchangeAdvertiser.Expand(NetworkCodeId, ExchangeAdvertiserId);
                default: throw new sys::InvalidOperationException("Unrecognized resource-type.");
            }
        }

        /// <summary>Returns a hash code for this resource name.</summary>
        public override int GetHashCode() => ToString().GetHashCode();

        /// <inheritdoc/>
        public override bool Equals(object obj) => Equals(obj as ExchangeAdvertiserName);

        /// <inheritdoc/>
        public bool Equals(ExchangeAdvertiserName other) => ToString() == other?.ToString();

        /// <summary>Determines whether two specified resource names have the same value.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is the same as the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator ==(ExchangeAdvertiserName a, ExchangeAdvertiserName b) => ReferenceEquals(a, b) || (a?.Equals(b) ?? false);

        /// <summary>Determines whether two specified resource names have different values.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is different from the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator !=(ExchangeAdvertiserName a, ExchangeAdvertiserName b) => !(a == b);
    }

    public partial class ExchangeAdvertiser
    {
        /// <summary>
        /// <see cref="gaav::ExchangeAdvertiserName"/>-typed view over the <see cref="Name"/> resource name property.
        /// </summary>
        public gaav::ExchangeAdvertiserName ExchangeAdvertiserName
        {
            get => string.IsNullOrEmpty(Name) ? null : gaav::ExchangeAdvertiserName.Parse(Name, allowUnparsed: true);
            set => Name = value?.ToString() ?? "";
        }
    }
}
