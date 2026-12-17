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
using gagr = Google.Api.Gax.ResourceNames;
using gax = Google.Api.Gax;
using gcav = Google.Cloud.AIPlatform.V1;
using sys = System;

namespace Google.Cloud.AIPlatform.V1
{
    /// <summary>Resource name for the <c>SemanticGovernancePolicy</c> resource.</summary>
    public sealed partial class SemanticGovernancePolicyName : gax::IResourceName, sys::IEquatable<SemanticGovernancePolicyName>
    {
        /// <summary>The possible contents of <see cref="SemanticGovernancePolicyName"/>.</summary>
        public enum ResourceNameType
        {
            /// <summary>An unparsed resource name.</summary>
            Unparsed = 0,

            /// <summary>
            /// A resource name with pattern
            /// <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>.
            /// </summary>
            ProjectLocationSemanticGovernancePolicy = 1,
        }

        private static gax::PathTemplate s_projectLocationSemanticGovernancePolicy = new gax::PathTemplate("projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}");

        /// <summary>
        /// Creates a <see cref="SemanticGovernancePolicyName"/> containing an unparsed resource name.
        /// </summary>
        /// <param name="unparsedResourceName">The unparsed resource name. Must not be <c>null</c>.</param>
        /// <returns>
        /// A new instance of <see cref="SemanticGovernancePolicyName"/> containing the provided
        /// <paramref name="unparsedResourceName"/>.
        /// </returns>
        public static SemanticGovernancePolicyName FromUnparsed(gax::UnparsedResourceName unparsedResourceName) =>
            new SemanticGovernancePolicyName(ResourceNameType.Unparsed, gax::GaxPreconditions.CheckNotNull(unparsedResourceName, nameof(unparsedResourceName)));

        /// <summary>
        /// Creates a <see cref="SemanticGovernancePolicyName"/> with the pattern
        /// <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>.
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="semanticGovernancePolicyId">
        /// The <c>SemanticGovernancePolicy</c> ID. Must not be <c>null</c> or empty.
        /// </param>
        /// <returns>
        /// A new instance of <see cref="SemanticGovernancePolicyName"/> constructed from the provided ids.
        /// </returns>
        public static SemanticGovernancePolicyName FromProjectLocationSemanticGovernancePolicy(string projectId, string locationId, string semanticGovernancePolicyId) =>
            new SemanticGovernancePolicyName(ResourceNameType.ProjectLocationSemanticGovernancePolicy, projectId: gax::GaxPreconditions.CheckNotNullOrEmpty(projectId, nameof(projectId)), locationId: gax::GaxPreconditions.CheckNotNullOrEmpty(locationId, nameof(locationId)), semanticGovernancePolicyId: gax::GaxPreconditions.CheckNotNullOrEmpty(semanticGovernancePolicyId, nameof(semanticGovernancePolicyId)));

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="SemanticGovernancePolicyName"/> with
        /// pattern <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>
        /// .
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="semanticGovernancePolicyId">
        /// The <c>SemanticGovernancePolicy</c> ID. Must not be <c>null</c> or empty.
        /// </param>
        /// <returns>
        /// The string representation of this <see cref="SemanticGovernancePolicyName"/> with pattern
        /// <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>.
        /// </returns>
        public static string Format(string projectId, string locationId, string semanticGovernancePolicyId) =>
            FormatProjectLocationSemanticGovernancePolicy(projectId, locationId, semanticGovernancePolicyId);

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="SemanticGovernancePolicyName"/> with
        /// pattern <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>
        /// .
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="semanticGovernancePolicyId">
        /// The <c>SemanticGovernancePolicy</c> ID. Must not be <c>null</c> or empty.
        /// </param>
        /// <returns>
        /// The string representation of this <see cref="SemanticGovernancePolicyName"/> with pattern
        /// <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>.
        /// </returns>
        public static string FormatProjectLocationSemanticGovernancePolicy(string projectId, string locationId, string semanticGovernancePolicyId) =>
            s_projectLocationSemanticGovernancePolicy.Expand(gax::GaxPreconditions.CheckNotNullOrEmpty(projectId, nameof(projectId)), gax::GaxPreconditions.CheckNotNullOrEmpty(locationId, nameof(locationId)), gax::GaxPreconditions.CheckNotNullOrEmpty(semanticGovernancePolicyId, nameof(semanticGovernancePolicyId)));

        /// <summary>
        /// Parses the given resource name string into a new <see cref="SemanticGovernancePolicyName"/> instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description>
        /// <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>
        /// </description>
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="semanticGovernancePolicyName">
        /// The resource name in string form. Must not be <c>null</c>.
        /// </param>
        /// <returns>The parsed <see cref="SemanticGovernancePolicyName"/> if successful.</returns>
        public static SemanticGovernancePolicyName Parse(string semanticGovernancePolicyName) =>
            Parse(semanticGovernancePolicyName, false);

        /// <summary>
        /// Parses the given resource name string into a new <see cref="SemanticGovernancePolicyName"/> instance;
        /// optionally allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description>
        /// <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>
        /// </description>
        /// </item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="semanticGovernancePolicyName">
        /// The resource name in string form. Must not be <c>null</c>.
        /// </param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <returns>The parsed <see cref="SemanticGovernancePolicyName"/> if successful.</returns>
        public static SemanticGovernancePolicyName Parse(string semanticGovernancePolicyName, bool allowUnparsed) =>
            TryParse(semanticGovernancePolicyName, allowUnparsed, out SemanticGovernancePolicyName result) ? result : throw new sys::ArgumentException("The given resource-name matches no pattern.");

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="SemanticGovernancePolicyName"/>
        /// instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description>
        /// <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>
        /// </description>
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="semanticGovernancePolicyName">
        /// The resource name in string form. Must not be <c>null</c>.
        /// </param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="SemanticGovernancePolicyName"/>, or <c>null</c> if parsing
        /// failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string semanticGovernancePolicyName, out SemanticGovernancePolicyName result) =>
            TryParse(semanticGovernancePolicyName, false, out result);

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="SemanticGovernancePolicyName"/>
        /// instance; optionally allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description>
        /// <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>
        /// </description>
        /// </item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="semanticGovernancePolicyName">
        /// The resource name in string form. Must not be <c>null</c>.
        /// </param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="SemanticGovernancePolicyName"/>, or <c>null</c> if parsing
        /// failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string semanticGovernancePolicyName, bool allowUnparsed, out SemanticGovernancePolicyName result)
        {
            gax::GaxPreconditions.CheckNotNull(semanticGovernancePolicyName, nameof(semanticGovernancePolicyName));
            gax::TemplatedResourceName resourceName;
            if (s_projectLocationSemanticGovernancePolicy.TryParseName(semanticGovernancePolicyName, out resourceName))
            {
                result = FromProjectLocationSemanticGovernancePolicy(resourceName[0], resourceName[1], resourceName[2]);
                return true;
            }
            if (allowUnparsed)
            {
                if (gax::UnparsedResourceName.TryParse(semanticGovernancePolicyName, out gax::UnparsedResourceName unparsedResourceName))
                {
                    result = FromUnparsed(unparsedResourceName);
                    return true;
                }
            }
            result = null;
            return false;
        }

        private SemanticGovernancePolicyName(ResourceNameType type, gax::UnparsedResourceName unparsedResourceName = null, string locationId = null, string projectId = null, string semanticGovernancePolicyId = null)
        {
            Type = type;
            UnparsedResource = unparsedResourceName;
            LocationId = locationId;
            ProjectId = projectId;
            SemanticGovernancePolicyId = semanticGovernancePolicyId;
        }

        /// <summary>
        /// Constructs a new instance of a <see cref="SemanticGovernancePolicyName"/> class from the component parts of
        /// pattern <c>projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}</c>
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="semanticGovernancePolicyId">
        /// The <c>SemanticGovernancePolicy</c> ID. Must not be <c>null</c> or empty.
        /// </param>
        public SemanticGovernancePolicyName(string projectId, string locationId, string semanticGovernancePolicyId) : this(ResourceNameType.ProjectLocationSemanticGovernancePolicy, projectId: gax::GaxPreconditions.CheckNotNullOrEmpty(projectId, nameof(projectId)), locationId: gax::GaxPreconditions.CheckNotNullOrEmpty(locationId, nameof(locationId)), semanticGovernancePolicyId: gax::GaxPreconditions.CheckNotNullOrEmpty(semanticGovernancePolicyId, nameof(semanticGovernancePolicyId)))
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
        /// The <c>Location</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string LocationId { get; }

        /// <summary>
        /// The <c>Project</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string ProjectId { get; }

        /// <summary>
        /// The <c>SemanticGovernancePolicy</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed
        /// resource name.
        /// </summary>
        public string SemanticGovernancePolicyId { get; }

        /// <summary>Whether this instance contains a resource name with a known pattern.</summary>
        public bool IsKnownPattern => Type != ResourceNameType.Unparsed;

        /// <summary>The string representation of the resource name.</summary>
        /// <returns>The string representation of the resource name.</returns>
        public override string ToString()
        {
            switch (Type)
            {
                case ResourceNameType.Unparsed: return UnparsedResource.ToString();
                case ResourceNameType.ProjectLocationSemanticGovernancePolicy: return s_projectLocationSemanticGovernancePolicy.Expand(ProjectId, LocationId, SemanticGovernancePolicyId);
                default: throw new sys::InvalidOperationException("Unrecognized resource-type.");
            }
        }

        /// <summary>Returns a hash code for this resource name.</summary>
        public override int GetHashCode() => ToString().GetHashCode();

        /// <inheritdoc/>
        public override bool Equals(object obj) => Equals(obj as SemanticGovernancePolicyName);

        /// <inheritdoc/>
        public bool Equals(SemanticGovernancePolicyName other) => ToString() == other?.ToString();

        /// <summary>Determines whether two specified resource names have the same value.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is the same as the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator ==(SemanticGovernancePolicyName a, SemanticGovernancePolicyName b) => ReferenceEquals(a, b) || (a?.Equals(b) ?? false);

        /// <summary>Determines whether two specified resource names have different values.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is different from the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator !=(SemanticGovernancePolicyName a, SemanticGovernancePolicyName b) => !(a == b);
    }

    /// <summary>Resource name for the <c>Agent</c> resource.</summary>
    public sealed partial class AgentName : gax::IResourceName, sys::IEquatable<AgentName>
    {
        /// <summary>The possible contents of <see cref="AgentName"/>.</summary>
        public enum ResourceNameType
        {
            /// <summary>An unparsed resource name.</summary>
            Unparsed = 0,

            /// <summary>
            /// A resource name with pattern <c>projects/{project}/locations/{location}/agents/{agent}</c>.
            /// </summary>
            ProjectLocationAgent = 1,
        }

        private static gax::PathTemplate s_projectLocationAgent = new gax::PathTemplate("projects/{project}/locations/{location}/agents/{agent}");

        /// <summary>Creates a <see cref="AgentName"/> containing an unparsed resource name.</summary>
        /// <param name="unparsedResourceName">The unparsed resource name. Must not be <c>null</c>.</param>
        /// <returns>
        /// A new instance of <see cref="AgentName"/> containing the provided <paramref name="unparsedResourceName"/>.
        /// </returns>
        public static AgentName FromUnparsed(gax::UnparsedResourceName unparsedResourceName) =>
            new AgentName(ResourceNameType.Unparsed, gax::GaxPreconditions.CheckNotNull(unparsedResourceName, nameof(unparsedResourceName)));

        /// <summary>
        /// Creates a <see cref="AgentName"/> with the pattern <c>projects/{project}/locations/{location}/agents/{agent}</c>
        /// .
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="agentId">The <c>Agent</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>A new instance of <see cref="AgentName"/> constructed from the provided ids.</returns>
        public static AgentName FromProjectLocationAgent(string projectId, string locationId, string agentId) =>
            new AgentName(ResourceNameType.ProjectLocationAgent, projectId: gax::GaxPreconditions.CheckNotNullOrEmpty(projectId, nameof(projectId)), locationId: gax::GaxPreconditions.CheckNotNullOrEmpty(locationId, nameof(locationId)), agentId: gax::GaxPreconditions.CheckNotNullOrEmpty(agentId, nameof(agentId)));

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="AgentName"/> with pattern
        /// <c>projects/{project}/locations/{location}/agents/{agent}</c>.
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="agentId">The <c>Agent</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="AgentName"/> with pattern
        /// <c>projects/{project}/locations/{location}/agents/{agent}</c>.
        /// </returns>
        public static string Format(string projectId, string locationId, string agentId) =>
            FormatProjectLocationAgent(projectId, locationId, agentId);

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="AgentName"/> with pattern
        /// <c>projects/{project}/locations/{location}/agents/{agent}</c>.
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="agentId">The <c>Agent</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="AgentName"/> with pattern
        /// <c>projects/{project}/locations/{location}/agents/{agent}</c>.
        /// </returns>
        public static string FormatProjectLocationAgent(string projectId, string locationId, string agentId) =>
            s_projectLocationAgent.Expand(gax::GaxPreconditions.CheckNotNullOrEmpty(projectId, nameof(projectId)), gax::GaxPreconditions.CheckNotNullOrEmpty(locationId, nameof(locationId)), gax::GaxPreconditions.CheckNotNullOrEmpty(agentId, nameof(agentId)));

        /// <summary>Parses the given resource name string into a new <see cref="AgentName"/> instance.</summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>projects/{project}/locations/{location}/agents/{agent}</c></description></item>
        /// </list>
        /// </remarks>
        /// <param name="agentName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <returns>The parsed <see cref="AgentName"/> if successful.</returns>
        public static AgentName Parse(string agentName) => Parse(agentName, false);

        /// <summary>
        /// Parses the given resource name string into a new <see cref="AgentName"/> instance; optionally allowing an
        /// unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>projects/{project}/locations/{location}/agents/{agent}</c></description></item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="agentName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <returns>The parsed <see cref="AgentName"/> if successful.</returns>
        public static AgentName Parse(string agentName, bool allowUnparsed) =>
            TryParse(agentName, allowUnparsed, out AgentName result) ? result : throw new sys::ArgumentException("The given resource-name matches no pattern.");

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="AgentName"/> instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>projects/{project}/locations/{location}/agents/{agent}</c></description></item>
        /// </list>
        /// </remarks>
        /// <param name="agentName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="AgentName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string agentName, out AgentName result) => TryParse(agentName, false, out result);

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="AgentName"/> instance; optionally
        /// allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item><description><c>projects/{project}/locations/{location}/agents/{agent}</c></description></item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="agentName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="AgentName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string agentName, bool allowUnparsed, out AgentName result)
        {
            gax::GaxPreconditions.CheckNotNull(agentName, nameof(agentName));
            gax::TemplatedResourceName resourceName;
            if (s_projectLocationAgent.TryParseName(agentName, out resourceName))
            {
                result = FromProjectLocationAgent(resourceName[0], resourceName[1], resourceName[2]);
                return true;
            }
            if (allowUnparsed)
            {
                if (gax::UnparsedResourceName.TryParse(agentName, out gax::UnparsedResourceName unparsedResourceName))
                {
                    result = FromUnparsed(unparsedResourceName);
                    return true;
                }
            }
            result = null;
            return false;
        }

        private AgentName(ResourceNameType type, gax::UnparsedResourceName unparsedResourceName = null, string agentId = null, string locationId = null, string projectId = null)
        {
            Type = type;
            UnparsedResource = unparsedResourceName;
            AgentId = agentId;
            LocationId = locationId;
            ProjectId = projectId;
        }

        /// <summary>
        /// Constructs a new instance of a <see cref="AgentName"/> class from the component parts of pattern
        /// <c>projects/{project}/locations/{location}/agents/{agent}</c>
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="agentId">The <c>Agent</c> ID. Must not be <c>null</c> or empty.</param>
        public AgentName(string projectId, string locationId, string agentId) : this(ResourceNameType.ProjectLocationAgent, projectId: gax::GaxPreconditions.CheckNotNullOrEmpty(projectId, nameof(projectId)), locationId: gax::GaxPreconditions.CheckNotNullOrEmpty(locationId, nameof(locationId)), agentId: gax::GaxPreconditions.CheckNotNullOrEmpty(agentId, nameof(agentId)))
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
        /// The <c>Agent</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string AgentId { get; }

        /// <summary>
        /// The <c>Location</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string LocationId { get; }

        /// <summary>
        /// The <c>Project</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string ProjectId { get; }

        /// <summary>Whether this instance contains a resource name with a known pattern.</summary>
        public bool IsKnownPattern => Type != ResourceNameType.Unparsed;

        /// <summary>The string representation of the resource name.</summary>
        /// <returns>The string representation of the resource name.</returns>
        public override string ToString()
        {
            switch (Type)
            {
                case ResourceNameType.Unparsed: return UnparsedResource.ToString();
                case ResourceNameType.ProjectLocationAgent: return s_projectLocationAgent.Expand(ProjectId, LocationId, AgentId);
                default: throw new sys::InvalidOperationException("Unrecognized resource-type.");
            }
        }

        /// <summary>Returns a hash code for this resource name.</summary>
        public override int GetHashCode() => ToString().GetHashCode();

        /// <inheritdoc/>
        public override bool Equals(object obj) => Equals(obj as AgentName);

        /// <inheritdoc/>
        public bool Equals(AgentName other) => ToString() == other?.ToString();

        /// <summary>Determines whether two specified resource names have the same value.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is the same as the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator ==(AgentName a, AgentName b) => ReferenceEquals(a, b) || (a?.Equals(b) ?? false);

        /// <summary>Determines whether two specified resource names have different values.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is different from the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator !=(AgentName a, AgentName b) => !(a == b);
    }

    /// <summary>Resource name for the <c>McpServer</c> resource.</summary>
    public sealed partial class McpServerName : gax::IResourceName, sys::IEquatable<McpServerName>
    {
        /// <summary>The possible contents of <see cref="McpServerName"/>.</summary>
        public enum ResourceNameType
        {
            /// <summary>An unparsed resource name.</summary>
            Unparsed = 0,

            /// <summary>
            /// A resource name with pattern <c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c>.
            /// </summary>
            ProjectLocationMcpServer = 1,
        }

        private static gax::PathTemplate s_projectLocationMcpServer = new gax::PathTemplate("projects/{project}/locations/{location}/mcpServers/{mcp_server}");

        /// <summary>Creates a <see cref="McpServerName"/> containing an unparsed resource name.</summary>
        /// <param name="unparsedResourceName">The unparsed resource name. Must not be <c>null</c>.</param>
        /// <returns>
        /// A new instance of <see cref="McpServerName"/> containing the provided
        /// <paramref name="unparsedResourceName"/>.
        /// </returns>
        public static McpServerName FromUnparsed(gax::UnparsedResourceName unparsedResourceName) =>
            new McpServerName(ResourceNameType.Unparsed, gax::GaxPreconditions.CheckNotNull(unparsedResourceName, nameof(unparsedResourceName)));

        /// <summary>
        /// Creates a <see cref="McpServerName"/> with the pattern
        /// <c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c>.
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="mcpServerId">The <c>McpServer</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>A new instance of <see cref="McpServerName"/> constructed from the provided ids.</returns>
        public static McpServerName FromProjectLocationMcpServer(string projectId, string locationId, string mcpServerId) =>
            new McpServerName(ResourceNameType.ProjectLocationMcpServer, projectId: gax::GaxPreconditions.CheckNotNullOrEmpty(projectId, nameof(projectId)), locationId: gax::GaxPreconditions.CheckNotNullOrEmpty(locationId, nameof(locationId)), mcpServerId: gax::GaxPreconditions.CheckNotNullOrEmpty(mcpServerId, nameof(mcpServerId)));

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="McpServerName"/> with pattern
        /// <c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c>.
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="mcpServerId">The <c>McpServer</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="McpServerName"/> with pattern
        /// <c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c>.
        /// </returns>
        public static string Format(string projectId, string locationId, string mcpServerId) =>
            FormatProjectLocationMcpServer(projectId, locationId, mcpServerId);

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="McpServerName"/> with pattern
        /// <c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c>.
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="mcpServerId">The <c>McpServer</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="McpServerName"/> with pattern
        /// <c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c>.
        /// </returns>
        public static string FormatProjectLocationMcpServer(string projectId, string locationId, string mcpServerId) =>
            s_projectLocationMcpServer.Expand(gax::GaxPreconditions.CheckNotNullOrEmpty(projectId, nameof(projectId)), gax::GaxPreconditions.CheckNotNullOrEmpty(locationId, nameof(locationId)), gax::GaxPreconditions.CheckNotNullOrEmpty(mcpServerId, nameof(mcpServerId)));

        /// <summary>Parses the given resource name string into a new <see cref="McpServerName"/> instance.</summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c></description>
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="mcpServerName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <returns>The parsed <see cref="McpServerName"/> if successful.</returns>
        public static McpServerName Parse(string mcpServerName) => Parse(mcpServerName, false);

        /// <summary>
        /// Parses the given resource name string into a new <see cref="McpServerName"/> instance; optionally allowing
        /// an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c></description>
        /// </item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="mcpServerName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <returns>The parsed <see cref="McpServerName"/> if successful.</returns>
        public static McpServerName Parse(string mcpServerName, bool allowUnparsed) =>
            TryParse(mcpServerName, allowUnparsed, out McpServerName result) ? result : throw new sys::ArgumentException("The given resource-name matches no pattern.");

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="McpServerName"/> instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c></description>
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="mcpServerName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="McpServerName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string mcpServerName, out McpServerName result) => TryParse(mcpServerName, false, out result);

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="McpServerName"/> instance; optionally
        /// allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description><c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c></description>
        /// </item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="mcpServerName">The resource name in string form. Must not be <c>null</c>.</param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="McpServerName"/>, or <c>null</c> if parsing failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string mcpServerName, bool allowUnparsed, out McpServerName result)
        {
            gax::GaxPreconditions.CheckNotNull(mcpServerName, nameof(mcpServerName));
            gax::TemplatedResourceName resourceName;
            if (s_projectLocationMcpServer.TryParseName(mcpServerName, out resourceName))
            {
                result = FromProjectLocationMcpServer(resourceName[0], resourceName[1], resourceName[2]);
                return true;
            }
            if (allowUnparsed)
            {
                if (gax::UnparsedResourceName.TryParse(mcpServerName, out gax::UnparsedResourceName unparsedResourceName))
                {
                    result = FromUnparsed(unparsedResourceName);
                    return true;
                }
            }
            result = null;
            return false;
        }

        private McpServerName(ResourceNameType type, gax::UnparsedResourceName unparsedResourceName = null, string locationId = null, string mcpServerId = null, string projectId = null)
        {
            Type = type;
            UnparsedResource = unparsedResourceName;
            LocationId = locationId;
            McpServerId = mcpServerId;
            ProjectId = projectId;
        }

        /// <summary>
        /// Constructs a new instance of a <see cref="McpServerName"/> class from the component parts of pattern
        /// <c>projects/{project}/locations/{location}/mcpServers/{mcp_server}</c>
        /// </summary>
        /// <param name="projectId">The <c>Project</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="locationId">The <c>Location</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="mcpServerId">The <c>McpServer</c> ID. Must not be <c>null</c> or empty.</param>
        public McpServerName(string projectId, string locationId, string mcpServerId) : this(ResourceNameType.ProjectLocationMcpServer, projectId: gax::GaxPreconditions.CheckNotNullOrEmpty(projectId, nameof(projectId)), locationId: gax::GaxPreconditions.CheckNotNullOrEmpty(locationId, nameof(locationId)), mcpServerId: gax::GaxPreconditions.CheckNotNullOrEmpty(mcpServerId, nameof(mcpServerId)))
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
        /// The <c>Location</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string LocationId { get; }

        /// <summary>
        /// The <c>McpServer</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string McpServerId { get; }

        /// <summary>
        /// The <c>Project</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string ProjectId { get; }

        /// <summary>Whether this instance contains a resource name with a known pattern.</summary>
        public bool IsKnownPattern => Type != ResourceNameType.Unparsed;

        /// <summary>The string representation of the resource name.</summary>
        /// <returns>The string representation of the resource name.</returns>
        public override string ToString()
        {
            switch (Type)
            {
                case ResourceNameType.Unparsed: return UnparsedResource.ToString();
                case ResourceNameType.ProjectLocationMcpServer: return s_projectLocationMcpServer.Expand(ProjectId, LocationId, McpServerId);
                default: throw new sys::InvalidOperationException("Unrecognized resource-type.");
            }
        }

        /// <summary>Returns a hash code for this resource name.</summary>
        public override int GetHashCode() => ToString().GetHashCode();

        /// <inheritdoc/>
        public override bool Equals(object obj) => Equals(obj as McpServerName);

        /// <inheritdoc/>
        public bool Equals(McpServerName other) => ToString() == other?.ToString();

        /// <summary>Determines whether two specified resource names have the same value.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is the same as the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator ==(McpServerName a, McpServerName b) => ReferenceEquals(a, b) || (a?.Equals(b) ?? false);

        /// <summary>Determines whether two specified resource names have different values.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is different from the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator !=(McpServerName a, McpServerName b) => !(a == b);
    }

    public partial class SemanticGovernancePolicy
    {
        /// <summary>
        /// <see cref="gcav::SemanticGovernancePolicyName"/>-typed view over the <see cref="Name"/> resource name
        /// property.
        /// </summary>
        public gcav::SemanticGovernancePolicyName SemanticGovernancePolicyName
        {
            get => string.IsNullOrEmpty(Name) ? null : gcav::SemanticGovernancePolicyName.Parse(Name, allowUnparsed: true);
            set => Name = value?.ToString() ?? "";
        }

        /// <summary><see cref="AgentName"/>-typed view over the <see cref="Agent"/> resource name property.</summary>
        public AgentName AgentAsAgentName
        {
            get => string.IsNullOrEmpty(Agent) ? null : AgentName.Parse(Agent, allowUnparsed: true);
            set => Agent = value?.ToString() ?? "";
        }

        public partial class Types
        {
            public partial class McpTool
            {
                /// <summary>
                /// <see cref="McpServerName"/>-typed view over the <see cref="McpServer"/> resource name property.
                /// </summary>
                public McpServerName McpServerAsMcpServerName
                {
                    get => string.IsNullOrEmpty(McpServer) ? null : McpServerName.Parse(McpServer, allowUnparsed: true);
                    set => McpServer = value?.ToString() ?? "";
                }
            }
        }
    }

    public partial class CreateSemanticGovernancePolicyRequest
    {
        /// <summary>
        /// <see cref="gagr::LocationName"/>-typed view over the <see cref="Parent"/> resource name property.
        /// </summary>
        public gagr::LocationName ParentAsLocationName
        {
            get => string.IsNullOrEmpty(Parent) ? null : gagr::LocationName.Parse(Parent, allowUnparsed: true);
            set => Parent = value?.ToString() ?? "";
        }
    }

    public partial class GetSemanticGovernancePolicyRequest
    {
        /// <summary>
        /// <see cref="gcav::SemanticGovernancePolicyName"/>-typed view over the <see cref="Name"/> resource name
        /// property.
        /// </summary>
        public gcav::SemanticGovernancePolicyName SemanticGovernancePolicyName
        {
            get => string.IsNullOrEmpty(Name) ? null : gcav::SemanticGovernancePolicyName.Parse(Name, allowUnparsed: true);
            set => Name = value?.ToString() ?? "";
        }
    }

    public partial class ListSemanticGovernancePoliciesRequest
    {
        /// <summary>
        /// <see cref="gagr::LocationName"/>-typed view over the <see cref="Parent"/> resource name property.
        /// </summary>
        public gagr::LocationName ParentAsLocationName
        {
            get => string.IsNullOrEmpty(Parent) ? null : gagr::LocationName.Parse(Parent, allowUnparsed: true);
            set => Parent = value?.ToString() ?? "";
        }
    }

    public partial class DeleteSemanticGovernancePolicyRequest
    {
        /// <summary>
        /// <see cref="gcav::SemanticGovernancePolicyName"/>-typed view over the <see cref="Name"/> resource name
        /// property.
        /// </summary>
        public gcav::SemanticGovernancePolicyName SemanticGovernancePolicyName
        {
            get => string.IsNullOrEmpty(Name) ? null : gcav::SemanticGovernancePolicyName.Parse(Name, allowUnparsed: true);
            set => Name = value?.ToString() ?? "";
        }
    }

    public partial class SemanticGovernancePolicyFinding
    {
        public partial class Types
        {
            public partial class InvolvedPolicy
            {
                /// <summary>
                /// <see cref="SemanticGovernancePolicyName"/>-typed view over the
                /// <see cref="SemanticGovernancePolicy"/> resource name property.
                /// </summary>
                public SemanticGovernancePolicyName SemanticGovernancePolicyAsSemanticGovernancePolicyName
                {
                    get => string.IsNullOrEmpty(SemanticGovernancePolicy) ? null : SemanticGovernancePolicyName.Parse(SemanticGovernancePolicy, allowUnparsed: true);
                    set => SemanticGovernancePolicy = value?.ToString() ?? "";
                }
            }
        }
    }
}
