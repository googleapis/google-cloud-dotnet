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
    /// <summary>Settings for <see cref="ExchangeAdvertiserServiceClient"/> instances.</summary>
    public sealed partial class ExchangeAdvertiserServiceSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="ExchangeAdvertiserServiceSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="ExchangeAdvertiserServiceSettings"/>.</returns>
        public static ExchangeAdvertiserServiceSettings GetDefault() => new ExchangeAdvertiserServiceSettings();

        /// <summary>
        /// Constructs a new <see cref="ExchangeAdvertiserServiceSettings"/> object with default settings.
        /// </summary>
        public ExchangeAdvertiserServiceSettings()
        {
        }

        private ExchangeAdvertiserServiceSettings(ExchangeAdvertiserServiceSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            GetExchangeAdvertiserSettings = existing.GetExchangeAdvertiserSettings;
            ListExchangeAdvertisersSettings = existing.ListExchangeAdvertisersSettings;
            OnCopy(existing);
        }

        partial void OnCopy(ExchangeAdvertiserServiceSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ExchangeAdvertiserServiceClient.GetExchangeAdvertiser</c> and
        /// <c>ExchangeAdvertiserServiceClient.GetExchangeAdvertiserAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetExchangeAdvertiserSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ExchangeAdvertiserServiceClient.ListExchangeAdvertisers</c> and
        /// <c>ExchangeAdvertiserServiceClient.ListExchangeAdvertisersAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListExchangeAdvertisersSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="ExchangeAdvertiserServiceSettings"/> object.</returns>
        public ExchangeAdvertiserServiceSettings Clone() => new ExchangeAdvertiserServiceSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="ExchangeAdvertiserServiceClient"/> to provide simple configuration of credentials,
    /// endpoint etc.
    /// </summary>
    public sealed partial class ExchangeAdvertiserServiceClientBuilder : gaxgrpc::ClientBuilderBase<ExchangeAdvertiserServiceClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public ExchangeAdvertiserServiceSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public ExchangeAdvertiserServiceClientBuilder() : base(ExchangeAdvertiserServiceClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref ExchangeAdvertiserServiceClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<ExchangeAdvertiserServiceClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override ExchangeAdvertiserServiceClient Build()
        {
            ExchangeAdvertiserServiceClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<ExchangeAdvertiserServiceClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<ExchangeAdvertiserServiceClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private ExchangeAdvertiserServiceClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return ExchangeAdvertiserServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<ExchangeAdvertiserServiceClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return ExchangeAdvertiserServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => ExchangeAdvertiserServiceClient.ChannelPool;
    }

    /// <summary>ExchangeAdvertiserService client wrapper, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `ExchangeAdvertiser` objects.
    /// </remarks>
    public abstract partial class ExchangeAdvertiserServiceClient
    {
        /// <summary>
        /// The default endpoint for the ExchangeAdvertiserService service, which is a host of
        /// "admanager.googleapis.com" and a port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "admanager.googleapis.com:443";

        /// <summary>The default ExchangeAdvertiserService scopes.</summary>
        /// <remarks>
        /// The default ExchangeAdvertiserService scopes are:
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
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(ExchangeAdvertiserService.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="ExchangeAdvertiserServiceClient"/> using the default credentials,
        /// endpoint and settings. To specify custom credentials or other settings, use
        /// <see cref="ExchangeAdvertiserServiceClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="ExchangeAdvertiserServiceClient"/>.</returns>
        public static stt::Task<ExchangeAdvertiserServiceClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new ExchangeAdvertiserServiceClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="ExchangeAdvertiserServiceClient"/> using the default credentials,
        /// endpoint and settings. To specify custom credentials or other settings, use
        /// <see cref="ExchangeAdvertiserServiceClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="ExchangeAdvertiserServiceClient"/>.</returns>
        public static ExchangeAdvertiserServiceClient Create() => new ExchangeAdvertiserServiceClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="ExchangeAdvertiserServiceClient"/> which uses the specified call invoker for remote
        /// operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="ExchangeAdvertiserServiceSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="ExchangeAdvertiserServiceClient"/>.</returns>
        internal static ExchangeAdvertiserServiceClient Create(grpccore::CallInvoker callInvoker, ExchangeAdvertiserServiceSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            ExchangeAdvertiserService.ExchangeAdvertiserServiceClient grpcClient = new ExchangeAdvertiserService.ExchangeAdvertiserServiceClient(callInvoker);
            return new ExchangeAdvertiserServiceClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC ExchangeAdvertiserService client</summary>
        public virtual ExchangeAdvertiserService.ExchangeAdvertiserServiceClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ExchangeAdvertiser GetExchangeAdvertiser(GetExchangeAdvertiserRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeAdvertiser> GetExchangeAdvertiserAsync(GetExchangeAdvertiserRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeAdvertiser> GetExchangeAdvertiserAsync(GetExchangeAdvertiserRequest request, st::CancellationToken cancellationToken) =>
            GetExchangeAdvertiserAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeAdvertiser.
        /// Format:
        /// `networks/{network_code}/exchangeAdvertisers/{exchange_advertiser_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ExchangeAdvertiser GetExchangeAdvertiser(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetExchangeAdvertiser(new GetExchangeAdvertiserRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeAdvertiser.
        /// Format:
        /// `networks/{network_code}/exchangeAdvertisers/{exchange_advertiser_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeAdvertiser> GetExchangeAdvertiserAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetExchangeAdvertiserAsync(new GetExchangeAdvertiserRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeAdvertiser.
        /// Format:
        /// `networks/{network_code}/exchangeAdvertisers/{exchange_advertiser_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeAdvertiser> GetExchangeAdvertiserAsync(string name, st::CancellationToken cancellationToken) =>
            GetExchangeAdvertiserAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeAdvertiser.
        /// Format:
        /// `networks/{network_code}/exchangeAdvertisers/{exchange_advertiser_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ExchangeAdvertiser GetExchangeAdvertiser(ExchangeAdvertiserName name, gaxgrpc::CallSettings callSettings = null) =>
            GetExchangeAdvertiser(new GetExchangeAdvertiserRequest
            {
                ExchangeAdvertiserName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeAdvertiser.
        /// Format:
        /// `networks/{network_code}/exchangeAdvertisers/{exchange_advertiser_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeAdvertiser> GetExchangeAdvertiserAsync(ExchangeAdvertiserName name, gaxgrpc::CallSettings callSettings = null) =>
            GetExchangeAdvertiserAsync(new GetExchangeAdvertiserRequest
            {
                ExchangeAdvertiserName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeAdvertiser.
        /// Format:
        /// `networks/{network_code}/exchangeAdvertisers/{exchange_advertiser_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeAdvertiser> GetExchangeAdvertiserAsync(ExchangeAdvertiserName name, st::CancellationToken cancellationToken) =>
            GetExchangeAdvertiserAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists `ExchangeAdvertiser` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExchangeAdvertiser"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> ListExchangeAdvertisers(ListExchangeAdvertisersRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `ExchangeAdvertiser` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExchangeAdvertiser"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> ListExchangeAdvertisersAsync(ListExchangeAdvertisersRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `ExchangeAdvertiser` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ExchangeAdvertisers.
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
        /// <returns>A pageable sequence of <see cref="ExchangeAdvertiser"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> ListExchangeAdvertisers(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListExchangeAdvertisersRequest request = new ListExchangeAdvertisersRequest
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
            return ListExchangeAdvertisers(request, callSettings);
        }

        /// <summary>
        /// Lists `ExchangeAdvertiser` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ExchangeAdvertisers.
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
        /// <returns>A pageable asynchronous sequence of <see cref="ExchangeAdvertiser"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> ListExchangeAdvertisersAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListExchangeAdvertisersRequest request = new ListExchangeAdvertisersRequest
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
            return ListExchangeAdvertisersAsync(request, callSettings);
        }

        /// <summary>
        /// Lists `ExchangeAdvertiser` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ExchangeAdvertisers.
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
        /// <returns>A pageable sequence of <see cref="ExchangeAdvertiser"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> ListExchangeAdvertisers(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListExchangeAdvertisersRequest request = new ListExchangeAdvertisersRequest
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
            return ListExchangeAdvertisers(request, callSettings);
        }

        /// <summary>
        /// Lists `ExchangeAdvertiser` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ExchangeAdvertisers.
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
        /// <returns>A pageable asynchronous sequence of <see cref="ExchangeAdvertiser"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> ListExchangeAdvertisersAsync(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListExchangeAdvertisersRequest request = new ListExchangeAdvertisersRequest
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
            return ListExchangeAdvertisersAsync(request, callSettings);
        }
    }

    /// <summary>ExchangeAdvertiserService client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `ExchangeAdvertiser` objects.
    /// </remarks>
    public sealed partial class ExchangeAdvertiserServiceClientImpl : ExchangeAdvertiserServiceClient
    {
        private readonly gaxgrpc::ApiCall<GetExchangeAdvertiserRequest, ExchangeAdvertiser> _callGetExchangeAdvertiser;

        private readonly gaxgrpc::ApiCall<ListExchangeAdvertisersRequest, ListExchangeAdvertisersResponse> _callListExchangeAdvertisers;

        /// <summary>
        /// Constructs a client wrapper for the ExchangeAdvertiserService service, with the specified gRPC client and
        /// settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">
        /// The base <see cref="ExchangeAdvertiserServiceSettings"/> used within this client.
        /// </param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public ExchangeAdvertiserServiceClientImpl(ExchangeAdvertiserService.ExchangeAdvertiserServiceClient grpcClient, ExchangeAdvertiserServiceSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            ExchangeAdvertiserServiceSettings effectiveSettings = settings ?? ExchangeAdvertiserServiceSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            _callGetExchangeAdvertiser = clientHelper.BuildApiCall<GetExchangeAdvertiserRequest, ExchangeAdvertiser>("GetExchangeAdvertiser", grpcClient.GetExchangeAdvertiserAsync, grpcClient.GetExchangeAdvertiser, effectiveSettings.GetExchangeAdvertiserSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetExchangeAdvertiser);
            Modify_GetExchangeAdvertiserApiCall(ref _callGetExchangeAdvertiser);
            _callListExchangeAdvertisers = clientHelper.BuildApiCall<ListExchangeAdvertisersRequest, ListExchangeAdvertisersResponse>("ListExchangeAdvertisers", grpcClient.ListExchangeAdvertisersAsync, grpcClient.ListExchangeAdvertisers, effectiveSettings.ListExchangeAdvertisersSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListExchangeAdvertisers);
            Modify_ListExchangeAdvertisersApiCall(ref _callListExchangeAdvertisers);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_GetExchangeAdvertiserApiCall(ref gaxgrpc::ApiCall<GetExchangeAdvertiserRequest, ExchangeAdvertiser> call);

        partial void Modify_ListExchangeAdvertisersApiCall(ref gaxgrpc::ApiCall<ListExchangeAdvertisersRequest, ListExchangeAdvertisersResponse> call);

        partial void OnConstruction(ExchangeAdvertiserService.ExchangeAdvertiserServiceClient grpcClient, ExchangeAdvertiserServiceSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC ExchangeAdvertiserService client</summary>
        public override ExchangeAdvertiserService.ExchangeAdvertiserServiceClient GrpcClient { get; }

        partial void Modify_GetExchangeAdvertiserRequest(ref GetExchangeAdvertiserRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListExchangeAdvertisersRequest(ref ListExchangeAdvertisersRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override ExchangeAdvertiser GetExchangeAdvertiser(GetExchangeAdvertiserRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetExchangeAdvertiserRequest(ref request, ref callSettings);
            return _callGetExchangeAdvertiser.Sync(request, callSettings);
        }

        /// <summary>
        /// Retrieves an `ExchangeAdvertiser` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<ExchangeAdvertiser> GetExchangeAdvertiserAsync(GetExchangeAdvertiserRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetExchangeAdvertiserRequest(ref request, ref callSettings);
            return _callGetExchangeAdvertiser.Async(request, callSettings);
        }

        /// <summary>
        /// Lists `ExchangeAdvertiser` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExchangeAdvertiser"/> resources.</returns>
        public override gax::PagedEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> ListExchangeAdvertisers(ListExchangeAdvertisersRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListExchangeAdvertisersRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListExchangeAdvertisersRequest, ListExchangeAdvertisersResponse, ExchangeAdvertiser>(_callListExchangeAdvertisers, request, callSettings);
        }

        /// <summary>
        /// Lists `ExchangeAdvertiser` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExchangeAdvertiser"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> ListExchangeAdvertisersAsync(ListExchangeAdvertisersRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListExchangeAdvertisersRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListExchangeAdvertisersRequest, ListExchangeAdvertisersResponse, ExchangeAdvertiser>(_callListExchangeAdvertisers, request, callSettings);
        }
    }

    public partial class ListExchangeAdvertisersRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListExchangeAdvertisersResponse : gaxgrpc::IPageResponse<ExchangeAdvertiser>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<ExchangeAdvertiser> GetEnumerator() => ExchangeAdvertisers.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
