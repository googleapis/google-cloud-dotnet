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

namespace Google.Ads.AdManager.V1
{
    /// <summary>Settings for <see cref="BidderServiceClient"/> instances.</summary>
    public sealed partial class BidderServiceSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="BidderServiceSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="BidderServiceSettings"/>.</returns>
        public static BidderServiceSettings GetDefault() => new BidderServiceSettings();

        /// <summary>Constructs a new <see cref="BidderServiceSettings"/> object with default settings.</summary>
        public BidderServiceSettings()
        {
        }

        private BidderServiceSettings(BidderServiceSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            GetBidderSettings = existing.GetBidderSettings;
            ListBiddersSettings = existing.ListBiddersSettings;
            OnCopy(existing);
        }

        partial void OnCopy(BidderServiceSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BidderServiceClient.GetBidder</c> and <c>BidderServiceClient.GetBidderAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetBidderSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BidderServiceClient.ListBidders</c> and <c>BidderServiceClient.ListBiddersAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListBiddersSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="BidderServiceSettings"/> object.</returns>
        public BidderServiceSettings Clone() => new BidderServiceSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="BidderServiceClient"/> to provide simple configuration of credentials, endpoint
    /// etc.
    /// </summary>
    public sealed partial class BidderServiceClientBuilder : gaxgrpc::ClientBuilderBase<BidderServiceClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public BidderServiceSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public BidderServiceClientBuilder() : base(BidderServiceClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref BidderServiceClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<BidderServiceClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override BidderServiceClient Build()
        {
            BidderServiceClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<BidderServiceClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<BidderServiceClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private BidderServiceClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return BidderServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<BidderServiceClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return BidderServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => BidderServiceClient.ChannelPool;
    }

    /// <summary>BidderService client wrapper, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `Bidder` objects.
    /// </remarks>
    public abstract partial class BidderServiceClient
    {
        /// <summary>
        /// The default endpoint for the BidderService service, which is a host of "admanager.googleapis.com" and a port
        /// of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "admanager.googleapis.com:443";

        /// <summary>The default BidderService scopes.</summary>
        /// <remarks>
        /// The default BidderService scopes are:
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
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(BidderService.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="BidderServiceClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="BidderServiceClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="BidderServiceClient"/>.</returns>
        public static stt::Task<BidderServiceClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new BidderServiceClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="BidderServiceClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="BidderServiceClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="BidderServiceClient"/>.</returns>
        public static BidderServiceClient Create() => new BidderServiceClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="BidderServiceClient"/> which uses the specified call invoker for remote operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="BidderServiceSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="BidderServiceClient"/>.</returns>
        internal static BidderServiceClient Create(grpccore::CallInvoker callInvoker, BidderServiceSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            BidderService.BidderServiceClient grpcClient = new BidderService.BidderServiceClient(callInvoker);
            return new BidderServiceClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC BidderService client</summary>
        public virtual BidderService.BidderServiceClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Bidder GetBidder(GetBidderRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Bidder> GetBidderAsync(GetBidderRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Bidder> GetBidderAsync(GetBidderRequest request, st::CancellationToken cancellationToken) =>
            GetBidderAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the Bidder.
        /// Format: `networks/{network_code}/bidders/{bidder_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Bidder GetBidder(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetBidder(new GetBidderRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the Bidder.
        /// Format: `networks/{network_code}/bidders/{bidder_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Bidder> GetBidderAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetBidderAsync(new GetBidderRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the Bidder.
        /// Format: `networks/{network_code}/bidders/{bidder_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Bidder> GetBidderAsync(string name, st::CancellationToken cancellationToken) =>
            GetBidderAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the Bidder.
        /// Format: `networks/{network_code}/bidders/{bidder_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Bidder GetBidder(BidderName name, gaxgrpc::CallSettings callSettings = null) =>
            GetBidder(new GetBidderRequest
            {
                BidderName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the Bidder.
        /// Format: `networks/{network_code}/bidders/{bidder_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Bidder> GetBidderAsync(BidderName name, gaxgrpc::CallSettings callSettings = null) =>
            GetBidderAsync(new GetBidderRequest
            {
                BidderName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the Bidder.
        /// Format: `networks/{network_code}/bidders/{bidder_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Bidder> GetBidderAsync(BidderName name, st::CancellationToken cancellationToken) =>
            GetBidderAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists `Bidder` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="Bidder"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListBiddersResponse, Bidder> ListBidders(ListBiddersRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `Bidder` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="Bidder"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListBiddersResponse, Bidder> ListBiddersAsync(ListBiddersRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `Bidder` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of Bidders.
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
        /// <returns>A pageable sequence of <see cref="Bidder"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListBiddersResponse, Bidder> ListBidders(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListBiddersRequest request = new ListBiddersRequest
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
            return ListBidders(request, callSettings);
        }

        /// <summary>
        /// Lists `Bidder` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of Bidders.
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
        /// <returns>A pageable asynchronous sequence of <see cref="Bidder"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListBiddersResponse, Bidder> ListBiddersAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListBiddersRequest request = new ListBiddersRequest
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
            return ListBiddersAsync(request, callSettings);
        }

        /// <summary>
        /// Lists `Bidder` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of Bidders.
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
        /// <returns>A pageable sequence of <see cref="Bidder"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListBiddersResponse, Bidder> ListBidders(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListBiddersRequest request = new ListBiddersRequest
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
            return ListBidders(request, callSettings);
        }

        /// <summary>
        /// Lists `Bidder` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of Bidders.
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
        /// <returns>A pageable asynchronous sequence of <see cref="Bidder"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListBiddersResponse, Bidder> ListBiddersAsync(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListBiddersRequest request = new ListBiddersRequest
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
            return ListBiddersAsync(request, callSettings);
        }
    }

    /// <summary>BidderService client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `Bidder` objects.
    /// </remarks>
    public sealed partial class BidderServiceClientImpl : BidderServiceClient
    {
        private readonly gaxgrpc::ApiCall<GetBidderRequest, Bidder> _callGetBidder;

        private readonly gaxgrpc::ApiCall<ListBiddersRequest, ListBiddersResponse> _callListBidders;

        /// <summary>
        /// Constructs a client wrapper for the BidderService service, with the specified gRPC client and settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">The base <see cref="BidderServiceSettings"/> used within this client.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public BidderServiceClientImpl(BidderService.BidderServiceClient grpcClient, BidderServiceSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            BidderServiceSettings effectiveSettings = settings ?? BidderServiceSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            _callGetBidder = clientHelper.BuildApiCall<GetBidderRequest, Bidder>("GetBidder", grpcClient.GetBidderAsync, grpcClient.GetBidder, effectiveSettings.GetBidderSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetBidder);
            Modify_GetBidderApiCall(ref _callGetBidder);
            _callListBidders = clientHelper.BuildApiCall<ListBiddersRequest, ListBiddersResponse>("ListBidders", grpcClient.ListBiddersAsync, grpcClient.ListBidders, effectiveSettings.ListBiddersSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListBidders);
            Modify_ListBiddersApiCall(ref _callListBidders);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_GetBidderApiCall(ref gaxgrpc::ApiCall<GetBidderRequest, Bidder> call);

        partial void Modify_ListBiddersApiCall(ref gaxgrpc::ApiCall<ListBiddersRequest, ListBiddersResponse> call);

        partial void OnConstruction(BidderService.BidderServiceClient grpcClient, BidderServiceSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC BidderService client</summary>
        public override BidderService.BidderServiceClient GrpcClient { get; }

        partial void Modify_GetBidderRequest(ref GetBidderRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListBiddersRequest(ref ListBiddersRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override Bidder GetBidder(GetBidderRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetBidderRequest(ref request, ref callSettings);
            return _callGetBidder.Sync(request, callSettings);
        }

        /// <summary>
        /// Retrieves a `Bidder` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<Bidder> GetBidderAsync(GetBidderRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetBidderRequest(ref request, ref callSettings);
            return _callGetBidder.Async(request, callSettings);
        }

        /// <summary>
        /// Lists `Bidder` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="Bidder"/> resources.</returns>
        public override gax::PagedEnumerable<ListBiddersResponse, Bidder> ListBidders(ListBiddersRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListBiddersRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListBiddersRequest, ListBiddersResponse, Bidder>(_callListBidders, request, callSettings);
        }

        /// <summary>
        /// Lists `Bidder` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="Bidder"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListBiddersResponse, Bidder> ListBiddersAsync(ListBiddersRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListBiddersRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListBiddersRequest, ListBiddersResponse, Bidder>(_callListBidders, request, callSettings);
        }
    }

    public partial class ListBiddersRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListBiddersResponse : gaxgrpc::IPageResponse<Bidder>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<Bidder> GetEnumerator() => Bidders.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
