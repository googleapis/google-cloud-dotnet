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
    /// <summary>Resource name for the <c>Creative</c> resource.</summary>
    public sealed partial class CreativeName : gax::IResourceName, sys::IEquatable<CreativeName>
    {
        /// <summary>The possible contents of <see cref="CreativeName"/>.</summary>
        public enum ResourceNameType
        {
            /// <summary>An unparsed resource name.</summary>
            Unparsed = 0,

            /// <summary>A resource name with pattern <c>networks/{network_code}/creatives/{creative}</c>.</summary>
            NetworkCodeCreative = 1,
        }

        private static gax::PathTemplate s_networkCodeCreative = new gax::PathTemplate("networks/{network_code}/creatives/{creative}");

        /// <summary>Creates a <see cref="CreativeName"/> containing an unparsed resource name.</summary>
        /// <param name="unparsedResourceName">The unparsed resource name. Must not be <c>null</c>.</param>
        /// <returns>
        /// A new instance of <see cref="CreativeName"/> containing the provided <paramref name="unparsedResourceName"/>
        /// .
        /// </returns>
        public static CreativeName FromUnparsed(gax::UnparsedResourceName unparsedResourceName) =>
            new CreativeName(ResourceNameType.Unparsed, gax::GaxPreconditions.CheckNotNull(unparsedResourceName, nameof(unparsedResourceName)));

        /// <summary>
        /// Creates a <see cref="CreativeName"/> with the pattern <c>networks/{network_code}/creatives/{creative}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="creativeId">The <c>Creative</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>A new instance of <see cref="CreativeName"/> constructed from the provided ids.</returns>
        public static CreativeName FromNetworkCodeCreative(string networkCodeId, string creativeId) =>
            new CreativeName(ResourceNameType.NetworkCodeCreative, networkCodeId: gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), creativeId: gax::GaxPreconditions.CheckNotNullOrEmpty(creativeId, nameof(creativeId)));

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="CreativeName"/> with pattern
        /// <c>networks/{network_code}/creatives/{creative}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="creativeId">The <c>Creative</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="CreativeName"/> with pattern
        /// <c>networks/{network_code}/creatives/{creative}</c>.
        /// </returns>
        public static string Format(string networkCodeId, string creativeId) =>
            FormatNetworkCodeCreative(networkCodeId, creativeId);

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="CreativeName"/> with pattern
        /// <c>networks/{network_code}/creatives/{creative}</c>.
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="creativeId">The <c>Creative</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="CreativeName"/> with pattern
        /// <c>networks/{network_code}/creatives/{creative}</c>.
        /// </returns>
        public static string FormatNetworkCodeCreative(string networkCodeId, string creativeId) =>
            s_networkCodeCreative.Expand(gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), gax::GaxPreconditions.CheckNotNullOrEmpty(creativeId, nameof(creativeId)));

        /// <summary>Parses the given resource name string into a new <see cref="CreativeName"/> instance.</summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>networks/{network_code}/creatives/{creative}</c></description></item>
        /// </list>
        /// </remarks>
        /// <param name="creativeName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <returns>The parsed <see cref="CreativeName"/> if successful.</returns>
        public static CreativeName Parse(string creativeName) => Parse(creativeName, false);

        /// <summary>
        /// Parses the given resource name string into a new <see cref="CreativeName"/> instance; optionally allowing an
        /// unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>networks/{network_code}/creatives/{creative}</c></description></item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="creativeName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <returns>The parsed <see cref="CreativeName"/> if successful.</returns>
        public static CreativeName Parse(string creativeName, bool allowUnparsed) =>
            TryParse(creativeName, allowUnparsed, out CreativeName result) ? result : throw new sys::ArgumentException("The given resource-name matches no pattern.");

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="CreativeName"/> instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>networks/{network_code}/creatives/{creative}</c></description></item>
        /// </list>
        /// </remarks>
        /// <param name="creativeName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="CreativeName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string creativeName, out CreativeName result) => TryParse(creativeName, false, out result);

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="CreativeName"/> instance; optionally
        /// allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>networks/{network_code}/creatives/{creative}</c></description></item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="creativeName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="CreativeName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string creativeName, bool allowUnparsed, out CreativeName result)
        {
            gax::GaxPreconditions.CheckNotNull(creativeName, nameof(creativeName));
            gax::TemplatedResourceName resourceName;
            if (s_networkCodeCreative.TryParseName(creativeName, out resourceName))
            {
                result = FromNetworkCodeCreative(resourceName[0], resourceName[1]);
                return true;
            }
            if (allowUnparsed)
            {
                if (gax::UnparsedResourceName.TryParse(creativeName, out gax::UnparsedResourceName unparsedResourceName))
                {
                    result = FromUnparsed(unparsedResourceName);
                    return true;
                }
            }
            result = null;
            return false;
        }

        private CreativeName(ResourceNameType type, gax::UnparsedResourceName unparsedResourceName = null, string creativeId = null, string networkCodeId = null)
        {
            Type = type;
            UnparsedResource = unparsedResourceName;
            CreativeId = creativeId;
            NetworkCodeId = networkCodeId;
        }

        /// <summary>
        /// Constructs a new instance of a <see cref="CreativeName"/> class from the component parts of pattern
        /// <c>networks/{network_code}/creatives/{creative}</c>
        /// </summary>
        /// <param name="networkCodeId">The <c>NetworkCode</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="creativeId">The <c>Creative</c> ID. Must not be <c>null</c> or empty.</param>
        public CreativeName(string networkCodeId, string creativeId) : this(ResourceNameType.NetworkCodeCreative, networkCodeId: gax::GaxPreconditions.CheckNotNullOrEmpty(networkCodeId, nameof(networkCodeId)), creativeId: gax::GaxPreconditions.CheckNotNullOrEmpty(creativeId, nameof(creativeId)))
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
        /// The <c>Creative</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string CreativeId { get; }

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
                case ResourceNameType.NetworkCodeCreative: return s_networkCodeCreative.Expand(NetworkCodeId, CreativeId);
                default: throw new sys::InvalidOperationException("Unrecognized resource-type.");
            }
        }

        /// <summary>Returns a hash code for this resource name.</summary>
        public override int GetHashCode() => ToString().GetHashCode();

        /// <inheritdoc/>
        public override bool Equals(object obj) => Equals(obj as CreativeName);

        /// <inheritdoc/>
        public bool Equals(CreativeName other) => ToString() == other?.ToString();

        /// <summary>Determines whether two specified resource names have the same value.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is the same as the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator ==(CreativeName a, CreativeName b) => ReferenceEquals(a, b) || (a?.Equals(b) ?? false);

        /// <summary>Determines whether two specified resource names have different values.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is different from the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator !=(CreativeName a, CreativeName b) => !(a == b);
    }

    public partial class Creative
    {
        /// <summary>
        /// <see cref="gaav::CreativeName"/>-typed view over the <see cref="Name"/> resource name property.
        /// </summary>
        public gaav::CreativeName CreativeName
        {
            get => string.IsNullOrEmpty(Name) ? null : gaav::CreativeName.Parse(Name, allowUnparsed: true);
            set => Name = value?.ToString() ?? "";
        }

        /// <summary>
        /// <see cref="CompanyName"/>-typed view over the <see cref="Advertiser"/> resource name property.
        /// </summary>
        public CompanyName AdvertiserAsCompanyName
        {
            get => string.IsNullOrEmpty(Advertiser) ? null : CompanyName.Parse(Advertiser, allowUnparsed: true);
            set => Advertiser = value?.ToString() ?? "";
        }
    }

    public partial class ImageOverlayCreativeDetails
    {
        /// <summary>
        /// <see cref="CreativeSetName"/>-typed view over the <see cref="CreativeSet"/> resource name property.
        /// </summary>
        public CreativeSetName CreativeSetAsCreativeSetName
        {
            get => string.IsNullOrEmpty(CreativeSet) ? null : CreativeSetName.Parse(CreativeSet, allowUnparsed: true);
            set => CreativeSet = value?.ToString() ?? "";
        }

        /// <summary>
        /// <see cref="CreativeName"/>-typed view over the <see cref="CompanionCreatives"/> resource name property.
        /// </summary>
        public gax::ResourceNameList<CreativeName> CompanionCreativesAsCreativeNames
        {
            get => new gax::ResourceNameList<CreativeName>(CompanionCreatives, s => string.IsNullOrEmpty(s) ? null : CreativeName.Parse(s, allowUnparsed: true));
        }
    }

    public partial class ImageRedirectOverlayCreativeDetails
    {
        /// <summary>
        /// <see cref="CreativeSetName"/>-typed view over the <see cref="CreativeSet"/> resource name property.
        /// </summary>
        public CreativeSetName CreativeSetAsCreativeSetName
        {
            get => string.IsNullOrEmpty(CreativeSet) ? null : CreativeSetName.Parse(CreativeSet, allowUnparsed: true);
            set => CreativeSet = value?.ToString() ?? "";
        }

        /// <summary>
        /// <see cref="CreativeName"/>-typed view over the <see cref="CompanionCreatives"/> resource name property.
        /// </summary>
        public gax::ResourceNameList<CreativeName> CompanionCreativesAsCreativeNames
        {
            get => new gax::ResourceNameList<CreativeName>(CompanionCreatives, s => string.IsNullOrEmpty(s) ? null : CreativeName.Parse(s, allowUnparsed: true));
        }
    }

    public partial class TemplateCreativeDetails
    {
        /// <summary>
        /// <see cref="CreativeTemplateName"/>-typed view over the <see cref="CreativeTemplate"/> resource name
        /// property.
        /// </summary>
        public CreativeTemplateName CreativeTemplateAsCreativeTemplateName
        {
            get => string.IsNullOrEmpty(CreativeTemplate) ? null : CreativeTemplateName.Parse(CreativeTemplate, allowUnparsed: true);
            set => CreativeTemplate = value?.ToString() ?? "";
        }
    }

    public partial class VastInfo
    {
        /// <summary>
        /// <see cref="CreativeSetName"/>-typed view over the <see cref="CreativeSet"/> resource name property.
        /// </summary>
        public CreativeSetName CreativeSetAsCreativeSetName
        {
            get => string.IsNullOrEmpty(CreativeSet) ? null : CreativeSetName.Parse(CreativeSet, allowUnparsed: true);
            set => CreativeSet = value?.ToString() ?? "";
        }

        /// <summary>
        /// <see cref="CreativeName"/>-typed view over the <see cref="CompanionCreatives"/> resource name property.
        /// </summary>
        public gax::ResourceNameList<CreativeName> CompanionCreativesAsCreativeNames
        {
            get => new gax::ResourceNameList<CreativeName>(CompanionCreatives, s => string.IsNullOrEmpty(s) ? null : CreativeName.Parse(s, allowUnparsed: true));
        }
    }
}
