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
    /// <summary>Settings for <see cref="ProposalLineItemServiceClient"/> instances.</summary>
    public sealed partial class ProposalLineItemServiceSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="ProposalLineItemServiceSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="ProposalLineItemServiceSettings"/>.</returns>
        public static ProposalLineItemServiceSettings GetDefault() => new ProposalLineItemServiceSettings();

        /// <summary>
        /// Constructs a new <see cref="ProposalLineItemServiceSettings"/> object with default settings.
        /// </summary>
        public ProposalLineItemServiceSettings()
        {
        }

        private ProposalLineItemServiceSettings(ProposalLineItemServiceSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            GetProposalLineItemSettings = existing.GetProposalLineItemSettings;
            ListProposalLineItemsSettings = existing.ListProposalLineItemsSettings;
            CreateProposalLineItemSettings = existing.CreateProposalLineItemSettings;
            BatchCreateProposalLineItemsSettings = existing.BatchCreateProposalLineItemsSettings;
            UpdateProposalLineItemSettings = existing.UpdateProposalLineItemSettings;
            BatchUpdateProposalLineItemsSettings = existing.BatchUpdateProposalLineItemsSettings;
            BatchArchiveProposalLineItemsSettings = existing.BatchArchiveProposalLineItemsSettings;
            BatchUnarchiveProposalLineItemsSettings = existing.BatchUnarchiveProposalLineItemsSettings;
            BatchReleaseProposalLineItemsSettings = existing.BatchReleaseProposalLineItemsSettings;
            BatchPauseProposalLineItemsSettings = existing.BatchPauseProposalLineItemsSettings;
            BatchResumeProposalLineItemsSettings = existing.BatchResumeProposalLineItemsSettings;
            BatchReserveProposalLineItemsSettings = existing.BatchReserveProposalLineItemsSettings;
            OnCopy(existing);
        }

        partial void OnCopy(ProposalLineItemServiceSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.GetProposalLineItem</c> and
        /// <c>ProposalLineItemServiceClient.GetProposalLineItemAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetProposalLineItemSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.ListProposalLineItems</c> and
        /// <c>ProposalLineItemServiceClient.ListProposalLineItemsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListProposalLineItemsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.CreateProposalLineItem</c> and
        /// <c>ProposalLineItemServiceClient.CreateProposalLineItemAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings CreateProposalLineItemSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.BatchCreateProposalLineItems</c> and
        /// <c>ProposalLineItemServiceClient.BatchCreateProposalLineItemsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchCreateProposalLineItemsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.UpdateProposalLineItem</c> and
        /// <c>ProposalLineItemServiceClient.UpdateProposalLineItemAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings UpdateProposalLineItemSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.BatchUpdateProposalLineItems</c> and
        /// <c>ProposalLineItemServiceClient.BatchUpdateProposalLineItemsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchUpdateProposalLineItemsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.BatchArchiveProposalLineItems</c> and
        /// <c>ProposalLineItemServiceClient.BatchArchiveProposalLineItemsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchArchiveProposalLineItemsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.BatchUnarchiveProposalLineItems</c> and
        /// <c>ProposalLineItemServiceClient.BatchUnarchiveProposalLineItemsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchUnarchiveProposalLineItemsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.BatchReleaseProposalLineItems</c> and
        /// <c>ProposalLineItemServiceClient.BatchReleaseProposalLineItemsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchReleaseProposalLineItemsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.BatchPauseProposalLineItems</c> and
        /// <c>ProposalLineItemServiceClient.BatchPauseProposalLineItemsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchPauseProposalLineItemsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.BatchResumeProposalLineItems</c> and
        /// <c>ProposalLineItemServiceClient.BatchResumeProposalLineItemsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchResumeProposalLineItemsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ProposalLineItemServiceClient.BatchReserveProposalLineItems</c> and
        /// <c>ProposalLineItemServiceClient.BatchReserveProposalLineItemsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchReserveProposalLineItemsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="ProposalLineItemServiceSettings"/> object.</returns>
        public ProposalLineItemServiceSettings Clone() => new ProposalLineItemServiceSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="ProposalLineItemServiceClient"/> to provide simple configuration of credentials,
    /// endpoint etc.
    /// </summary>
    public sealed partial class ProposalLineItemServiceClientBuilder : gaxgrpc::ClientBuilderBase<ProposalLineItemServiceClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public ProposalLineItemServiceSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public ProposalLineItemServiceClientBuilder() : base(ProposalLineItemServiceClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref ProposalLineItemServiceClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<ProposalLineItemServiceClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override ProposalLineItemServiceClient Build()
        {
            ProposalLineItemServiceClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<ProposalLineItemServiceClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<ProposalLineItemServiceClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private ProposalLineItemServiceClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return ProposalLineItemServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<ProposalLineItemServiceClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return ProposalLineItemServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => ProposalLineItemServiceClient.ChannelPool;
    }

    /// <summary>ProposalLineItemService client wrapper, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `ProposalLineItem` objects.
    /// </remarks>
    public abstract partial class ProposalLineItemServiceClient
    {
        /// <summary>
        /// The default endpoint for the ProposalLineItemService service, which is a host of "admanager.googleapis.com"
        /// and a port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "admanager.googleapis.com:443";

        /// <summary>The default ProposalLineItemService scopes.</summary>
        /// <remarks>
        /// The default ProposalLineItemService scopes are:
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
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(ProposalLineItemService.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="ProposalLineItemServiceClient"/> using the default credentials, endpoint
        /// and settings. To specify custom credentials or other settings, use
        /// <see cref="ProposalLineItemServiceClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="ProposalLineItemServiceClient"/>.</returns>
        public static stt::Task<ProposalLineItemServiceClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new ProposalLineItemServiceClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="ProposalLineItemServiceClient"/> using the default credentials, endpoint
        /// and settings. To specify custom credentials or other settings, use
        /// <see cref="ProposalLineItemServiceClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="ProposalLineItemServiceClient"/>.</returns>
        public static ProposalLineItemServiceClient Create() => new ProposalLineItemServiceClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="ProposalLineItemServiceClient"/> which uses the specified call invoker for remote
        /// operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="ProposalLineItemServiceSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="ProposalLineItemServiceClient"/>.</returns>
        internal static ProposalLineItemServiceClient Create(grpccore::CallInvoker callInvoker, ProposalLineItemServiceSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            ProposalLineItemService.ProposalLineItemServiceClient grpcClient = new ProposalLineItemService.ProposalLineItemServiceClient(callInvoker);
            return new ProposalLineItemServiceClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC ProposalLineItemService client</summary>
        public virtual ProposalLineItemService.ProposalLineItemServiceClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ProposalLineItem GetProposalLineItem(GetProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> GetProposalLineItemAsync(GetProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> GetProposalLineItemAsync(GetProposalLineItemRequest request, st::CancellationToken cancellationToken) =>
            GetProposalLineItemAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ProposalLineItem.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ProposalLineItem GetProposalLineItem(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetProposalLineItem(new GetProposalLineItemRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ProposalLineItem.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> GetProposalLineItemAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetProposalLineItemAsync(new GetProposalLineItemRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ProposalLineItem.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> GetProposalLineItemAsync(string name, st::CancellationToken cancellationToken) =>
            GetProposalLineItemAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ProposalLineItem.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ProposalLineItem GetProposalLineItem(ProposalLineItemName name, gaxgrpc::CallSettings callSettings = null) =>
            GetProposalLineItem(new GetProposalLineItemRequest
            {
                ProposalLineItemName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ProposalLineItem.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> GetProposalLineItemAsync(ProposalLineItemName name, gaxgrpc::CallSettings callSettings = null) =>
            GetProposalLineItemAsync(new GetProposalLineItemRequest
            {
                ProposalLineItemName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ProposalLineItem.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> GetProposalLineItemAsync(ProposalLineItemName name, st::CancellationToken cancellationToken) =>
            GetProposalLineItemAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ProposalLineItem"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListProposalLineItemsResponse, ProposalLineItem> ListProposalLineItems(ListProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ProposalLineItem"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListProposalLineItemsResponse, ProposalLineItem> ListProposalLineItemsAsync(ListProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ProposalLineItems.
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
        /// <returns>A pageable sequence of <see cref="ProposalLineItem"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListProposalLineItemsResponse, ProposalLineItem> ListProposalLineItems(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListProposalLineItemsRequest request = new ListProposalLineItemsRequest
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
            return ListProposalLineItems(request, callSettings);
        }

        /// <summary>
        /// Lists `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ProposalLineItems.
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
        /// <returns>A pageable asynchronous sequence of <see cref="ProposalLineItem"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListProposalLineItemsResponse, ProposalLineItem> ListProposalLineItemsAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListProposalLineItemsRequest request = new ListProposalLineItemsRequest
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
            return ListProposalLineItemsAsync(request, callSettings);
        }

        /// <summary>
        /// Lists `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ProposalLineItems.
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
        /// <returns>A pageable sequence of <see cref="ProposalLineItem"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListProposalLineItemsResponse, ProposalLineItem> ListProposalLineItems(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListProposalLineItemsRequest request = new ListProposalLineItemsRequest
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
            return ListProposalLineItems(request, callSettings);
        }

        /// <summary>
        /// Lists `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ProposalLineItems.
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
        /// <returns>A pageable asynchronous sequence of <see cref="ProposalLineItem"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListProposalLineItemsResponse, ProposalLineItem> ListProposalLineItemsAsync(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListProposalLineItemsRequest request = new ListProposalLineItemsRequest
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
            return ListProposalLineItemsAsync(request, callSettings);
        }

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ProposalLineItem CreateProposalLineItem(CreateProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> CreateProposalLineItemAsync(CreateProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> CreateProposalLineItemAsync(CreateProposalLineItemRequest request, st::CancellationToken cancellationToken) =>
            CreateProposalLineItemAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `ProposalLineItem` will be
        /// created. Format: `networks/{network_code}`
        /// </param>
        /// <param name="proposalLineItem">
        /// Required. The `ProposalLineItem` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ProposalLineItem CreateProposalLineItem(string parent, ProposalLineItem proposalLineItem, gaxgrpc::CallSettings callSettings = null) =>
            CreateProposalLineItem(new CreateProposalLineItemRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                ProposalLineItem = gax::GaxPreconditions.CheckNotNull(proposalLineItem, nameof(proposalLineItem)),
            }, callSettings);

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `ProposalLineItem` will be
        /// created. Format: `networks/{network_code}`
        /// </param>
        /// <param name="proposalLineItem">
        /// Required. The `ProposalLineItem` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> CreateProposalLineItemAsync(string parent, ProposalLineItem proposalLineItem, gaxgrpc::CallSettings callSettings = null) =>
            CreateProposalLineItemAsync(new CreateProposalLineItemRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                ProposalLineItem = gax::GaxPreconditions.CheckNotNull(proposalLineItem, nameof(proposalLineItem)),
            }, callSettings);

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `ProposalLineItem` will be
        /// created. Format: `networks/{network_code}`
        /// </param>
        /// <param name="proposalLineItem">
        /// Required. The `ProposalLineItem` to create.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> CreateProposalLineItemAsync(string parent, ProposalLineItem proposalLineItem, st::CancellationToken cancellationToken) =>
            CreateProposalLineItemAsync(parent, proposalLineItem, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `ProposalLineItem` will be
        /// created. Format: `networks/{network_code}`
        /// </param>
        /// <param name="proposalLineItem">
        /// Required. The `ProposalLineItem` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ProposalLineItem CreateProposalLineItem(NetworkName parent, ProposalLineItem proposalLineItem, gaxgrpc::CallSettings callSettings = null) =>
            CreateProposalLineItem(new CreateProposalLineItemRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItem = gax::GaxPreconditions.CheckNotNull(proposalLineItem, nameof(proposalLineItem)),
            }, callSettings);

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `ProposalLineItem` will be
        /// created. Format: `networks/{network_code}`
        /// </param>
        /// <param name="proposalLineItem">
        /// Required. The `ProposalLineItem` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> CreateProposalLineItemAsync(NetworkName parent, ProposalLineItem proposalLineItem, gaxgrpc::CallSettings callSettings = null) =>
            CreateProposalLineItemAsync(new CreateProposalLineItemRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItem = gax::GaxPreconditions.CheckNotNull(proposalLineItem, nameof(proposalLineItem)),
            }, callSettings);

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `ProposalLineItem` will be
        /// created. Format: `networks/{network_code}`
        /// </param>
        /// <param name="proposalLineItem">
        /// Required. The `ProposalLineItem` to create.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> CreateProposalLineItemAsync(NetworkName parent, ProposalLineItem proposalLineItem, st::CancellationToken cancellationToken) =>
            CreateProposalLineItemAsync(parent, proposalLineItem, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchCreateProposalLineItemsResponse BatchCreateProposalLineItems(BatchCreateProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateProposalLineItemsResponse> BatchCreateProposalLineItemsAsync(BatchCreateProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateProposalLineItemsResponse> BatchCreateProposalLineItemsAsync(BatchCreateProposalLineItemsRequest request, st::CancellationToken cancellationToken) =>
            BatchCreateProposalLineItemsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchCreateProposalLineItemsResponse BatchCreateProposalLineItems(string parent, scg::IEnumerable<CreateProposalLineItemRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchCreateProposalLineItems(new BatchCreateProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateProposalLineItemsResponse> BatchCreateProposalLineItemsAsync(string parent, scg::IEnumerable<CreateProposalLineItemRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchCreateProposalLineItemsAsync(new BatchCreateProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateProposalLineItemsResponse> BatchCreateProposalLineItemsAsync(string parent, scg::IEnumerable<CreateProposalLineItemRequest> requests, st::CancellationToken cancellationToken) =>
            BatchCreateProposalLineItemsAsync(parent, requests, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchCreateProposalLineItemsResponse BatchCreateProposalLineItems(NetworkName parent, scg::IEnumerable<CreateProposalLineItemRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchCreateProposalLineItems(new BatchCreateProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateProposalLineItemsResponse> BatchCreateProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<CreateProposalLineItemRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchCreateProposalLineItemsAsync(new BatchCreateProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateProposalLineItemsResponse> BatchCreateProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<CreateProposalLineItemRequest> requests, st::CancellationToken cancellationToken) =>
            BatchCreateProposalLineItemsAsync(parent, requests, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Updates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ProposalLineItem UpdateProposalLineItem(UpdateProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Updates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> UpdateProposalLineItemAsync(UpdateProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Updates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> UpdateProposalLineItemAsync(UpdateProposalLineItemRequest request, st::CancellationToken cancellationToken) =>
            UpdateProposalLineItemAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Updates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="proposalLineItem">
        /// Required. The `ProposalLineItem` to update.
        /// 
        /// The `ProposalLineItem`'s `name` is used to identify the `ProposalLineItem`
        /// to update.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The list of fields to update.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ProposalLineItem UpdateProposalLineItem(ProposalLineItem proposalLineItem, wkt::FieldMask updateMask, gaxgrpc::CallSettings callSettings = null) =>
            UpdateProposalLineItem(new UpdateProposalLineItemRequest
            {
                ProposalLineItem = gax::GaxPreconditions.CheckNotNull(proposalLineItem, nameof(proposalLineItem)),
                UpdateMask = updateMask,
            }, callSettings);

        /// <summary>
        /// Updates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="proposalLineItem">
        /// Required. The `ProposalLineItem` to update.
        /// 
        /// The `ProposalLineItem`'s `name` is used to identify the `ProposalLineItem`
        /// to update.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The list of fields to update.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> UpdateProposalLineItemAsync(ProposalLineItem proposalLineItem, wkt::FieldMask updateMask, gaxgrpc::CallSettings callSettings = null) =>
            UpdateProposalLineItemAsync(new UpdateProposalLineItemRequest
            {
                ProposalLineItem = gax::GaxPreconditions.CheckNotNull(proposalLineItem, nameof(proposalLineItem)),
                UpdateMask = updateMask,
            }, callSettings);

        /// <summary>
        /// Updates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="proposalLineItem">
        /// Required. The `ProposalLineItem` to update.
        /// 
        /// The `ProposalLineItem`'s `name` is used to identify the `ProposalLineItem`
        /// to update.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The list of fields to update.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ProposalLineItem> UpdateProposalLineItemAsync(ProposalLineItem proposalLineItem, wkt::FieldMask updateMask, st::CancellationToken cancellationToken) =>
            UpdateProposalLineItemAsync(proposalLineItem, updateMask, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUpdateProposalLineItemsResponse BatchUpdateProposalLineItems(BatchUpdateProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateProposalLineItemsResponse> BatchUpdateProposalLineItemsAsync(BatchUpdateProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateProposalLineItemsResponse> BatchUpdateProposalLineItemsAsync(BatchUpdateProposalLineItemsRequest request, st::CancellationToken cancellationToken) =>
            BatchUpdateProposalLineItemsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// The parent field in the UpdateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUpdateProposalLineItemsResponse BatchUpdateProposalLineItems(string parent, scg::IEnumerable<UpdateProposalLineItemRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchUpdateProposalLineItems(new BatchUpdateProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// The parent field in the UpdateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateProposalLineItemsResponse> BatchUpdateProposalLineItemsAsync(string parent, scg::IEnumerable<UpdateProposalLineItemRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchUpdateProposalLineItemsAsync(new BatchUpdateProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// The parent field in the UpdateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateProposalLineItemsResponse> BatchUpdateProposalLineItemsAsync(string parent, scg::IEnumerable<UpdateProposalLineItemRequest> requests, st::CancellationToken cancellationToken) =>
            BatchUpdateProposalLineItemsAsync(parent, requests, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// The parent field in the UpdateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUpdateProposalLineItemsResponse BatchUpdateProposalLineItems(NetworkName parent, scg::IEnumerable<UpdateProposalLineItemRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchUpdateProposalLineItems(new BatchUpdateProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// The parent field in the UpdateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateProposalLineItemsResponse> BatchUpdateProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<UpdateProposalLineItemRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchUpdateProposalLineItemsAsync(new BatchUpdateProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// The parent field in the UpdateProposalLineItemRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `ProposalLineItem` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateProposalLineItemsResponse> BatchUpdateProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<UpdateProposalLineItemRequest> requests, st::CancellationToken cancellationToken) =>
            BatchUpdateProposalLineItemsAsync(parent, requests, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchArchiveProposalLineItemsResponse BatchArchiveProposalLineItems(BatchArchiveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveProposalLineItemsResponse> BatchArchiveProposalLineItemsAsync(BatchArchiveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveProposalLineItemsResponse> BatchArchiveProposalLineItemsAsync(BatchArchiveProposalLineItemsRequest request, st::CancellationToken cancellationToken) =>
            BatchArchiveProposalLineItemsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to archive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchArchiveProposalLineItemsResponse BatchArchiveProposalLineItems(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchArchiveProposalLineItems(new BatchArchiveProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to archive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveProposalLineItemsResponse> BatchArchiveProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchArchiveProposalLineItemsAsync(new BatchArchiveProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to archive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveProposalLineItemsResponse> BatchArchiveProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, st::CancellationToken cancellationToken) =>
            BatchArchiveProposalLineItemsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to archive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchArchiveProposalLineItemsResponse BatchArchiveProposalLineItems(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchArchiveProposalLineItems(new BatchArchiveProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to archive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveProposalLineItemsResponse> BatchArchiveProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchArchiveProposalLineItemsAsync(new BatchArchiveProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to archive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveProposalLineItemsResponse> BatchArchiveProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, st::CancellationToken cancellationToken) =>
            BatchArchiveProposalLineItemsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUnarchiveProposalLineItemsResponse BatchUnarchiveProposalLineItems(BatchUnarchiveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveProposalLineItemsResponse> BatchUnarchiveProposalLineItemsAsync(BatchUnarchiveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveProposalLineItemsResponse> BatchUnarchiveProposalLineItemsAsync(BatchUnarchiveProposalLineItemsRequest request, st::CancellationToken cancellationToken) =>
            BatchUnarchiveProposalLineItemsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to unarchive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUnarchiveProposalLineItemsResponse BatchUnarchiveProposalLineItems(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchUnarchiveProposalLineItems(new BatchUnarchiveProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to unarchive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveProposalLineItemsResponse> BatchUnarchiveProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchUnarchiveProposalLineItemsAsync(new BatchUnarchiveProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to unarchive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveProposalLineItemsResponse> BatchUnarchiveProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, st::CancellationToken cancellationToken) =>
            BatchUnarchiveProposalLineItemsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to unarchive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUnarchiveProposalLineItemsResponse BatchUnarchiveProposalLineItems(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchUnarchiveProposalLineItems(new BatchUnarchiveProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to unarchive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveProposalLineItemsResponse> BatchUnarchiveProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchUnarchiveProposalLineItemsAsync(new BatchUnarchiveProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to unarchive.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveProposalLineItemsResponse> BatchUnarchiveProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, st::CancellationToken cancellationToken) =>
            BatchUnarchiveProposalLineItemsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchReleaseProposalLineItemsResponse BatchReleaseProposalLineItems(BatchReleaseProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReleaseProposalLineItemsResponse> BatchReleaseProposalLineItemsAsync(BatchReleaseProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReleaseProposalLineItemsResponse> BatchReleaseProposalLineItemsAsync(BatchReleaseProposalLineItemsRequest request, st::CancellationToken cancellationToken) =>
            BatchReleaseProposalLineItemsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to release.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchReleaseProposalLineItemsResponse BatchReleaseProposalLineItems(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchReleaseProposalLineItems(new BatchReleaseProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to release.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReleaseProposalLineItemsResponse> BatchReleaseProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchReleaseProposalLineItemsAsync(new BatchReleaseProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to release.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReleaseProposalLineItemsResponse> BatchReleaseProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, st::CancellationToken cancellationToken) =>
            BatchReleaseProposalLineItemsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to release.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchReleaseProposalLineItemsResponse BatchReleaseProposalLineItems(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchReleaseProposalLineItems(new BatchReleaseProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to release.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReleaseProposalLineItemsResponse> BatchReleaseProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchReleaseProposalLineItemsAsync(new BatchReleaseProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to release.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReleaseProposalLineItemsResponse> BatchReleaseProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, st::CancellationToken cancellationToken) =>
            BatchReleaseProposalLineItemsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchPauseProposalLineItemsResponse BatchPauseProposalLineItems(BatchPauseProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchPauseProposalLineItemsResponse> BatchPauseProposalLineItemsAsync(BatchPauseProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchPauseProposalLineItemsResponse> BatchPauseProposalLineItemsAsync(BatchPauseProposalLineItemsRequest request, st::CancellationToken cancellationToken) =>
            BatchPauseProposalLineItemsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to pause.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="reason">
        /// Required. The reason the deal was paused, communicated to the buyer.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchPauseProposalLineItemsResponse BatchPauseProposalLineItems(string parent, scg::IEnumerable<string> names, string reason, gaxgrpc::CallSettings callSettings = null) =>
            BatchPauseProposalLineItems(new BatchPauseProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
                Reason = gax::GaxPreconditions.CheckNotNullOrEmpty(reason, nameof(reason)),
            }, callSettings);

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to pause.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="reason">
        /// Required. The reason the deal was paused, communicated to the buyer.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchPauseProposalLineItemsResponse> BatchPauseProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, string reason, gaxgrpc::CallSettings callSettings = null) =>
            BatchPauseProposalLineItemsAsync(new BatchPauseProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
                Reason = gax::GaxPreconditions.CheckNotNullOrEmpty(reason, nameof(reason)),
            }, callSettings);

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to pause.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="reason">
        /// Required. The reason the deal was paused, communicated to the buyer.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchPauseProposalLineItemsResponse> BatchPauseProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, string reason, st::CancellationToken cancellationToken) =>
            BatchPauseProposalLineItemsAsync(parent, names, reason, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to pause.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="reason">
        /// Required. The reason the deal was paused, communicated to the buyer.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchPauseProposalLineItemsResponse BatchPauseProposalLineItems(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, string reason, gaxgrpc::CallSettings callSettings = null) =>
            BatchPauseProposalLineItems(new BatchPauseProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
                Reason = gax::GaxPreconditions.CheckNotNullOrEmpty(reason, nameof(reason)),
            }, callSettings);

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to pause.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="reason">
        /// Required. The reason the deal was paused, communicated to the buyer.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchPauseProposalLineItemsResponse> BatchPauseProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, string reason, gaxgrpc::CallSettings callSettings = null) =>
            BatchPauseProposalLineItemsAsync(new BatchPauseProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
                Reason = gax::GaxPreconditions.CheckNotNullOrEmpty(reason, nameof(reason)),
            }, callSettings);

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to pause.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="reason">
        /// Required. The reason the deal was paused, communicated to the buyer.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchPauseProposalLineItemsResponse> BatchPauseProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, string reason, st::CancellationToken cancellationToken) =>
            BatchPauseProposalLineItemsAsync(parent, names, reason, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchResumeProposalLineItemsResponse BatchResumeProposalLineItems(BatchResumeProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchResumeProposalLineItemsResponse> BatchResumeProposalLineItemsAsync(BatchResumeProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchResumeProposalLineItemsResponse> BatchResumeProposalLineItemsAsync(BatchResumeProposalLineItemsRequest request, st::CancellationToken cancellationToken) =>
            BatchResumeProposalLineItemsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to resume.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchResumeProposalLineItemsResponse BatchResumeProposalLineItems(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchResumeProposalLineItems(new BatchResumeProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to resume.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchResumeProposalLineItemsResponse> BatchResumeProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchResumeProposalLineItemsAsync(new BatchResumeProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to resume.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchResumeProposalLineItemsResponse> BatchResumeProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, st::CancellationToken cancellationToken) =>
            BatchResumeProposalLineItemsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to resume.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchResumeProposalLineItemsResponse BatchResumeProposalLineItems(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchResumeProposalLineItems(new BatchResumeProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to resume.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchResumeProposalLineItemsResponse> BatchResumeProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchResumeProposalLineItemsAsync(new BatchResumeProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to resume.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchResumeProposalLineItemsResponse> BatchResumeProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, st::CancellationToken cancellationToken) =>
            BatchResumeProposalLineItemsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchReserveProposalLineItemsResponse BatchReserveProposalLineItems(BatchReserveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReserveProposalLineItemsResponse> BatchReserveProposalLineItemsAsync(BatchReserveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReserveProposalLineItemsResponse> BatchReserveProposalLineItemsAsync(BatchReserveProposalLineItemsRequest request, st::CancellationToken cancellationToken) =>
            BatchReserveProposalLineItemsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to reserve.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchReserveProposalLineItemsResponse BatchReserveProposalLineItems(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchReserveProposalLineItems(new BatchReserveProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to reserve.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReserveProposalLineItemsResponse> BatchReserveProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchReserveProposalLineItemsAsync(new BatchReserveProposalLineItemsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to reserve.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReserveProposalLineItemsResponse> BatchReserveProposalLineItemsAsync(string parent, scg::IEnumerable<string> names, st::CancellationToken cancellationToken) =>
            BatchReserveProposalLineItemsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to reserve.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchReserveProposalLineItemsResponse BatchReserveProposalLineItems(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchReserveProposalLineItems(new BatchReserveProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to reserve.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReserveProposalLineItemsResponse> BatchReserveProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchReserveProposalLineItemsAsync(new BatchReserveProposalLineItemsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProposalLineItemNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `ProposalLineItems` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `ProposalLineItem` objects to reserve.
        /// Format: `networks/{network_code}/proposalLineItems/{proposal_line_item}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchReserveProposalLineItemsResponse> BatchReserveProposalLineItemsAsync(NetworkName parent, scg::IEnumerable<ProposalLineItemName> names, st::CancellationToken cancellationToken) =>
            BatchReserveProposalLineItemsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));
    }

    /// <summary>ProposalLineItemService client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `ProposalLineItem` objects.
    /// </remarks>
    public sealed partial class ProposalLineItemServiceClientImpl : ProposalLineItemServiceClient
    {
        private readonly gaxgrpc::ApiCall<GetProposalLineItemRequest, ProposalLineItem> _callGetProposalLineItem;

        private readonly gaxgrpc::ApiCall<ListProposalLineItemsRequest, ListProposalLineItemsResponse> _callListProposalLineItems;

        private readonly gaxgrpc::ApiCall<CreateProposalLineItemRequest, ProposalLineItem> _callCreateProposalLineItem;

        private readonly gaxgrpc::ApiCall<BatchCreateProposalLineItemsRequest, BatchCreateProposalLineItemsResponse> _callBatchCreateProposalLineItems;

        private readonly gaxgrpc::ApiCall<UpdateProposalLineItemRequest, ProposalLineItem> _callUpdateProposalLineItem;

        private readonly gaxgrpc::ApiCall<BatchUpdateProposalLineItemsRequest, BatchUpdateProposalLineItemsResponse> _callBatchUpdateProposalLineItems;

        private readonly gaxgrpc::ApiCall<BatchArchiveProposalLineItemsRequest, BatchArchiveProposalLineItemsResponse> _callBatchArchiveProposalLineItems;

        private readonly gaxgrpc::ApiCall<BatchUnarchiveProposalLineItemsRequest, BatchUnarchiveProposalLineItemsResponse> _callBatchUnarchiveProposalLineItems;

        private readonly gaxgrpc::ApiCall<BatchReleaseProposalLineItemsRequest, BatchReleaseProposalLineItemsResponse> _callBatchReleaseProposalLineItems;

        private readonly gaxgrpc::ApiCall<BatchPauseProposalLineItemsRequest, BatchPauseProposalLineItemsResponse> _callBatchPauseProposalLineItems;

        private readonly gaxgrpc::ApiCall<BatchResumeProposalLineItemsRequest, BatchResumeProposalLineItemsResponse> _callBatchResumeProposalLineItems;

        private readonly gaxgrpc::ApiCall<BatchReserveProposalLineItemsRequest, BatchReserveProposalLineItemsResponse> _callBatchReserveProposalLineItems;

        /// <summary>
        /// Constructs a client wrapper for the ProposalLineItemService service, with the specified gRPC client and
        /// settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">
        /// The base <see cref="ProposalLineItemServiceSettings"/> used within this client.
        /// </param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public ProposalLineItemServiceClientImpl(ProposalLineItemService.ProposalLineItemServiceClient grpcClient, ProposalLineItemServiceSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            ProposalLineItemServiceSettings effectiveSettings = settings ?? ProposalLineItemServiceSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            _callGetProposalLineItem = clientHelper.BuildApiCall<GetProposalLineItemRequest, ProposalLineItem>("GetProposalLineItem", grpcClient.GetProposalLineItemAsync, grpcClient.GetProposalLineItem, effectiveSettings.GetProposalLineItemSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetProposalLineItem);
            Modify_GetProposalLineItemApiCall(ref _callGetProposalLineItem);
            _callListProposalLineItems = clientHelper.BuildApiCall<ListProposalLineItemsRequest, ListProposalLineItemsResponse>("ListProposalLineItems", grpcClient.ListProposalLineItemsAsync, grpcClient.ListProposalLineItems, effectiveSettings.ListProposalLineItemsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListProposalLineItems);
            Modify_ListProposalLineItemsApiCall(ref _callListProposalLineItems);
            _callCreateProposalLineItem = clientHelper.BuildApiCall<CreateProposalLineItemRequest, ProposalLineItem>("CreateProposalLineItem", grpcClient.CreateProposalLineItemAsync, grpcClient.CreateProposalLineItem, effectiveSettings.CreateProposalLineItemSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callCreateProposalLineItem);
            Modify_CreateProposalLineItemApiCall(ref _callCreateProposalLineItem);
            _callBatchCreateProposalLineItems = clientHelper.BuildApiCall<BatchCreateProposalLineItemsRequest, BatchCreateProposalLineItemsResponse>("BatchCreateProposalLineItems", grpcClient.BatchCreateProposalLineItemsAsync, grpcClient.BatchCreateProposalLineItems, effectiveSettings.BatchCreateProposalLineItemsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchCreateProposalLineItems);
            Modify_BatchCreateProposalLineItemsApiCall(ref _callBatchCreateProposalLineItems);
            _callUpdateProposalLineItem = clientHelper.BuildApiCall<UpdateProposalLineItemRequest, ProposalLineItem>("UpdateProposalLineItem", grpcClient.UpdateProposalLineItemAsync, grpcClient.UpdateProposalLineItem, effectiveSettings.UpdateProposalLineItemSettings).WithGoogleRequestParam("proposal_line_item.name", request => request.ProposalLineItem?.Name);
            Modify_ApiCall(ref _callUpdateProposalLineItem);
            Modify_UpdateProposalLineItemApiCall(ref _callUpdateProposalLineItem);
            _callBatchUpdateProposalLineItems = clientHelper.BuildApiCall<BatchUpdateProposalLineItemsRequest, BatchUpdateProposalLineItemsResponse>("BatchUpdateProposalLineItems", grpcClient.BatchUpdateProposalLineItemsAsync, grpcClient.BatchUpdateProposalLineItems, effectiveSettings.BatchUpdateProposalLineItemsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchUpdateProposalLineItems);
            Modify_BatchUpdateProposalLineItemsApiCall(ref _callBatchUpdateProposalLineItems);
            _callBatchArchiveProposalLineItems = clientHelper.BuildApiCall<BatchArchiveProposalLineItemsRequest, BatchArchiveProposalLineItemsResponse>("BatchArchiveProposalLineItems", grpcClient.BatchArchiveProposalLineItemsAsync, grpcClient.BatchArchiveProposalLineItems, effectiveSettings.BatchArchiveProposalLineItemsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchArchiveProposalLineItems);
            Modify_BatchArchiveProposalLineItemsApiCall(ref _callBatchArchiveProposalLineItems);
            _callBatchUnarchiveProposalLineItems = clientHelper.BuildApiCall<BatchUnarchiveProposalLineItemsRequest, BatchUnarchiveProposalLineItemsResponse>("BatchUnarchiveProposalLineItems", grpcClient.BatchUnarchiveProposalLineItemsAsync, grpcClient.BatchUnarchiveProposalLineItems, effectiveSettings.BatchUnarchiveProposalLineItemsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchUnarchiveProposalLineItems);
            Modify_BatchUnarchiveProposalLineItemsApiCall(ref _callBatchUnarchiveProposalLineItems);
            _callBatchReleaseProposalLineItems = clientHelper.BuildApiCall<BatchReleaseProposalLineItemsRequest, BatchReleaseProposalLineItemsResponse>("BatchReleaseProposalLineItems", grpcClient.BatchReleaseProposalLineItemsAsync, grpcClient.BatchReleaseProposalLineItems, effectiveSettings.BatchReleaseProposalLineItemsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchReleaseProposalLineItems);
            Modify_BatchReleaseProposalLineItemsApiCall(ref _callBatchReleaseProposalLineItems);
            _callBatchPauseProposalLineItems = clientHelper.BuildApiCall<BatchPauseProposalLineItemsRequest, BatchPauseProposalLineItemsResponse>("BatchPauseProposalLineItems", grpcClient.BatchPauseProposalLineItemsAsync, grpcClient.BatchPauseProposalLineItems, effectiveSettings.BatchPauseProposalLineItemsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchPauseProposalLineItems);
            Modify_BatchPauseProposalLineItemsApiCall(ref _callBatchPauseProposalLineItems);
            _callBatchResumeProposalLineItems = clientHelper.BuildApiCall<BatchResumeProposalLineItemsRequest, BatchResumeProposalLineItemsResponse>("BatchResumeProposalLineItems", grpcClient.BatchResumeProposalLineItemsAsync, grpcClient.BatchResumeProposalLineItems, effectiveSettings.BatchResumeProposalLineItemsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchResumeProposalLineItems);
            Modify_BatchResumeProposalLineItemsApiCall(ref _callBatchResumeProposalLineItems);
            _callBatchReserveProposalLineItems = clientHelper.BuildApiCall<BatchReserveProposalLineItemsRequest, BatchReserveProposalLineItemsResponse>("BatchReserveProposalLineItems", grpcClient.BatchReserveProposalLineItemsAsync, grpcClient.BatchReserveProposalLineItems, effectiveSettings.BatchReserveProposalLineItemsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchReserveProposalLineItems);
            Modify_BatchReserveProposalLineItemsApiCall(ref _callBatchReserveProposalLineItems);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_GetProposalLineItemApiCall(ref gaxgrpc::ApiCall<GetProposalLineItemRequest, ProposalLineItem> call);

        partial void Modify_ListProposalLineItemsApiCall(ref gaxgrpc::ApiCall<ListProposalLineItemsRequest, ListProposalLineItemsResponse> call);

        partial void Modify_CreateProposalLineItemApiCall(ref gaxgrpc::ApiCall<CreateProposalLineItemRequest, ProposalLineItem> call);

        partial void Modify_BatchCreateProposalLineItemsApiCall(ref gaxgrpc::ApiCall<BatchCreateProposalLineItemsRequest, BatchCreateProposalLineItemsResponse> call);

        partial void Modify_UpdateProposalLineItemApiCall(ref gaxgrpc::ApiCall<UpdateProposalLineItemRequest, ProposalLineItem> call);

        partial void Modify_BatchUpdateProposalLineItemsApiCall(ref gaxgrpc::ApiCall<BatchUpdateProposalLineItemsRequest, BatchUpdateProposalLineItemsResponse> call);

        partial void Modify_BatchArchiveProposalLineItemsApiCall(ref gaxgrpc::ApiCall<BatchArchiveProposalLineItemsRequest, BatchArchiveProposalLineItemsResponse> call);

        partial void Modify_BatchUnarchiveProposalLineItemsApiCall(ref gaxgrpc::ApiCall<BatchUnarchiveProposalLineItemsRequest, BatchUnarchiveProposalLineItemsResponse> call);

        partial void Modify_BatchReleaseProposalLineItemsApiCall(ref gaxgrpc::ApiCall<BatchReleaseProposalLineItemsRequest, BatchReleaseProposalLineItemsResponse> call);

        partial void Modify_BatchPauseProposalLineItemsApiCall(ref gaxgrpc::ApiCall<BatchPauseProposalLineItemsRequest, BatchPauseProposalLineItemsResponse> call);

        partial void Modify_BatchResumeProposalLineItemsApiCall(ref gaxgrpc::ApiCall<BatchResumeProposalLineItemsRequest, BatchResumeProposalLineItemsResponse> call);

        partial void Modify_BatchReserveProposalLineItemsApiCall(ref gaxgrpc::ApiCall<BatchReserveProposalLineItemsRequest, BatchReserveProposalLineItemsResponse> call);

        partial void OnConstruction(ProposalLineItemService.ProposalLineItemServiceClient grpcClient, ProposalLineItemServiceSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC ProposalLineItemService client</summary>
        public override ProposalLineItemService.ProposalLineItemServiceClient GrpcClient { get; }

        partial void Modify_GetProposalLineItemRequest(ref GetProposalLineItemRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListProposalLineItemsRequest(ref ListProposalLineItemsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_CreateProposalLineItemRequest(ref CreateProposalLineItemRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchCreateProposalLineItemsRequest(ref BatchCreateProposalLineItemsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_UpdateProposalLineItemRequest(ref UpdateProposalLineItemRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchUpdateProposalLineItemsRequest(ref BatchUpdateProposalLineItemsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchArchiveProposalLineItemsRequest(ref BatchArchiveProposalLineItemsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchUnarchiveProposalLineItemsRequest(ref BatchUnarchiveProposalLineItemsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchReleaseProposalLineItemsRequest(ref BatchReleaseProposalLineItemsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchPauseProposalLineItemsRequest(ref BatchPauseProposalLineItemsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchResumeProposalLineItemsRequest(ref BatchResumeProposalLineItemsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchReserveProposalLineItemsRequest(ref BatchReserveProposalLineItemsRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override ProposalLineItem GetProposalLineItem(GetProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetProposalLineItemRequest(ref request, ref callSettings);
            return _callGetProposalLineItem.Sync(request, callSettings);
        }

        /// <summary>
        /// Retrieves a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<ProposalLineItem> GetProposalLineItemAsync(GetProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetProposalLineItemRequest(ref request, ref callSettings);
            return _callGetProposalLineItem.Async(request, callSettings);
        }

        /// <summary>
        /// Lists `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ProposalLineItem"/> resources.</returns>
        public override gax::PagedEnumerable<ListProposalLineItemsResponse, ProposalLineItem> ListProposalLineItems(ListProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListProposalLineItemsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListProposalLineItemsRequest, ListProposalLineItemsResponse, ProposalLineItem>(_callListProposalLineItems, request, callSettings);
        }

        /// <summary>
        /// Lists `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ProposalLineItem"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListProposalLineItemsResponse, ProposalLineItem> ListProposalLineItemsAsync(ListProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListProposalLineItemsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListProposalLineItemsRequest, ListProposalLineItemsResponse, ProposalLineItem>(_callListProposalLineItems, request, callSettings);
        }

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override ProposalLineItem CreateProposalLineItem(CreateProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateProposalLineItemRequest(ref request, ref callSettings);
            return _callCreateProposalLineItem.Sync(request, callSettings);
        }

        /// <summary>
        /// Creates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<ProposalLineItem> CreateProposalLineItemAsync(CreateProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateProposalLineItemRequest(ref request, ref callSettings);
            return _callCreateProposalLineItem.Async(request, callSettings);
        }

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchCreateProposalLineItemsResponse BatchCreateProposalLineItems(BatchCreateProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchCreateProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchCreateProposalLineItems.Sync(request, callSettings);
        }

        /// <summary>
        /// Creates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchCreateProposalLineItemsResponse> BatchCreateProposalLineItemsAsync(BatchCreateProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchCreateProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchCreateProposalLineItems.Async(request, callSettings);
        }

        /// <summary>
        /// Updates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override ProposalLineItem UpdateProposalLineItem(UpdateProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_UpdateProposalLineItemRequest(ref request, ref callSettings);
            return _callUpdateProposalLineItem.Sync(request, callSettings);
        }

        /// <summary>
        /// Updates a `ProposalLineItem` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<ProposalLineItem> UpdateProposalLineItemAsync(UpdateProposalLineItemRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_UpdateProposalLineItemRequest(ref request, ref callSettings);
            return _callUpdateProposalLineItem.Async(request, callSettings);
        }

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchUpdateProposalLineItemsResponse BatchUpdateProposalLineItems(BatchUpdateProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchUpdateProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchUpdateProposalLineItems.Sync(request, callSettings);
        }

        /// <summary>
        /// Batch updates `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchUpdateProposalLineItemsResponse> BatchUpdateProposalLineItemsAsync(BatchUpdateProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchUpdateProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchUpdateProposalLineItems.Async(request, callSettings);
        }

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchArchiveProposalLineItemsResponse BatchArchiveProposalLineItems(BatchArchiveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchArchiveProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchArchiveProposalLineItems.Sync(request, callSettings);
        }

        /// <summary>
        /// Batch archives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchArchiveProposalLineItemsResponse> BatchArchiveProposalLineItemsAsync(BatchArchiveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchArchiveProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchArchiveProposalLineItems.Async(request, callSettings);
        }

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchUnarchiveProposalLineItemsResponse BatchUnarchiveProposalLineItems(BatchUnarchiveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchUnarchiveProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchUnarchiveProposalLineItems.Sync(request, callSettings);
        }

        /// <summary>
        /// Batch unarchives `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchUnarchiveProposalLineItemsResponse> BatchUnarchiveProposalLineItemsAsync(BatchUnarchiveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchUnarchiveProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchUnarchiveProposalLineItems.Async(request, callSettings);
        }

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchReleaseProposalLineItemsResponse BatchReleaseProposalLineItems(BatchReleaseProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchReleaseProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchReleaseProposalLineItems.Sync(request, callSettings);
        }

        /// <summary>
        /// Batch releases `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchReleaseProposalLineItemsResponse> BatchReleaseProposalLineItemsAsync(BatchReleaseProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchReleaseProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchReleaseProposalLineItems.Async(request, callSettings);
        }

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchPauseProposalLineItemsResponse BatchPauseProposalLineItems(BatchPauseProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchPauseProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchPauseProposalLineItems.Sync(request, callSettings);
        }

        /// <summary>
        /// Batch pauses `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchPauseProposalLineItemsResponse> BatchPauseProposalLineItemsAsync(BatchPauseProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchPauseProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchPauseProposalLineItems.Async(request, callSettings);
        }

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchResumeProposalLineItemsResponse BatchResumeProposalLineItems(BatchResumeProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchResumeProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchResumeProposalLineItems.Sync(request, callSettings);
        }

        /// <summary>
        /// Batch resumes `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchResumeProposalLineItemsResponse> BatchResumeProposalLineItemsAsync(BatchResumeProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchResumeProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchResumeProposalLineItems.Async(request, callSettings);
        }

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchReserveProposalLineItemsResponse BatchReserveProposalLineItems(BatchReserveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchReserveProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchReserveProposalLineItems.Sync(request, callSettings);
        }

        /// <summary>
        /// Batch reserves `ProposalLineItem` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchReserveProposalLineItemsResponse> BatchReserveProposalLineItemsAsync(BatchReserveProposalLineItemsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchReserveProposalLineItemsRequest(ref request, ref callSettings);
            return _callBatchReserveProposalLineItems.Async(request, callSettings);
        }
    }

    public partial class ListProposalLineItemsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListProposalLineItemsResponse : gaxgrpc::IPageResponse<ProposalLineItem>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<ProposalLineItem> GetEnumerator() => ProposalLineItems.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
