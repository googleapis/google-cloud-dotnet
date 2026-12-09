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
using gax = Google.Api.Gax;
using gaxgrpc = Google.Api.Gax.Grpc;
using grpccore = Grpc.Core;
using grpcinter = Grpc.Core.Interceptors;
using mel = Microsoft.Extensions.Logging;
using proto = Google.Protobuf;
using sc = System.Collections;
using scg = System.Collections.Generic;
using sco = System.Collections.ObjectModel;
using st = System.Threading;
using stt = System.Threading.Tasks;
using sys = System;
using wkt = Google.Protobuf.WellKnownTypes;

namespace Google.Ads.AdManager.V1
{
    /// <summary>Settings for <see cref="PricingRuleServiceClient"/> instances.</summary>
    public sealed partial class PricingRuleServiceSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="PricingRuleServiceSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="PricingRuleServiceSettings"/>.</returns>
        public static PricingRuleServiceSettings GetDefault() => new PricingRuleServiceSettings();

        /// <summary>Constructs a new <see cref="PricingRuleServiceSettings"/> object with default settings.</summary>
        public PricingRuleServiceSettings()
        {
        }

        private PricingRuleServiceSettings(PricingRuleServiceSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            GetPricingRuleSettings = existing.GetPricingRuleSettings;
            ListPricingRulesSettings = existing.ListPricingRulesSettings;
            CreatePricingRuleSettings = existing.CreatePricingRuleSettings;
            UpdatePricingRuleSettings = existing.UpdatePricingRuleSettings;
            BatchActivatePricingRulesSettings = existing.BatchActivatePricingRulesSettings;
            BatchDeactivatePricingRulesSettings = existing.BatchDeactivatePricingRulesSettings;
            BatchEnableTargetCpmPricingRulesSettings = existing.BatchEnableTargetCpmPricingRulesSettings;
            OnCopy(existing);
        }

        partial void OnCopy(PricingRuleServiceSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>PricingRuleServiceClient.GetPricingRule</c> and <c>PricingRuleServiceClient.GetPricingRuleAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetPricingRuleSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>PricingRuleServiceClient.ListPricingRules</c> and <c>PricingRuleServiceClient.ListPricingRulesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListPricingRulesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>PricingRuleServiceClient.CreatePricingRule</c> and <c>PricingRuleServiceClient.CreatePricingRuleAsync</c>
        /// .
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings CreatePricingRuleSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>PricingRuleServiceClient.UpdatePricingRule</c> and <c>PricingRuleServiceClient.UpdatePricingRuleAsync</c>
        /// .
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings UpdatePricingRuleSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>PricingRuleServiceClient.BatchActivatePricingRules</c> and
        /// <c>PricingRuleServiceClient.BatchActivatePricingRulesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchActivatePricingRulesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>PricingRuleServiceClient.BatchDeactivatePricingRules</c> and
        /// <c>PricingRuleServiceClient.BatchDeactivatePricingRulesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchDeactivatePricingRulesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>PricingRuleServiceClient.BatchEnableTargetCpmPricingRules</c> and
        /// <c>PricingRuleServiceClient.BatchEnableTargetCpmPricingRulesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchEnableTargetCpmPricingRulesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="PricingRuleServiceSettings"/> object.</returns>
        public PricingRuleServiceSettings Clone() => new PricingRuleServiceSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="PricingRuleServiceClient"/> to provide simple configuration of credentials,
    /// endpoint etc.
    /// </summary>
    public sealed partial class PricingRuleServiceClientBuilder : gaxgrpc::ClientBuilderBase<PricingRuleServiceClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public PricingRuleServiceSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public PricingRuleServiceClientBuilder() : base(PricingRuleServiceClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref PricingRuleServiceClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<PricingRuleServiceClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override PricingRuleServiceClient Build()
        {
            PricingRuleServiceClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<PricingRuleServiceClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<PricingRuleServiceClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private PricingRuleServiceClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return PricingRuleServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<PricingRuleServiceClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return PricingRuleServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => PricingRuleServiceClient.ChannelPool;
    }

    /// <summary>PricingRuleService client wrapper, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `PricingRule` objects.
    /// </remarks>
    public abstract partial class PricingRuleServiceClient
    {
        /// <summary>
        /// The default endpoint for the PricingRuleService service, which is a host of "admanager.googleapis.com" and a
        /// port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "admanager.googleapis.com:443";

        /// <summary>The default PricingRuleService scopes.</summary>
        /// <remarks>
        /// The default PricingRuleService scopes are:
        /// <list type="bullet">
        /// <item><description>https://www.googleapis.com/auth/admanager</description></item>
        /// <item><description>https://www.googleapis.com/auth/admanager.readonly</description></item>
        /// </list>
        /// </remarks>
        public static scg::IReadOnlyList<string> DefaultScopes { get; } = new sco::ReadOnlyCollection<string>(new string[]
        {
            "https://www.googleapis.com/auth/admanager",
            "https://www.googleapis.com/auth/admanager.readonly",
        });

        /// <summary>The service metadata associated with this client type.</summary>
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(PricingRuleService.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="PricingRuleServiceClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="PricingRuleServiceClientBuilder"/>
        /// .
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="PricingRuleServiceClient"/>.</returns>
        public static stt::Task<PricingRuleServiceClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new PricingRuleServiceClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="PricingRuleServiceClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="PricingRuleServiceClientBuilder"/>
        /// .
        /// </summary>
        /// <returns>The created <see cref="PricingRuleServiceClient"/>.</returns>
        public static PricingRuleServiceClient Create() => new PricingRuleServiceClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="PricingRuleServiceClient"/> which uses the specified call invoker for remote
        /// operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="PricingRuleServiceSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="PricingRuleServiceClient"/>.</returns>
        internal static PricingRuleServiceClient Create(grpccore::CallInvoker callInvoker, PricingRuleServiceSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            PricingRuleService.PricingRuleServiceClient grpcClient = new PricingRuleService.PricingRuleServiceClient(callInvoker);
            return new PricingRuleServiceClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC PricingRuleService client</summary>
        public virtual PricingRuleService.PricingRuleServiceClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual PricingRule GetPricingRule(GetPricingRuleRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> GetPricingRuleAsync(GetPricingRuleRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> GetPricingRuleAsync(GetPricingRuleRequest request, st::CancellationToken cancellationToken) =>
            GetPricingRuleAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the PricingRule.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual PricingRule GetPricingRule(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetPricingRule(new GetPricingRuleRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the PricingRule.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> GetPricingRuleAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetPricingRuleAsync(new GetPricingRuleRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the PricingRule.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> GetPricingRuleAsync(string name, st::CancellationToken cancellationToken) =>
            GetPricingRuleAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the PricingRule.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual PricingRule GetPricingRule(PricingRuleName name, gaxgrpc::CallSettings callSettings = null) =>
            GetPricingRule(new GetPricingRuleRequest
            {
                PricingRuleName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the PricingRule.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> GetPricingRuleAsync(PricingRuleName name, gaxgrpc::CallSettings callSettings = null) =>
            GetPricingRuleAsync(new GetPricingRuleRequest
            {
                PricingRuleName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the PricingRule.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> GetPricingRuleAsync(PricingRuleName name, st::CancellationToken cancellationToken) =>
            GetPricingRuleAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// API to retrieve a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="PricingRule"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListPricingRulesResponse, PricingRule> ListPricingRules(ListPricingRulesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// API to retrieve a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="PricingRule"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListPricingRulesResponse, PricingRule> ListPricingRulesAsync(ListPricingRulesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// API to retrieve a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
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
        /// <returns>A pageable sequence of <see cref="PricingRule"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListPricingRulesResponse, PricingRule> ListPricingRules(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListPricingRulesRequest request = new ListPricingRulesRequest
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
            return ListPricingRules(request, callSettings);
        }

        /// <summary>
        /// API to retrieve a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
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
        /// <returns>A pageable asynchronous sequence of <see cref="PricingRule"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListPricingRulesResponse, PricingRule> ListPricingRulesAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListPricingRulesRequest request = new ListPricingRulesRequest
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
            return ListPricingRulesAsync(request, callSettings);
        }

        /// <summary>
        /// API to retrieve a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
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
        /// <returns>A pageable sequence of <see cref="PricingRule"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListPricingRulesResponse, PricingRule> ListPricingRules(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListPricingRulesRequest request = new ListPricingRulesRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListPricingRules(request, callSettings);
        }

        /// <summary>
        /// API to retrieve a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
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
        /// <returns>A pageable asynchronous sequence of <see cref="PricingRule"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListPricingRulesResponse, PricingRule> ListPricingRulesAsync(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListPricingRulesRequest request = new ListPricingRulesRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListPricingRulesAsync(request, callSettings);
        }

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual PricingRule CreatePricingRule(CreatePricingRuleRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> CreatePricingRuleAsync(CreatePricingRuleRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> CreatePricingRuleAsync(CreatePricingRuleRequest request, st::CancellationToken cancellationToken) =>
            CreatePricingRuleAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `PricingRule` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="pricingRule">
        /// Required. The `PricingRule` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual PricingRule CreatePricingRule(string parent, PricingRule pricingRule, gaxgrpc::CallSettings callSettings = null) =>
            CreatePricingRule(new CreatePricingRuleRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                PricingRule = gax::GaxPreconditions.CheckNotNull(pricingRule, nameof(pricingRule)),
            }, callSettings);

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `PricingRule` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="pricingRule">
        /// Required. The `PricingRule` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> CreatePricingRuleAsync(string parent, PricingRule pricingRule, gaxgrpc::CallSettings callSettings = null) =>
            CreatePricingRuleAsync(new CreatePricingRuleRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                PricingRule = gax::GaxPreconditions.CheckNotNull(pricingRule, nameof(pricingRule)),
            }, callSettings);

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `PricingRule` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="pricingRule">
        /// Required. The `PricingRule` to create.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> CreatePricingRuleAsync(string parent, PricingRule pricingRule, st::CancellationToken cancellationToken) =>
            CreatePricingRuleAsync(parent, pricingRule, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `PricingRule` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="pricingRule">
        /// Required. The `PricingRule` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual PricingRule CreatePricingRule(NetworkName parent, PricingRule pricingRule, gaxgrpc::CallSettings callSettings = null) =>
            CreatePricingRule(new CreatePricingRuleRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                PricingRule = gax::GaxPreconditions.CheckNotNull(pricingRule, nameof(pricingRule)),
            }, callSettings);

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `PricingRule` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="pricingRule">
        /// Required. The `PricingRule` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> CreatePricingRuleAsync(NetworkName parent, PricingRule pricingRule, gaxgrpc::CallSettings callSettings = null) =>
            CreatePricingRuleAsync(new CreatePricingRuleRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                PricingRule = gax::GaxPreconditions.CheckNotNull(pricingRule, nameof(pricingRule)),
            }, callSettings);

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `PricingRule` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="pricingRule">
        /// Required. The `PricingRule` to create.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> CreatePricingRuleAsync(NetworkName parent, PricingRule pricingRule, st::CancellationToken cancellationToken) =>
            CreatePricingRuleAsync(parent, pricingRule, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// API to update a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual PricingRule UpdatePricingRule(UpdatePricingRuleRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// API to update a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> UpdatePricingRuleAsync(UpdatePricingRuleRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// API to update a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> UpdatePricingRuleAsync(UpdatePricingRuleRequest request, st::CancellationToken cancellationToken) =>
            UpdatePricingRuleAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// API to update a `PricingRule` object.
        /// </summary>
        /// <param name="pricingRule">
        /// Required. The `PricingRule` to update.
        /// 
        /// The `PricingRule`'s `name` is used to identify the `PricingRule` to update.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The list of fields to update.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual PricingRule UpdatePricingRule(PricingRule pricingRule, wkt::FieldMask updateMask, gaxgrpc::CallSettings callSettings = null) =>
            UpdatePricingRule(new UpdatePricingRuleRequest
            {
                PricingRule = gax::GaxPreconditions.CheckNotNull(pricingRule, nameof(pricingRule)),
                UpdateMask = updateMask,
            }, callSettings);

        /// <summary>
        /// API to update a `PricingRule` object.
        /// </summary>
        /// <param name="pricingRule">
        /// Required. The `PricingRule` to update.
        /// 
        /// The `PricingRule`'s `name` is used to identify the `PricingRule` to update.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The list of fields to update.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> UpdatePricingRuleAsync(PricingRule pricingRule, wkt::FieldMask updateMask, gaxgrpc::CallSettings callSettings = null) =>
            UpdatePricingRuleAsync(new UpdatePricingRuleRequest
            {
                PricingRule = gax::GaxPreconditions.CheckNotNull(pricingRule, nameof(pricingRule)),
                UpdateMask = updateMask,
            }, callSettings);

        /// <summary>
        /// API to update a `PricingRule` object.
        /// </summary>
        /// <param name="pricingRule">
        /// Required. The `PricingRule` to update.
        /// 
        /// The `PricingRule`'s `name` is used to identify the `PricingRule` to update.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The list of fields to update.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<PricingRule> UpdatePricingRuleAsync(PricingRule pricingRule, wkt::FieldMask updateMask, st::CancellationToken cancellationToken) =>
            UpdatePricingRuleAsync(pricingRule, updateMask, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchActivatePricingRulesResponse BatchActivatePricingRules(BatchActivatePricingRulesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchActivatePricingRulesResponse> BatchActivatePricingRulesAsync(BatchActivatePricingRulesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchActivatePricingRulesResponse> BatchActivatePricingRulesAsync(BatchActivatePricingRulesRequest request, st::CancellationToken cancellationToken) =>
            BatchActivatePricingRulesAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to activate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchActivatePricingRulesResponse BatchActivatePricingRules(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchActivatePricingRules(new BatchActivatePricingRulesRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to activate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchActivatePricingRulesResponse> BatchActivatePricingRulesAsync(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchActivatePricingRulesAsync(new BatchActivatePricingRulesRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to activate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchActivatePricingRulesResponse> BatchActivatePricingRulesAsync(string parent, scg::IEnumerable<string> names, st::CancellationToken cancellationToken) =>
            BatchActivatePricingRulesAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to activate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchActivatePricingRulesResponse BatchActivatePricingRules(NetworkName parent, scg::IEnumerable<PricingRuleName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchActivatePricingRules(new BatchActivatePricingRulesRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                PricingRuleNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to activate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchActivatePricingRulesResponse> BatchActivatePricingRulesAsync(NetworkName parent, scg::IEnumerable<PricingRuleName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchActivatePricingRulesAsync(new BatchActivatePricingRulesRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                PricingRuleNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to activate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchActivatePricingRulesResponse> BatchActivatePricingRulesAsync(NetworkName parent, scg::IEnumerable<PricingRuleName> names, st::CancellationToken cancellationToken) =>
            BatchActivatePricingRulesAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchDeactivatePricingRulesResponse BatchDeactivatePricingRules(BatchDeactivatePricingRulesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchDeactivatePricingRulesResponse> BatchDeactivatePricingRulesAsync(BatchDeactivatePricingRulesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchDeactivatePricingRulesResponse> BatchDeactivatePricingRulesAsync(BatchDeactivatePricingRulesRequest request, st::CancellationToken cancellationToken) =>
            BatchDeactivatePricingRulesAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to deactivate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchDeactivatePricingRulesResponse BatchDeactivatePricingRules(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchDeactivatePricingRules(new BatchDeactivatePricingRulesRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to deactivate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchDeactivatePricingRulesResponse> BatchDeactivatePricingRulesAsync(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchDeactivatePricingRulesAsync(new BatchDeactivatePricingRulesRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to deactivate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchDeactivatePricingRulesResponse> BatchDeactivatePricingRulesAsync(string parent, scg::IEnumerable<string> names, st::CancellationToken cancellationToken) =>
            BatchDeactivatePricingRulesAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to deactivate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchDeactivatePricingRulesResponse BatchDeactivatePricingRules(NetworkName parent, scg::IEnumerable<PricingRuleName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchDeactivatePricingRules(new BatchDeactivatePricingRulesRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                PricingRuleNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to deactivate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchDeactivatePricingRulesResponse> BatchDeactivatePricingRulesAsync(NetworkName parent, scg::IEnumerable<PricingRuleName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchDeactivatePricingRulesAsync(new BatchDeactivatePricingRulesRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                PricingRuleNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to deactivate.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchDeactivatePricingRulesResponse> BatchDeactivatePricingRulesAsync(NetworkName parent, scg::IEnumerable<PricingRuleName> names, st::CancellationToken cancellationToken) =>
            BatchDeactivatePricingRulesAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchEnableTargetCpmPricingRulesResponse BatchEnableTargetCpmPricingRules(BatchEnableTargetCpmPricingRulesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchEnableTargetCpmPricingRulesResponse> BatchEnableTargetCpmPricingRulesAsync(BatchEnableTargetCpmPricingRulesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchEnableTargetCpmPricingRulesResponse> BatchEnableTargetCpmPricingRulesAsync(BatchEnableTargetCpmPricingRulesRequest request, st::CancellationToken cancellationToken) =>
            BatchEnableTargetCpmPricingRulesAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to enable target CPM for.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchEnableTargetCpmPricingRulesResponse BatchEnableTargetCpmPricingRules(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchEnableTargetCpmPricingRules(new BatchEnableTargetCpmPricingRulesRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to enable target CPM for.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchEnableTargetCpmPricingRulesResponse> BatchEnableTargetCpmPricingRulesAsync(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchEnableTargetCpmPricingRulesAsync(new BatchEnableTargetCpmPricingRulesRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to enable target CPM for.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchEnableTargetCpmPricingRulesResponse> BatchEnableTargetCpmPricingRulesAsync(string parent, scg::IEnumerable<string> names, st::CancellationToken cancellationToken) =>
            BatchEnableTargetCpmPricingRulesAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to enable target CPM for.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchEnableTargetCpmPricingRulesResponse BatchEnableTargetCpmPricingRules(NetworkName parent, scg::IEnumerable<PricingRuleName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchEnableTargetCpmPricingRules(new BatchEnableTargetCpmPricingRulesRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                PricingRuleNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to enable target CPM for.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchEnableTargetCpmPricingRulesResponse> BatchEnableTargetCpmPricingRulesAsync(NetworkName parent, scg::IEnumerable<PricingRuleName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchEnableTargetCpmPricingRulesAsync(new BatchEnableTargetCpmPricingRulesRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                PricingRuleNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of PricingRules.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The resource names of the PricingRules to enable target CPM for.
        /// Format: `networks/{network_code}/pricingRules/{pricing_rule}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchEnableTargetCpmPricingRulesResponse> BatchEnableTargetCpmPricingRulesAsync(NetworkName parent, scg::IEnumerable<PricingRuleName> names, st::CancellationToken cancellationToken) =>
            BatchEnableTargetCpmPricingRulesAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));
    }

    /// <summary>PricingRuleService client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `PricingRule` objects.
    /// </remarks>
    public sealed partial class PricingRuleServiceClientImpl : PricingRuleServiceClient
    {
        private readonly gaxgrpc::ApiCall<GetPricingRuleRequest, PricingRule> _callGetPricingRule;

        private readonly gaxgrpc::ApiCall<ListPricingRulesRequest, ListPricingRulesResponse> _callListPricingRules;

        private readonly gaxgrpc::ApiCall<CreatePricingRuleRequest, PricingRule> _callCreatePricingRule;

        private readonly gaxgrpc::ApiCall<UpdatePricingRuleRequest, PricingRule> _callUpdatePricingRule;

        private readonly gaxgrpc::ApiCall<BatchActivatePricingRulesRequest, BatchActivatePricingRulesResponse> _callBatchActivatePricingRules;

        private readonly gaxgrpc::ApiCall<BatchDeactivatePricingRulesRequest, BatchDeactivatePricingRulesResponse> _callBatchDeactivatePricingRules;

        private readonly gaxgrpc::ApiCall<BatchEnableTargetCpmPricingRulesRequest, BatchEnableTargetCpmPricingRulesResponse> _callBatchEnableTargetCpmPricingRules;

        /// <summary>
        /// Constructs a client wrapper for the PricingRuleService service, with the specified gRPC client and settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">The base <see cref="PricingRuleServiceSettings"/> used within this client.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public PricingRuleServiceClientImpl(PricingRuleService.PricingRuleServiceClient grpcClient, PricingRuleServiceSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            PricingRuleServiceSettings effectiveSettings = settings ?? PricingRuleServiceSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            _callGetPricingRule = clientHelper.BuildApiCall<GetPricingRuleRequest, PricingRule>("GetPricingRule", grpcClient.GetPricingRuleAsync, grpcClient.GetPricingRule, effectiveSettings.GetPricingRuleSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetPricingRule);
            Modify_GetPricingRuleApiCall(ref _callGetPricingRule);
            _callListPricingRules = clientHelper.BuildApiCall<ListPricingRulesRequest, ListPricingRulesResponse>("ListPricingRules", grpcClient.ListPricingRulesAsync, grpcClient.ListPricingRules, effectiveSettings.ListPricingRulesSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListPricingRules);
            Modify_ListPricingRulesApiCall(ref _callListPricingRules);
            _callCreatePricingRule = clientHelper.BuildApiCall<CreatePricingRuleRequest, PricingRule>("CreatePricingRule", grpcClient.CreatePricingRuleAsync, grpcClient.CreatePricingRule, effectiveSettings.CreatePricingRuleSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callCreatePricingRule);
            Modify_CreatePricingRuleApiCall(ref _callCreatePricingRule);
            _callUpdatePricingRule = clientHelper.BuildApiCall<UpdatePricingRuleRequest, PricingRule>("UpdatePricingRule", grpcClient.UpdatePricingRuleAsync, grpcClient.UpdatePricingRule, effectiveSettings.UpdatePricingRuleSettings).WithGoogleRequestParam("pricing_rule.name", request => request.PricingRule?.Name);
            Modify_ApiCall(ref _callUpdatePricingRule);
            Modify_UpdatePricingRuleApiCall(ref _callUpdatePricingRule);
            _callBatchActivatePricingRules = clientHelper.BuildApiCall<BatchActivatePricingRulesRequest, BatchActivatePricingRulesResponse>("BatchActivatePricingRules", grpcClient.BatchActivatePricingRulesAsync, grpcClient.BatchActivatePricingRules, effectiveSettings.BatchActivatePricingRulesSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchActivatePricingRules);
            Modify_BatchActivatePricingRulesApiCall(ref _callBatchActivatePricingRules);
            _callBatchDeactivatePricingRules = clientHelper.BuildApiCall<BatchDeactivatePricingRulesRequest, BatchDeactivatePricingRulesResponse>("BatchDeactivatePricingRules", grpcClient.BatchDeactivatePricingRulesAsync, grpcClient.BatchDeactivatePricingRules, effectiveSettings.BatchDeactivatePricingRulesSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchDeactivatePricingRules);
            Modify_BatchDeactivatePricingRulesApiCall(ref _callBatchDeactivatePricingRules);
            _callBatchEnableTargetCpmPricingRules = clientHelper.BuildApiCall<BatchEnableTargetCpmPricingRulesRequest, BatchEnableTargetCpmPricingRulesResponse>("BatchEnableTargetCpmPricingRules", grpcClient.BatchEnableTargetCpmPricingRulesAsync, grpcClient.BatchEnableTargetCpmPricingRules, effectiveSettings.BatchEnableTargetCpmPricingRulesSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchEnableTargetCpmPricingRules);
            Modify_BatchEnableTargetCpmPricingRulesApiCall(ref _callBatchEnableTargetCpmPricingRules);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_GetPricingRuleApiCall(ref gaxgrpc::ApiCall<GetPricingRuleRequest, PricingRule> call);

        partial void Modify_ListPricingRulesApiCall(ref gaxgrpc::ApiCall<ListPricingRulesRequest, ListPricingRulesResponse> call);

        partial void Modify_CreatePricingRuleApiCall(ref gaxgrpc::ApiCall<CreatePricingRuleRequest, PricingRule> call);

        partial void Modify_UpdatePricingRuleApiCall(ref gaxgrpc::ApiCall<UpdatePricingRuleRequest, PricingRule> call);

        partial void Modify_BatchActivatePricingRulesApiCall(ref gaxgrpc::ApiCall<BatchActivatePricingRulesRequest, BatchActivatePricingRulesResponse> call);

        partial void Modify_BatchDeactivatePricingRulesApiCall(ref gaxgrpc::ApiCall<BatchDeactivatePricingRulesRequest, BatchDeactivatePricingRulesResponse> call);

        partial void Modify_BatchEnableTargetCpmPricingRulesApiCall(ref gaxgrpc::ApiCall<BatchEnableTargetCpmPricingRulesRequest, BatchEnableTargetCpmPricingRulesResponse> call);

        partial void OnConstruction(PricingRuleService.PricingRuleServiceClient grpcClient, PricingRuleServiceSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC PricingRuleService client</summary>
        public override PricingRuleService.PricingRuleServiceClient GrpcClient { get; }

        partial void Modify_GetPricingRuleRequest(ref GetPricingRuleRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListPricingRulesRequest(ref ListPricingRulesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_CreatePricingRuleRequest(ref CreatePricingRuleRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_UpdatePricingRuleRequest(ref UpdatePricingRuleRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchActivatePricingRulesRequest(ref BatchActivatePricingRulesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchDeactivatePricingRulesRequest(ref BatchDeactivatePricingRulesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchEnableTargetCpmPricingRulesRequest(ref BatchEnableTargetCpmPricingRulesRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override PricingRule GetPricingRule(GetPricingRuleRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetPricingRuleRequest(ref request, ref callSettings);
            return _callGetPricingRule.Sync(request, callSettings);
        }

        /// <summary>
        /// API to retrieve a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<PricingRule> GetPricingRuleAsync(GetPricingRuleRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetPricingRuleRequest(ref request, ref callSettings);
            return _callGetPricingRule.Async(request, callSettings);
        }

        /// <summary>
        /// API to retrieve a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="PricingRule"/> resources.</returns>
        public override gax::PagedEnumerable<ListPricingRulesResponse, PricingRule> ListPricingRules(ListPricingRulesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListPricingRulesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListPricingRulesRequest, ListPricingRulesResponse, PricingRule>(_callListPricingRules, request, callSettings);
        }

        /// <summary>
        /// API to retrieve a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="PricingRule"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListPricingRulesResponse, PricingRule> ListPricingRulesAsync(ListPricingRulesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListPricingRulesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListPricingRulesRequest, ListPricingRulesResponse, PricingRule>(_callListPricingRules, request, callSettings);
        }

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override PricingRule CreatePricingRule(CreatePricingRuleRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreatePricingRuleRequest(ref request, ref callSettings);
            return _callCreatePricingRule.Sync(request, callSettings);
        }

        /// <summary>
        /// API to create a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<PricingRule> CreatePricingRuleAsync(CreatePricingRuleRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreatePricingRuleRequest(ref request, ref callSettings);
            return _callCreatePricingRule.Async(request, callSettings);
        }

        /// <summary>
        /// API to update a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override PricingRule UpdatePricingRule(UpdatePricingRuleRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_UpdatePricingRuleRequest(ref request, ref callSettings);
            return _callUpdatePricingRule.Sync(request, callSettings);
        }

        /// <summary>
        /// API to update a `PricingRule` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<PricingRule> UpdatePricingRuleAsync(UpdatePricingRuleRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_UpdatePricingRuleRequest(ref request, ref callSettings);
            return _callUpdatePricingRule.Async(request, callSettings);
        }

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchActivatePricingRulesResponse BatchActivatePricingRules(BatchActivatePricingRulesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchActivatePricingRulesRequest(ref request, ref callSettings);
            return _callBatchActivatePricingRules.Sync(request, callSettings);
        }

        /// <summary>
        /// Activates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchActivatePricingRulesResponse> BatchActivatePricingRulesAsync(BatchActivatePricingRulesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchActivatePricingRulesRequest(ref request, ref callSettings);
            return _callBatchActivatePricingRules.Async(request, callSettings);
        }

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchDeactivatePricingRulesResponse BatchDeactivatePricingRules(BatchDeactivatePricingRulesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchDeactivatePricingRulesRequest(ref request, ref callSettings);
            return _callBatchDeactivatePricingRules.Sync(request, callSettings);
        }

        /// <summary>
        /// Deactivates a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchDeactivatePricingRulesResponse> BatchDeactivatePricingRulesAsync(BatchDeactivatePricingRulesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchDeactivatePricingRulesRequest(ref request, ref callSettings);
            return _callBatchDeactivatePricingRules.Async(request, callSettings);
        }

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchEnableTargetCpmPricingRulesResponse BatchEnableTargetCpmPricingRules(BatchEnableTargetCpmPricingRulesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchEnableTargetCpmPricingRulesRequest(ref request, ref callSettings);
            return _callBatchEnableTargetCpmPricingRules.Sync(request, callSettings);
        }

        /// <summary>
        /// Enables target CPM for a list of `PricingRule` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchEnableTargetCpmPricingRulesResponse> BatchEnableTargetCpmPricingRulesAsync(BatchEnableTargetCpmPricingRulesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchEnableTargetCpmPricingRulesRequest(ref request, ref callSettings);
            return _callBatchEnableTargetCpmPricingRules.Async(request, callSettings);
        }
    }

    public partial class ListPricingRulesRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListPricingRulesResponse : gaxgrpc::IPageResponse<PricingRule>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<PricingRule> GetEnumerator() => PricingRules.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
