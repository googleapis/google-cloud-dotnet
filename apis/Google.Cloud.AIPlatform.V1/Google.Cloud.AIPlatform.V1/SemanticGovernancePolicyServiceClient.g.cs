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
using gaxgrpc = Google.Api.Gax.Grpc;
using gciv = Google.Cloud.Iam.V1;
using gcl = Google.Cloud.Location;
using grpccore = Grpc.Core;
using grpcinter = Grpc.Core.Interceptors;
using lro = Google.LongRunning;
using mel = Microsoft.Extensions.Logging;
using proto = Google.Protobuf;
using sc = System.Collections;
using scg = System.Collections.Generic;
using sco = System.Collections.ObjectModel;
using st = System.Threading;
using stt = System.Threading.Tasks;
using sys = System;
using wkt = Google.Protobuf.WellKnownTypes;

namespace Google.Cloud.AIPlatform.V1
{
    /// <summary>Settings for <see cref="SemanticGovernancePolicyServiceClient"/> instances.</summary>
    public sealed partial class SemanticGovernancePolicyServiceSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="SemanticGovernancePolicyServiceSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="SemanticGovernancePolicyServiceSettings"/>.</returns>
        public static SemanticGovernancePolicyServiceSettings GetDefault() => new SemanticGovernancePolicyServiceSettings();

        /// <summary>
        /// Constructs a new <see cref="SemanticGovernancePolicyServiceSettings"/> object with default settings.
        /// </summary>
        public SemanticGovernancePolicyServiceSettings()
        {
        }

        private SemanticGovernancePolicyServiceSettings(SemanticGovernancePolicyServiceSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            CreateSemanticGovernancePolicySettings = existing.CreateSemanticGovernancePolicySettings;
            CreateSemanticGovernancePolicyOperationsSettings = existing.CreateSemanticGovernancePolicyOperationsSettings.Clone();
            GetSemanticGovernancePolicySettings = existing.GetSemanticGovernancePolicySettings;
            ListSemanticGovernancePoliciesSettings = existing.ListSemanticGovernancePoliciesSettings;
            UpdateSemanticGovernancePolicySettings = existing.UpdateSemanticGovernancePolicySettings;
            UpdateSemanticGovernancePolicyOperationsSettings = existing.UpdateSemanticGovernancePolicyOperationsSettings.Clone();
            DeleteSemanticGovernancePolicySettings = existing.DeleteSemanticGovernancePolicySettings;
            DeleteSemanticGovernancePolicyOperationsSettings = existing.DeleteSemanticGovernancePolicyOperationsSettings.Clone();
            LocationsSettings = existing.LocationsSettings;
            IAMPolicySettings = existing.IAMPolicySettings;
            OnCopy(existing);
        }

        partial void OnCopy(SemanticGovernancePolicyServiceSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SemanticGovernancePolicyServiceClient.CreateSemanticGovernancePolicy</c> and
        /// <c>SemanticGovernancePolicyServiceClient.CreateSemanticGovernancePolicyAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings CreateSemanticGovernancePolicySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// Long Running Operation settings for calls to
        /// <c>SemanticGovernancePolicyServiceClient.CreateSemanticGovernancePolicy</c> and
        /// <c>SemanticGovernancePolicyServiceClient.CreateSemanticGovernancePolicyAsync</c>.
        /// </summary>
        /// <remarks>
        /// Uses default <see cref="gax::PollSettings"/> of:
        /// <list type="bullet">
        /// <item><description>Initial delay: 20 seconds.</description></item>
        /// <item><description>Delay multiplier: 1.5</description></item>
        /// <item><description>Maximum delay: 45 seconds.</description></item>
        /// <item><description>Total timeout: 24 hours.</description></item>
        /// </list>
        /// </remarks>
        public lro::OperationsSettings CreateSemanticGovernancePolicyOperationsSettings { get; set; } = new lro::OperationsSettings
        {
            DefaultPollSettings = new gax::PollSettings(gax::Expiration.FromTimeout(sys::TimeSpan.FromHours(24)), sys::TimeSpan.FromSeconds(20), 1.5, sys::TimeSpan.FromSeconds(45)),
        };

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SemanticGovernancePolicyServiceClient.GetSemanticGovernancePolicy</c> and
        /// <c>SemanticGovernancePolicyServiceClient.GetSemanticGovernancePolicyAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetSemanticGovernancePolicySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SemanticGovernancePolicyServiceClient.ListSemanticGovernancePolicies</c> and
        /// <c>SemanticGovernancePolicyServiceClient.ListSemanticGovernancePoliciesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListSemanticGovernancePoliciesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SemanticGovernancePolicyServiceClient.UpdateSemanticGovernancePolicy</c> and
        /// <c>SemanticGovernancePolicyServiceClient.UpdateSemanticGovernancePolicyAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings UpdateSemanticGovernancePolicySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// Long Running Operation settings for calls to
        /// <c>SemanticGovernancePolicyServiceClient.UpdateSemanticGovernancePolicy</c> and
        /// <c>SemanticGovernancePolicyServiceClient.UpdateSemanticGovernancePolicyAsync</c>.
        /// </summary>
        /// <remarks>
        /// Uses default <see cref="gax::PollSettings"/> of:
        /// <list type="bullet">
        /// <item><description>Initial delay: 20 seconds.</description></item>
        /// <item><description>Delay multiplier: 1.5</description></item>
        /// <item><description>Maximum delay: 45 seconds.</description></item>
        /// <item><description>Total timeout: 24 hours.</description></item>
        /// </list>
        /// </remarks>
        public lro::OperationsSettings UpdateSemanticGovernancePolicyOperationsSettings { get; set; } = new lro::OperationsSettings
        {
            DefaultPollSettings = new gax::PollSettings(gax::Expiration.FromTimeout(sys::TimeSpan.FromHours(24)), sys::TimeSpan.FromSeconds(20), 1.5, sys::TimeSpan.FromSeconds(45)),
        };

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SemanticGovernancePolicyServiceClient.DeleteSemanticGovernancePolicy</c> and
        /// <c>SemanticGovernancePolicyServiceClient.DeleteSemanticGovernancePolicyAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings DeleteSemanticGovernancePolicySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// Long Running Operation settings for calls to
        /// <c>SemanticGovernancePolicyServiceClient.DeleteSemanticGovernancePolicy</c> and
        /// <c>SemanticGovernancePolicyServiceClient.DeleteSemanticGovernancePolicyAsync</c>.
        /// </summary>
        /// <remarks>
        /// Uses default <see cref="gax::PollSettings"/> of:
        /// <list type="bullet">
        /// <item><description>Initial delay: 20 seconds.</description></item>
        /// <item><description>Delay multiplier: 1.5</description></item>
        /// <item><description>Maximum delay: 45 seconds.</description></item>
        /// <item><description>Total timeout: 24 hours.</description></item>
        /// </list>
        /// </remarks>
        public lro::OperationsSettings DeleteSemanticGovernancePolicyOperationsSettings { get; set; } = new lro::OperationsSettings
        {
            DefaultPollSettings = new gax::PollSettings(gax::Expiration.FromTimeout(sys::TimeSpan.FromHours(24)), sys::TimeSpan.FromSeconds(20), 1.5, sys::TimeSpan.FromSeconds(45)),
        };

        /// <summary>
        /// The settings to use for the <see cref="gcl::LocationsClient"/> associated with the client.
        /// </summary>
        public gcl::LocationsSettings LocationsSettings { get; set; } = gcl::LocationsSettings.GetDefault();

        /// <summary>
        /// The settings to use for the <see cref="gciv::IAMPolicyClient"/> associated with the client.
        /// </summary>
        public gciv::IAMPolicySettings IAMPolicySettings { get; set; } = gciv::IAMPolicySettings.GetDefault();

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="SemanticGovernancePolicyServiceSettings"/> object.</returns>
        public SemanticGovernancePolicyServiceSettings Clone() => new SemanticGovernancePolicyServiceSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="SemanticGovernancePolicyServiceClient"/> to provide simple configuration of
    /// credentials, endpoint etc.
    /// </summary>
    public sealed partial class SemanticGovernancePolicyServiceClientBuilder : gaxgrpc::ClientBuilderBase<SemanticGovernancePolicyServiceClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public SemanticGovernancePolicyServiceSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public SemanticGovernancePolicyServiceClientBuilder() : base(SemanticGovernancePolicyServiceClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref SemanticGovernancePolicyServiceClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<SemanticGovernancePolicyServiceClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override SemanticGovernancePolicyServiceClient Build()
        {
            SemanticGovernancePolicyServiceClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<SemanticGovernancePolicyServiceClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<SemanticGovernancePolicyServiceClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private SemanticGovernancePolicyServiceClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return SemanticGovernancePolicyServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<SemanticGovernancePolicyServiceClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return SemanticGovernancePolicyServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => SemanticGovernancePolicyServiceClient.ChannelPool;
    }

    /// <summary>SemanticGovernancePolicyService client wrapper, for convenient use.</summary>
    /// <remarks>
    /// Manages SemanticGovernancePolicies.
    /// A SemanticGovernancePolicy is a resource that represents a user-specified
    /// policy applied to an Agent and optionally a specific Tool within that Agent.
    /// </remarks>
    public abstract partial class SemanticGovernancePolicyServiceClient
    {
        /// <summary>
        /// The default endpoint for the SemanticGovernancePolicyService service, which is a host of
        /// "aiplatform.googleapis.com" and a port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "aiplatform.googleapis.com:443";

        /// <summary>The default SemanticGovernancePolicyService scopes.</summary>
        /// <remarks>
        /// The default SemanticGovernancePolicyService scopes are:
        /// <list type="bullet">
        /// <item><description>https://www.googleapis.com/auth/cloud-platform</description></item>
        /// </list>
        /// </remarks>
        public static scg::IReadOnlyList<string> DefaultScopes { get; } = new sco::ReadOnlyCollection<string>(new string[]
        {
            "https://www.googleapis.com/auth/cloud-platform",
        });

        /// <summary>The service metadata associated with this client type.</summary>
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(SemanticGovernancePolicyService.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Grpc | gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="SemanticGovernancePolicyServiceClient"/> using the default credentials,
        /// endpoint and settings. To specify custom credentials or other settings, use
        /// <see cref="SemanticGovernancePolicyServiceClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="SemanticGovernancePolicyServiceClient"/>.</returns>
        public static stt::Task<SemanticGovernancePolicyServiceClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new SemanticGovernancePolicyServiceClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="SemanticGovernancePolicyServiceClient"/> using the default credentials,
        /// endpoint and settings. To specify custom credentials or other settings, use
        /// <see cref="SemanticGovernancePolicyServiceClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="SemanticGovernancePolicyServiceClient"/>.</returns>
        public static SemanticGovernancePolicyServiceClient Create() =>
            new SemanticGovernancePolicyServiceClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="SemanticGovernancePolicyServiceClient"/> which uses the specified call invoker for
        /// remote operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="SemanticGovernancePolicyServiceSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="SemanticGovernancePolicyServiceClient"/>.</returns>
        internal static SemanticGovernancePolicyServiceClient Create(grpccore::CallInvoker callInvoker, SemanticGovernancePolicyServiceSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            SemanticGovernancePolicyService.SemanticGovernancePolicyServiceClient grpcClient = new SemanticGovernancePolicyService.SemanticGovernancePolicyServiceClient(callInvoker);
            return new SemanticGovernancePolicyServiceClientImpl(grpcClient, settings, logger);
        }

        /// <summary>
        /// Shuts down any channels automatically created by <see cref="Create()"/> and
        /// <see cref="CreateAsync(st::CancellationToken)"/>. Channels which weren't automatically created are not
        /// affected.
        /// </summary>
        /// <remarks>
        /// After calling this method, further calls to <see cref="Create()"/> and
        /// <see cref="CreateAsync(st::CancellationToken)"/> will create new channels, which could in turn be shut down
        /// by another call to this method.
        /// </remarks>
        /// <returns>A task representing the asynchronous shutdown operation.</returns>
        public static stt::Task ShutdownDefaultChannelsAsync() => ChannelPool.ShutdownChannelsAsync();

        /// <summary>The underlying gRPC SemanticGovernancePolicyService client</summary>
        public virtual SemanticGovernancePolicyService.SemanticGovernancePolicyServiceClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>The <see cref="gcl::LocationsClient"/> associated with this client.</summary>
        public virtual gcl::LocationsClient LocationsClient => throw new sys::NotImplementedException();

        /// <summary>The <see cref="gciv::IAMPolicyClient"/> associated with this client.</summary>
        public virtual gciv::IAMPolicyClient IAMPolicyClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> CreateSemanticGovernancePolicy(CreateSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>> CreateSemanticGovernancePolicyAsync(CreateSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>> CreateSemanticGovernancePolicyAsync(CreateSemanticGovernancePolicyRequest request, st::CancellationToken cancellationToken) =>
            CreateSemanticGovernancePolicyAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>The long-running operations client for <c>CreateSemanticGovernancePolicy</c>.</summary>
        public virtual lro::OperationsClient CreateSemanticGovernancePolicyOperationsClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Poll an operation once, using an <c>operationName</c> from a previous invocation of
        /// <c>CreateSemanticGovernancePolicy</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The result of polling the operation.</returns>
        public virtual lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> PollOnceCreateSemanticGovernancePolicy(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>.PollOnceFromName(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), CreateSemanticGovernancePolicyOperationsClient, callSettings);

        /// <summary>
        /// Asynchronously poll an operation once, using an <c>operationName</c> from a previous invocation of
        /// <c>CreateSemanticGovernancePolicy</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A task representing the result of polling the operation.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>> PollOnceCreateSemanticGovernancePolicyAsync(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>.PollOnceFromNameAsync(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), CreateSemanticGovernancePolicyOperationsClient, callSettings);

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="parent">
        /// Required. The resource name of the Location into which to create the
        /// SemanticGovernancePolicy. Format: `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="semanticGovernancePolicy">
        /// Required. The SemanticGovernancePolicy to create.
        /// </param>
        /// <param name="semanticGovernancePolicyId">
        /// Required. The ID to use for the SemanticGovernancePolicy, which will become
        /// the final component of the SemanticGovernancePolicy's resource name.
        /// 
        /// This value may be up to 63 characters, and valid characters are
        /// `[a-z0-9-]`. The first character cannot be a number or hyphen. The last
        /// character must be a letter or a number.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> CreateSemanticGovernancePolicy(string parent, SemanticGovernancePolicy semanticGovernancePolicy, string semanticGovernancePolicyId, gaxgrpc::CallSettings callSettings = null) =>
            CreateSemanticGovernancePolicy(new CreateSemanticGovernancePolicyRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                SemanticGovernancePolicy = gax::GaxPreconditions.CheckNotNull(semanticGovernancePolicy, nameof(semanticGovernancePolicy)),
                SemanticGovernancePolicyId = gax::GaxPreconditions.CheckNotNullOrEmpty(semanticGovernancePolicyId, nameof(semanticGovernancePolicyId)),
            }, callSettings);

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="parent">
        /// Required. The resource name of the Location into which to create the
        /// SemanticGovernancePolicy. Format: `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="semanticGovernancePolicy">
        /// Required. The SemanticGovernancePolicy to create.
        /// </param>
        /// <param name="semanticGovernancePolicyId">
        /// Required. The ID to use for the SemanticGovernancePolicy, which will become
        /// the final component of the SemanticGovernancePolicy's resource name.
        /// 
        /// This value may be up to 63 characters, and valid characters are
        /// `[a-z0-9-]`. The first character cannot be a number or hyphen. The last
        /// character must be a letter or a number.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>> CreateSemanticGovernancePolicyAsync(string parent, SemanticGovernancePolicy semanticGovernancePolicy, string semanticGovernancePolicyId, gaxgrpc::CallSettings callSettings = null) =>
            CreateSemanticGovernancePolicyAsync(new CreateSemanticGovernancePolicyRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                SemanticGovernancePolicy = gax::GaxPreconditions.CheckNotNull(semanticGovernancePolicy, nameof(semanticGovernancePolicy)),
                SemanticGovernancePolicyId = gax::GaxPreconditions.CheckNotNullOrEmpty(semanticGovernancePolicyId, nameof(semanticGovernancePolicyId)),
            }, callSettings);

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="parent">
        /// Required. The resource name of the Location into which to create the
        /// SemanticGovernancePolicy. Format: `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="semanticGovernancePolicy">
        /// Required. The SemanticGovernancePolicy to create.
        /// </param>
        /// <param name="semanticGovernancePolicyId">
        /// Required. The ID to use for the SemanticGovernancePolicy, which will become
        /// the final component of the SemanticGovernancePolicy's resource name.
        /// 
        /// This value may be up to 63 characters, and valid characters are
        /// `[a-z0-9-]`. The first character cannot be a number or hyphen. The last
        /// character must be a letter or a number.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>> CreateSemanticGovernancePolicyAsync(string parent, SemanticGovernancePolicy semanticGovernancePolicy, string semanticGovernancePolicyId, st::CancellationToken cancellationToken) =>
            CreateSemanticGovernancePolicyAsync(parent, semanticGovernancePolicy, semanticGovernancePolicyId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="parent">
        /// Required. The resource name of the Location into which to create the
        /// SemanticGovernancePolicy. Format: `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="semanticGovernancePolicy">
        /// Required. The SemanticGovernancePolicy to create.
        /// </param>
        /// <param name="semanticGovernancePolicyId">
        /// Required. The ID to use for the SemanticGovernancePolicy, which will become
        /// the final component of the SemanticGovernancePolicy's resource name.
        /// 
        /// This value may be up to 63 characters, and valid characters are
        /// `[a-z0-9-]`. The first character cannot be a number or hyphen. The last
        /// character must be a letter or a number.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> CreateSemanticGovernancePolicy(gagr::LocationName parent, SemanticGovernancePolicy semanticGovernancePolicy, string semanticGovernancePolicyId, gaxgrpc::CallSettings callSettings = null) =>
            CreateSemanticGovernancePolicy(new CreateSemanticGovernancePolicyRequest
            {
                ParentAsLocationName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                SemanticGovernancePolicy = gax::GaxPreconditions.CheckNotNull(semanticGovernancePolicy, nameof(semanticGovernancePolicy)),
                SemanticGovernancePolicyId = gax::GaxPreconditions.CheckNotNullOrEmpty(semanticGovernancePolicyId, nameof(semanticGovernancePolicyId)),
            }, callSettings);

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="parent">
        /// Required. The resource name of the Location into which to create the
        /// SemanticGovernancePolicy. Format: `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="semanticGovernancePolicy">
        /// Required. The SemanticGovernancePolicy to create.
        /// </param>
        /// <param name="semanticGovernancePolicyId">
        /// Required. The ID to use for the SemanticGovernancePolicy, which will become
        /// the final component of the SemanticGovernancePolicy's resource name.
        /// 
        /// This value may be up to 63 characters, and valid characters are
        /// `[a-z0-9-]`. The first character cannot be a number or hyphen. The last
        /// character must be a letter or a number.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>> CreateSemanticGovernancePolicyAsync(gagr::LocationName parent, SemanticGovernancePolicy semanticGovernancePolicy, string semanticGovernancePolicyId, gaxgrpc::CallSettings callSettings = null) =>
            CreateSemanticGovernancePolicyAsync(new CreateSemanticGovernancePolicyRequest
            {
                ParentAsLocationName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                SemanticGovernancePolicy = gax::GaxPreconditions.CheckNotNull(semanticGovernancePolicy, nameof(semanticGovernancePolicy)),
                SemanticGovernancePolicyId = gax::GaxPreconditions.CheckNotNullOrEmpty(semanticGovernancePolicyId, nameof(semanticGovernancePolicyId)),
            }, callSettings);

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="parent">
        /// Required. The resource name of the Location into which to create the
        /// SemanticGovernancePolicy. Format: `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="semanticGovernancePolicy">
        /// Required. The SemanticGovernancePolicy to create.
        /// </param>
        /// <param name="semanticGovernancePolicyId">
        /// Required. The ID to use for the SemanticGovernancePolicy, which will become
        /// the final component of the SemanticGovernancePolicy's resource name.
        /// 
        /// This value may be up to 63 characters, and valid characters are
        /// `[a-z0-9-]`. The first character cannot be a number or hyphen. The last
        /// character must be a letter or a number.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>> CreateSemanticGovernancePolicyAsync(gagr::LocationName parent, SemanticGovernancePolicy semanticGovernancePolicy, string semanticGovernancePolicyId, st::CancellationToken cancellationToken) =>
            CreateSemanticGovernancePolicyAsync(parent, semanticGovernancePolicy, semanticGovernancePolicyId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SemanticGovernancePolicy GetSemanticGovernancePolicy(GetSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SemanticGovernancePolicy> GetSemanticGovernancePolicyAsync(GetSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SemanticGovernancePolicy> GetSemanticGovernancePolicyAsync(GetSemanticGovernancePolicyRequest request, st::CancellationToken cancellationToken) =>
            GetSemanticGovernancePolicyAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SemanticGovernancePolicy GetSemanticGovernancePolicy(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetSemanticGovernancePolicy(new GetSemanticGovernancePolicyRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SemanticGovernancePolicy> GetSemanticGovernancePolicyAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetSemanticGovernancePolicyAsync(new GetSemanticGovernancePolicyRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SemanticGovernancePolicy> GetSemanticGovernancePolicyAsync(string name, st::CancellationToken cancellationToken) =>
            GetSemanticGovernancePolicyAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SemanticGovernancePolicy GetSemanticGovernancePolicy(SemanticGovernancePolicyName name, gaxgrpc::CallSettings callSettings = null) =>
            GetSemanticGovernancePolicy(new GetSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicyName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SemanticGovernancePolicy> GetSemanticGovernancePolicyAsync(SemanticGovernancePolicyName name, gaxgrpc::CallSettings callSettings = null) =>
            GetSemanticGovernancePolicyAsync(new GetSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicyName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SemanticGovernancePolicy> GetSemanticGovernancePolicyAsync(SemanticGovernancePolicyName name, st::CancellationToken cancellationToken) =>
            GetSemanticGovernancePolicyAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists SemanticGovernancePolicies in a given location.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SemanticGovernancePolicy"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> ListSemanticGovernancePolicies(ListSemanticGovernancePoliciesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists SemanticGovernancePolicies in a given location.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SemanticGovernancePolicy"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> ListSemanticGovernancePoliciesAsync(ListSemanticGovernancePoliciesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists SemanticGovernancePolicies in a given location.
        /// </summary>
        /// <param name="parent">
        /// Required. The resource name of the Location from which to list the
        /// SemanticGovernancePolicies. Format:
        /// `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="pageToken">
        /// The token returned from the previous request. A value of <c>null</c> or an empty string retrieves the first
        /// page.
        /// </param>
        /// <param name="pageSize">
        /// The size of page to request. The response will not be larger than this, but may be smaller. A value of
        /// <c>null</c> or <c>0</c> uses a server-defined page size.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SemanticGovernancePolicy"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> ListSemanticGovernancePolicies(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListSemanticGovernancePoliciesRequest request = new ListSemanticGovernancePoliciesRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListSemanticGovernancePolicies(request, callSettings);
        }

        /// <summary>
        /// Lists SemanticGovernancePolicies in a given location.
        /// </summary>
        /// <param name="parent">
        /// Required. The resource name of the Location from which to list the
        /// SemanticGovernancePolicies. Format:
        /// `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="pageToken">
        /// The token returned from the previous request. A value of <c>null</c> or an empty string retrieves the first
        /// page.
        /// </param>
        /// <param name="pageSize">
        /// The size of page to request. The response will not be larger than this, but may be smaller. A value of
        /// <c>null</c> or <c>0</c> uses a server-defined page size.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SemanticGovernancePolicy"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> ListSemanticGovernancePoliciesAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListSemanticGovernancePoliciesRequest request = new ListSemanticGovernancePoliciesRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListSemanticGovernancePoliciesAsync(request, callSettings);
        }

        /// <summary>
        /// Lists SemanticGovernancePolicies in a given location.
        /// </summary>
        /// <param name="parent">
        /// Required. The resource name of the Location from which to list the
        /// SemanticGovernancePolicies. Format:
        /// `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="pageToken">
        /// The token returned from the previous request. A value of <c>null</c> or an empty string retrieves the first
        /// page.
        /// </param>
        /// <param name="pageSize">
        /// The size of page to request. The response will not be larger than this, but may be smaller. A value of
        /// <c>null</c> or <c>0</c> uses a server-defined page size.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SemanticGovernancePolicy"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> ListSemanticGovernancePolicies(gagr::LocationName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListSemanticGovernancePoliciesRequest request = new ListSemanticGovernancePoliciesRequest
            {
                ParentAsLocationName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListSemanticGovernancePolicies(request, callSettings);
        }

        /// <summary>
        /// Lists SemanticGovernancePolicies in a given location.
        /// </summary>
        /// <param name="parent">
        /// Required. The resource name of the Location from which to list the
        /// SemanticGovernancePolicies. Format:
        /// `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="pageToken">
        /// The token returned from the previous request. A value of <c>null</c> or an empty string retrieves the first
        /// page.
        /// </param>
        /// <param name="pageSize">
        /// The size of page to request. The response will not be larger than this, but may be smaller. A value of
        /// <c>null</c> or <c>0</c> uses a server-defined page size.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SemanticGovernancePolicy"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> ListSemanticGovernancePoliciesAsync(gagr::LocationName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListSemanticGovernancePoliciesRequest request = new ListSemanticGovernancePoliciesRequest
            {
                ParentAsLocationName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListSemanticGovernancePoliciesAsync(request, callSettings);
        }

        /// <summary>
        /// Updates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> UpdateSemanticGovernancePolicy(UpdateSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Updates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata>> UpdateSemanticGovernancePolicyAsync(UpdateSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Updates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata>> UpdateSemanticGovernancePolicyAsync(UpdateSemanticGovernancePolicyRequest request, st::CancellationToken cancellationToken) =>
            UpdateSemanticGovernancePolicyAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>The long-running operations client for <c>UpdateSemanticGovernancePolicy</c>.</summary>
        public virtual lro::OperationsClient UpdateSemanticGovernancePolicyOperationsClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Poll an operation once, using an <c>operationName</c> from a previous invocation of
        /// <c>UpdateSemanticGovernancePolicy</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The result of polling the operation.</returns>
        public virtual lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> PollOnceUpdateSemanticGovernancePolicy(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata>.PollOnceFromName(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), UpdateSemanticGovernancePolicyOperationsClient, callSettings);

        /// <summary>
        /// Asynchronously poll an operation once, using an <c>operationName</c> from a previous invocation of
        /// <c>UpdateSemanticGovernancePolicy</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A task representing the result of polling the operation.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata>> PollOnceUpdateSemanticGovernancePolicyAsync(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata>.PollOnceFromNameAsync(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), UpdateSemanticGovernancePolicyOperationsClient, callSettings);

        /// <summary>
        /// Updates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="semanticGovernancePolicy">
        /// Required. The SemanticGovernancePolicy to update.
        /// 
        /// The SemanticGovernancePolicy's `name` field is used to identify the
        /// SemanticGovernancePolicy to update. Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="updateMask">
        /// Optional. `update_mask` is used to specify the fields to be overwritten in
        /// the SemanticGovernancePolicy resource by the update. The fields specified
        /// in the `update_mask` are relative to the resource, not the full request. A
        /// field will be overwritten if it is in the mask. If the mask is not present,
        /// then all fields that are populated in the request message will be
        /// overwritten. Set the `update_mask` to `*` to override all fields.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> UpdateSemanticGovernancePolicy(SemanticGovernancePolicy semanticGovernancePolicy, wkt::FieldMask updateMask, gaxgrpc::CallSettings callSettings = null) =>
            UpdateSemanticGovernancePolicy(new UpdateSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicy = gax::GaxPreconditions.CheckNotNull(semanticGovernancePolicy, nameof(semanticGovernancePolicy)),
                UpdateMask = updateMask,
            }, callSettings);

        /// <summary>
        /// Updates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="semanticGovernancePolicy">
        /// Required. The SemanticGovernancePolicy to update.
        /// 
        /// The SemanticGovernancePolicy's `name` field is used to identify the
        /// SemanticGovernancePolicy to update. Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="updateMask">
        /// Optional. `update_mask` is used to specify the fields to be overwritten in
        /// the SemanticGovernancePolicy resource by the update. The fields specified
        /// in the `update_mask` are relative to the resource, not the full request. A
        /// field will be overwritten if it is in the mask. If the mask is not present,
        /// then all fields that are populated in the request message will be
        /// overwritten. Set the `update_mask` to `*` to override all fields.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata>> UpdateSemanticGovernancePolicyAsync(SemanticGovernancePolicy semanticGovernancePolicy, wkt::FieldMask updateMask, gaxgrpc::CallSettings callSettings = null) =>
            UpdateSemanticGovernancePolicyAsync(new UpdateSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicy = gax::GaxPreconditions.CheckNotNull(semanticGovernancePolicy, nameof(semanticGovernancePolicy)),
                UpdateMask = updateMask,
            }, callSettings);

        /// <summary>
        /// Updates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="semanticGovernancePolicy">
        /// Required. The SemanticGovernancePolicy to update.
        /// 
        /// The SemanticGovernancePolicy's `name` field is used to identify the
        /// SemanticGovernancePolicy to update. Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="updateMask">
        /// Optional. `update_mask` is used to specify the fields to be overwritten in
        /// the SemanticGovernancePolicy resource by the update. The fields specified
        /// in the `update_mask` are relative to the resource, not the full request. A
        /// field will be overwritten if it is in the mask. If the mask is not present,
        /// then all fields that are populated in the request message will be
        /// overwritten. Set the `update_mask` to `*` to override all fields.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata>> UpdateSemanticGovernancePolicyAsync(SemanticGovernancePolicy semanticGovernancePolicy, wkt::FieldMask updateMask, st::CancellationToken cancellationToken) =>
            UpdateSemanticGovernancePolicyAsync(semanticGovernancePolicy, updateMask, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata> DeleteSemanticGovernancePolicy(DeleteSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>> DeleteSemanticGovernancePolicyAsync(DeleteSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>> DeleteSemanticGovernancePolicyAsync(DeleteSemanticGovernancePolicyRequest request, st::CancellationToken cancellationToken) =>
            DeleteSemanticGovernancePolicyAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>The long-running operations client for <c>DeleteSemanticGovernancePolicy</c>.</summary>
        public virtual lro::OperationsClient DeleteSemanticGovernancePolicyOperationsClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Poll an operation once, using an <c>operationName</c> from a previous invocation of
        /// <c>DeleteSemanticGovernancePolicy</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The result of polling the operation.</returns>
        public virtual lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata> PollOnceDeleteSemanticGovernancePolicy(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>.PollOnceFromName(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), DeleteSemanticGovernancePolicyOperationsClient, callSettings);

        /// <summary>
        /// Asynchronously poll an operation once, using an <c>operationName</c> from a previous invocation of
        /// <c>DeleteSemanticGovernancePolicy</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A task representing the result of polling the operation.</returns>
        public virtual stt::Task<lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>> PollOnceDeleteSemanticGovernancePolicyAsync(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>.PollOnceFromNameAsync(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), DeleteSemanticGovernancePolicyOperationsClient, callSettings);

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource to be deleted.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata> DeleteSemanticGovernancePolicy(string name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteSemanticGovernancePolicy(new DeleteSemanticGovernancePolicyRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource to be deleted.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>> DeleteSemanticGovernancePolicyAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteSemanticGovernancePolicyAsync(new DeleteSemanticGovernancePolicyRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource to be deleted.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>> DeleteSemanticGovernancePolicyAsync(string name, st::CancellationToken cancellationToken) =>
            DeleteSemanticGovernancePolicyAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource to be deleted.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata> DeleteSemanticGovernancePolicy(SemanticGovernancePolicyName name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteSemanticGovernancePolicy(new DeleteSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicyName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource to be deleted.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>> DeleteSemanticGovernancePolicyAsync(SemanticGovernancePolicyName name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteSemanticGovernancePolicyAsync(new DeleteSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicyName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the SemanticGovernancePolicy resource to be deleted.
        /// Format:
        /// `projects/{project}/locations/{location}/semanticGovernancePolicies/{semantic_governance_policy}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>> DeleteSemanticGovernancePolicyAsync(SemanticGovernancePolicyName name, st::CancellationToken cancellationToken) =>
            DeleteSemanticGovernancePolicyAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));
    }

    /// <summary>SemanticGovernancePolicyService client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// Manages SemanticGovernancePolicies.
    /// A SemanticGovernancePolicy is a resource that represents a user-specified
    /// policy applied to an Agent and optionally a specific Tool within that Agent.
    /// </remarks>
    public sealed partial class SemanticGovernancePolicyServiceClientImpl : SemanticGovernancePolicyServiceClient
    {
        private readonly gaxgrpc::ApiCall<CreateSemanticGovernancePolicyRequest, lro::Operation> _callCreateSemanticGovernancePolicy;

        private readonly gaxgrpc::ApiCall<GetSemanticGovernancePolicyRequest, SemanticGovernancePolicy> _callGetSemanticGovernancePolicy;

        private readonly gaxgrpc::ApiCall<ListSemanticGovernancePoliciesRequest, ListSemanticGovernancePoliciesResponse> _callListSemanticGovernancePolicies;

        private readonly gaxgrpc::ApiCall<UpdateSemanticGovernancePolicyRequest, lro::Operation> _callUpdateSemanticGovernancePolicy;

        private readonly gaxgrpc::ApiCall<DeleteSemanticGovernancePolicyRequest, lro::Operation> _callDeleteSemanticGovernancePolicy;

        /// <summary>
        /// Constructs a client wrapper for the SemanticGovernancePolicyService service, with the specified gRPC client
        /// and settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">
        /// The base <see cref="SemanticGovernancePolicyServiceSettings"/> used within this client.
        /// </param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public SemanticGovernancePolicyServiceClientImpl(SemanticGovernancePolicyService.SemanticGovernancePolicyServiceClient grpcClient, SemanticGovernancePolicyServiceSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            SemanticGovernancePolicyServiceSettings effectiveSettings = settings ?? SemanticGovernancePolicyServiceSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            CreateSemanticGovernancePolicyOperationsClient = new lro::OperationsClientImpl(grpcClient.CreateOperationsClient(), effectiveSettings.CreateSemanticGovernancePolicyOperationsSettings, logger);
            UpdateSemanticGovernancePolicyOperationsClient = new lro::OperationsClientImpl(grpcClient.CreateOperationsClient(), effectiveSettings.UpdateSemanticGovernancePolicyOperationsSettings, logger);
            DeleteSemanticGovernancePolicyOperationsClient = new lro::OperationsClientImpl(grpcClient.CreateOperationsClient(), effectiveSettings.DeleteSemanticGovernancePolicyOperationsSettings, logger);
            LocationsClient = new gcl::LocationsClientImpl(grpcClient.CreateLocationsClient(), effectiveSettings.LocationsSettings, logger);
            IAMPolicyClient = new gciv::IAMPolicyClientImpl(grpcClient.CreateIAMPolicyClient(), effectiveSettings.IAMPolicySettings, logger);
            _callCreateSemanticGovernancePolicy = clientHelper.BuildApiCall<CreateSemanticGovernancePolicyRequest, lro::Operation>("CreateSemanticGovernancePolicy", grpcClient.CreateSemanticGovernancePolicyAsync, grpcClient.CreateSemanticGovernancePolicy, effectiveSettings.CreateSemanticGovernancePolicySettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callCreateSemanticGovernancePolicy);
            Modify_CreateSemanticGovernancePolicyApiCall(ref _callCreateSemanticGovernancePolicy);
            _callGetSemanticGovernancePolicy = clientHelper.BuildApiCall<GetSemanticGovernancePolicyRequest, SemanticGovernancePolicy>("GetSemanticGovernancePolicy", grpcClient.GetSemanticGovernancePolicyAsync, grpcClient.GetSemanticGovernancePolicy, effectiveSettings.GetSemanticGovernancePolicySettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetSemanticGovernancePolicy);
            Modify_GetSemanticGovernancePolicyApiCall(ref _callGetSemanticGovernancePolicy);
            _callListSemanticGovernancePolicies = clientHelper.BuildApiCall<ListSemanticGovernancePoliciesRequest, ListSemanticGovernancePoliciesResponse>("ListSemanticGovernancePolicies", grpcClient.ListSemanticGovernancePoliciesAsync, grpcClient.ListSemanticGovernancePolicies, effectiveSettings.ListSemanticGovernancePoliciesSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListSemanticGovernancePolicies);
            Modify_ListSemanticGovernancePoliciesApiCall(ref _callListSemanticGovernancePolicies);
            _callUpdateSemanticGovernancePolicy = clientHelper.BuildApiCall<UpdateSemanticGovernancePolicyRequest, lro::Operation>("UpdateSemanticGovernancePolicy", grpcClient.UpdateSemanticGovernancePolicyAsync, grpcClient.UpdateSemanticGovernancePolicy, effectiveSettings.UpdateSemanticGovernancePolicySettings).WithGoogleRequestParam("semantic_governance_policy.name", request => request.SemanticGovernancePolicy?.Name);
            Modify_ApiCall(ref _callUpdateSemanticGovernancePolicy);
            Modify_UpdateSemanticGovernancePolicyApiCall(ref _callUpdateSemanticGovernancePolicy);
            _callDeleteSemanticGovernancePolicy = clientHelper.BuildApiCall<DeleteSemanticGovernancePolicyRequest, lro::Operation>("DeleteSemanticGovernancePolicy", grpcClient.DeleteSemanticGovernancePolicyAsync, grpcClient.DeleteSemanticGovernancePolicy, effectiveSettings.DeleteSemanticGovernancePolicySettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callDeleteSemanticGovernancePolicy);
            Modify_DeleteSemanticGovernancePolicyApiCall(ref _callDeleteSemanticGovernancePolicy);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_CreateSemanticGovernancePolicyApiCall(ref gaxgrpc::ApiCall<CreateSemanticGovernancePolicyRequest, lro::Operation> call);

        partial void Modify_GetSemanticGovernancePolicyApiCall(ref gaxgrpc::ApiCall<GetSemanticGovernancePolicyRequest, SemanticGovernancePolicy> call);

        partial void Modify_ListSemanticGovernancePoliciesApiCall(ref gaxgrpc::ApiCall<ListSemanticGovernancePoliciesRequest, ListSemanticGovernancePoliciesResponse> call);

        partial void Modify_UpdateSemanticGovernancePolicyApiCall(ref gaxgrpc::ApiCall<UpdateSemanticGovernancePolicyRequest, lro::Operation> call);

        partial void Modify_DeleteSemanticGovernancePolicyApiCall(ref gaxgrpc::ApiCall<DeleteSemanticGovernancePolicyRequest, lro::Operation> call);

        partial void OnConstruction(SemanticGovernancePolicyService.SemanticGovernancePolicyServiceClient grpcClient, SemanticGovernancePolicyServiceSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC SemanticGovernancePolicyService client</summary>
        public override SemanticGovernancePolicyService.SemanticGovernancePolicyServiceClient GrpcClient { get; }

        /// <summary>The <see cref="gcl::LocationsClient"/> associated with this client.</summary>
        public override gcl::LocationsClient LocationsClient { get; }

        /// <summary>The <see cref="gciv::IAMPolicyClient"/> associated with this client.</summary>
        public override gciv::IAMPolicyClient IAMPolicyClient { get; }

        partial void Modify_CreateSemanticGovernancePolicyRequest(ref CreateSemanticGovernancePolicyRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_GetSemanticGovernancePolicyRequest(ref GetSemanticGovernancePolicyRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListSemanticGovernancePoliciesRequest(ref ListSemanticGovernancePoliciesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_UpdateSemanticGovernancePolicyRequest(ref UpdateSemanticGovernancePolicyRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_DeleteSemanticGovernancePolicyRequest(ref DeleteSemanticGovernancePolicyRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>The long-running operations client for <c>CreateSemanticGovernancePolicy</c>.</summary>
        public override lro::OperationsClient CreateSemanticGovernancePolicyOperationsClient { get; }

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> CreateSemanticGovernancePolicy(CreateSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateSemanticGovernancePolicyRequest(ref request, ref callSettings);
            return new lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>(_callCreateSemanticGovernancePolicy.Sync(request, callSettings), CreateSemanticGovernancePolicyOperationsClient);
        }

        /// <summary>
        /// Creates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override async stt::Task<lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>> CreateSemanticGovernancePolicyAsync(CreateSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateSemanticGovernancePolicyRequest(ref request, ref callSettings);
            return new lro::Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata>(await _callCreateSemanticGovernancePolicy.Async(request, callSettings).ConfigureAwait(false), CreateSemanticGovernancePolicyOperationsClient);
        }

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SemanticGovernancePolicy GetSemanticGovernancePolicy(GetSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetSemanticGovernancePolicyRequest(ref request, ref callSettings);
            return _callGetSemanticGovernancePolicy.Sync(request, callSettings);
        }

        /// <summary>
        /// Gets a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SemanticGovernancePolicy> GetSemanticGovernancePolicyAsync(GetSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetSemanticGovernancePolicyRequest(ref request, ref callSettings);
            return _callGetSemanticGovernancePolicy.Async(request, callSettings);
        }

        /// <summary>
        /// Lists SemanticGovernancePolicies in a given location.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SemanticGovernancePolicy"/> resources.</returns>
        public override gax::PagedEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> ListSemanticGovernancePolicies(ListSemanticGovernancePoliciesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListSemanticGovernancePoliciesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListSemanticGovernancePoliciesRequest, ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy>(_callListSemanticGovernancePolicies, request, callSettings);
        }

        /// <summary>
        /// Lists SemanticGovernancePolicies in a given location.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SemanticGovernancePolicy"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> ListSemanticGovernancePoliciesAsync(ListSemanticGovernancePoliciesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListSemanticGovernancePoliciesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListSemanticGovernancePoliciesRequest, ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy>(_callListSemanticGovernancePolicies, request, callSettings);
        }

        /// <summary>The long-running operations client for <c>UpdateSemanticGovernancePolicy</c>.</summary>
        public override lro::OperationsClient UpdateSemanticGovernancePolicyOperationsClient { get; }

        /// <summary>
        /// Updates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> UpdateSemanticGovernancePolicy(UpdateSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_UpdateSemanticGovernancePolicyRequest(ref request, ref callSettings);
            return new lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata>(_callUpdateSemanticGovernancePolicy.Sync(request, callSettings), UpdateSemanticGovernancePolicyOperationsClient);
        }

        /// <summary>
        /// Updates a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override async stt::Task<lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata>> UpdateSemanticGovernancePolicyAsync(UpdateSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_UpdateSemanticGovernancePolicyRequest(ref request, ref callSettings);
            return new lro::Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata>(await _callUpdateSemanticGovernancePolicy.Async(request, callSettings).ConfigureAwait(false), UpdateSemanticGovernancePolicyOperationsClient);
        }

        /// <summary>The long-running operations client for <c>DeleteSemanticGovernancePolicy</c>.</summary>
        public override lro::OperationsClient DeleteSemanticGovernancePolicyOperationsClient { get; }

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata> DeleteSemanticGovernancePolicy(DeleteSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_DeleteSemanticGovernancePolicyRequest(ref request, ref callSettings);
            return new lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>(_callDeleteSemanticGovernancePolicy.Sync(request, callSettings), DeleteSemanticGovernancePolicyOperationsClient);
        }

        /// <summary>
        /// Deletes a SemanticGovernancePolicy.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override async stt::Task<lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>> DeleteSemanticGovernancePolicyAsync(DeleteSemanticGovernancePolicyRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_DeleteSemanticGovernancePolicyRequest(ref request, ref callSettings);
            return new lro::Operation<wkt::Empty, DeleteSemanticGovernancePolicyOperationMetadata>(await _callDeleteSemanticGovernancePolicy.Async(request, callSettings).ConfigureAwait(false), DeleteSemanticGovernancePolicyOperationsClient);
        }
    }

    public partial class ListSemanticGovernancePoliciesRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListSemanticGovernancePoliciesResponse : gaxgrpc::IPageResponse<SemanticGovernancePolicy>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<SemanticGovernancePolicy> GetEnumerator() => SemanticGovernancePolicies.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static partial class SemanticGovernancePolicyService
    {
        public partial class SemanticGovernancePolicyServiceClient
        {
            /// <summary>
            /// Creates a new instance of <see cref="lro::Operations.OperationsClient"/> using the same call invoker as
            /// this client.
            /// </summary>
            /// <returns>A new Operations client for the same target as this client.</returns>
            public virtual lro::Operations.OperationsClient CreateOperationsClient() =>
                new lro::Operations.OperationsClient(CallInvoker);
        }
    }

    public static partial class SemanticGovernancePolicyService
    {
        public partial class SemanticGovernancePolicyServiceClient
        {
            /// <summary>
            /// Creates a new instance of <see cref="gcl::Locations.LocationsClient"/> using the same call invoker as
            /// this client.
            /// </summary>
            /// <returns>
            /// A new <see cref="gcl::Locations.LocationsClient"/> for the same target as this client.
            /// </returns>
            public virtual gcl::Locations.LocationsClient CreateLocationsClient() =>
                new gcl::Locations.LocationsClient(CallInvoker);

            /// <summary>
            /// Creates a new instance of <see cref="gciv::IAMPolicy.IAMPolicyClient"/> using the same call invoker as
            /// this client.
            /// </summary>
            /// <returns>
            /// A new <see cref="gciv::IAMPolicy.IAMPolicyClient"/> for the same target as this client.
            /// </returns>
            public virtual gciv::IAMPolicy.IAMPolicyClient CreateIAMPolicyClient() =>
                new gciv::IAMPolicy.IAMPolicyClient(CallInvoker);
        }
    }
}
